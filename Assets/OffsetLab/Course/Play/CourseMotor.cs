using UnityEngine;

namespace OffsetLab.Tide
{
    [DefaultExecutionOrder(18)]
    [RequireComponent(typeof(Carrier))]
    public sealed class CourseMotor : MonoBehaviour
    {
        public CourseRoom room;
        private Rigidbody body;
        private Carrier actor;
        private Vector2 move;
        private bool jump;
        private float yaw;
        private float launchedUntil;
        private float jumpUntil, lastGround;
        public bool ReadDesktopInput { get; set; } = true;
        public bool AimingAtCube { get; private set; }
        public bool AimingAtPanel { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            actor = GetComponent<Carrier>();
        }

        public void StopInput()
        {
            move = Vector2.zero;
            yaw = 0;
            jump = false;
            jumpUntil = launchedUntil = 0;
            lastGround = -1;
        }

        public bool Place(Channel colour, Ray shot)
        {
            if (room.number == 0 && colour == Channel.Orange)
            {
                room.Toast("Orange is fixed here. Use LT or left click for blue.");
                return false;
            }
            // Each enamel tile is one socket. Require an unobstructed hit on its
            // front before centring the frame, including the high-speed drop tiles.
            if (Physics.Raycast(shot, out RaycastHit hit, 65f, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore) && hit.collider.TryGetComponent(out PanelFace face) &&
                face.finish == PanelFace.Finish.PortalSurface &&
                Vector3.Dot(hit.normal, face.transform.forward) > 0.99f)
            {
                Vector3 aim = face.transform.position + face.transform.forward * 0.1f;
                if (Mathf.Abs(face.transform.forward.y)<0.1f && (!room.well || !room.IsOutlet(face.transform))) aim -= Vector3.up * 0.38f;
                Ray central = new Ray(shot.origin, aim - shot.origin);
                if (Physics.Raycast(central, out RaycastHit check, 65f, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore) && check.collider == hit.collider) shot = central;
            }
            return actor.portals.TryPlace(colour, shot);
        }

        public void SetMovement(Vector2 axes, bool jumpPressed)
        {
            move = Vector2.ClampMagnitude(axes, 1f);
            jump |= jumpPressed;
        }

        private void Update()
        {
            if (!room.Running || !ReadDesktopInput || Application.isBatchMode) return;
            GameControls f=GameControls.Read(GameControls.MouseSensitivity,Time.unscaledDeltaTime);
            if (Cursor.lockState!=CursorLockMode.Locked && !f.menu)
            {
                StopInput();
                if (f.padActive) CourseRoom.Capture(true);
                else { if (f.blue) CourseRoom.Capture(true); return; }
            }
            ApplyControls(f);
        }

        public void ApplyControls(GameControls f)
        {
            if (!room.Running) return;
            if (f.menu) { room.Pause(true); return; }
            if (f.reset) { room.Restart(); return; }
            if (f.hint) room.ToggleHint();
            SetMovement(f.movement,f.jump);
            yaw+=f.look.x;
            float pitch=Mathf.DeltaAngle(0,actor.eye.localEulerAngles.x);
            actor.eye.localRotation=Quaternion.Euler(Mathf.Clamp(pitch-f.look.y,-87f,87f),0,0);
            if (f.interact) actor.Interact();
            if (f.clear) room.ClearLinks();
            if (f.blue) Place(Channel.Blue,actor.Aim);
            if (f.orange) Place(Channel.Orange,actor.Aim);
            AimingAtCube = AimingAtPanel = false;
            if (Physics.Raycast(actor.Aim, out RaycastHit hit, 65f, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore))
            {
                AimingAtCube = hit.distance <= actor.reach && hit.rigidbody &&
                    hit.rigidbody.TryGetComponent(out LoadCube _);
                AimingAtPanel = hit.collider.TryGetComponent(out PanelFace face) &&
                    face.finish == PanelFace.Finish.PortalSurface &&
                    Vector3.Dot(face.transform.forward, hit.normal) > 0.99f;
            }
        }

        private void FixedUpdate()
        {
            if (!room.Running) return;
            if (body.position.y < room.killY) { room.Restart(); return; }
            Quaternion forward = Quaternion.Euler(0, yaw, 0) * body.rotation;
            if (Mathf.Abs(yaw) > 0.0001f) body.MoveRotation(forward);
            yaw = 0;
            if (Time.time < launchedUntil) return;
            if (GuideDrop()) return;
            Vector3 wanted = forward * new Vector3(move.x, 0, move.y) * 4.9f;
            bool grounded = Physics.SphereCast(body.position, 0.297f, Vector3.down,
                out RaycastHit hit, 0.69f, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore) && hit.normal.y > 0.6f;
            if (grounded)
            {
                lastGround = Time.time;
                if (hit.rigidbody && hit.rigidbody.TryGetComponent(out SlideDeck deck))
                    wanted += Vector3.ProjectOnPlane(deck.Velocity, Vector3.up);
            }
            if (actor.portals.Paired && move.sqrMagnitude > 0.01f)
            {
                KeepEntranceIntent(actor.portals.Blue, wanted);
                KeepEntranceIntent(actor.portals.Orange, wanted);
            }
            Vector3 flat = Vector3.ProjectOnPlane(body.linearVelocity, Vector3.up);
            if (grounded || move.sqrMagnitude > 0f)
                body.AddForce(Vector3.ClampMagnitude(wanted - flat, (grounded ? 48f : 9f) *
                    Time.fixedDeltaTime), ForceMode.VelocityChange);
            if (jump && Time.time >= jumpUntil && Time.time - lastGround < 0.085f)
            {
                body.AddForce(Vector3.up * 5.1f, ForceMode.VelocityChange);
                jumpUntil = Time.time + 0.27f;
            }
            jump = false;
        }

        // Collision resolution can reduce speed to zero just before a gate
        // samples it. Keep a small inward velocity only while pushing at its face.
        private void KeepEntranceIntent(Transform portal,Vector3 wanted)
        {
            if (Mathf.Abs(portal.forward.y)>0.1f || Vector3.Dot(wanted,portal.forward)>-0.3f) return;
            Vector3 local=portal.InverseTransformPoint(body.position);
            if (local.z<=0 || local.z>(actor.Held?1.42f:0.38f) ||
                Mathf.Abs(local.x)>0.62f || Mathf.Abs(local.y)>1.06f) return;
            float vn=Vector3.Dot(portal.forward,body.linearVelocity);
            if (Mathf.Abs(vn)<0.1f) body.linearVelocity-=portal.forward*(0.14f+vn);
        }

        // Keep a fast fall from contacting the solid floor one physics tick
        // before PortalPair sees it. Only the marked vertical shafts assist.
        private bool GuideDrop()
        {
            if (!room.well || !actor.portals.Paired) return false;
            Vector3 p = body.position;
            Vector3 centre = room.well.position;
            Vector3 delta = centre - p;
            if (Mathf.Abs(delta.x) > 1.99f || Mathf.Abs(delta.z) > 2.01f ||
                p.y > centre.y + 6.96f || body.linearVelocity.y > 0.1f) return false;
            Transform blue = actor.portals.Blue;
            Transform orange = actor.portals.Orange;
            Transform floor = blue.forward.y > 0.99f ? blue : orange;
            Transform outlet = floor == blue ? orange : blue;
            if (floor.forward.y < 0.99f || (floor.position - centre).sqrMagnitude > 0.08f) return false;
            Vector3 v = body.linearVelocity;
            v.x = Mathf.Clamp(delta.x * 6f, -5f, 5f);
            v.z = Mathf.Clamp(delta.z * 6f, -5f, 5f);
            body.linearVelocity = v;
            jump = false;
            if (p.y + v.y * Time.fixedDeltaTime <= floor.position.y + 0.958f && v.y < -6f)
            {
                body.position = floor.position + Vector3.up * 0.94f;
                if (Mathf.Abs(outlet.forward.x) > 0.98f && outlet.position.y > 7f)
                    launchedUntil = Time.time + 0.99f;
            }
            return true;
        }

        public void FaceFlight(Vector3 direction)
        {
            body.rotation = Quaternion.LookRotation(direction);
            actor.eye.localRotation = Quaternion.Euler(12f, 0, 0);
        }
    }
}
