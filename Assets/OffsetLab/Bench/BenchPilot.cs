using UnityEngine;

namespace OffsetLab
{
    // Input is isolated here. Replace this component to use another controller.
    [DefaultExecutionOrder(20)]
    [RequireComponent(typeof(Carrier), typeof(Rigidbody))]
    public sealed class BenchPilot : MonoBehaviour
    {
        public ChamberManager manager;
        public float walkSpeed = 4.6f;
        public float killY = -10f;
        private Carrier carrier;
        private Rigidbody body;
        private Vector2 movement;
        private bool jump;
        private float yaw;
        private string message = "";
        private float until;
        private GUIStyle label;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            carrier = GetComponent<Carrier>();
            carrier.portals.placementResult.AddListener(Feedback);
        }

        private void Feedback(bool accepted)
        {
            message = accepted ? "LINK SET" : "NO FIT";
            until = Time.time + 0.6f;
        }

        private static void Capture(bool grab)
        {
            Cursor.lockState = grab ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !grab;
        }

        private void Start() => Capture(true);
        private void OnDisable()
        {
            Capture(false);
            movement = Vector2.zero;
            jump = false;
            yaw = 0f;
        }

        private void OnDestroy()
        {
            if (carrier && carrier.portals) carrier.portals.placementResult.RemoveListener(Feedback);
        }

        private void Update()
        {
            if (Application.isBatchMode) return;
            GameControls f=GameControls.Read(GameControls.MouseSensitivity,Time.unscaledDeltaTime);
            if (f.menu)
            {
                Capture(Cursor.lockState!=CursorLockMode.Locked);
                movement=Vector2.zero;
                jump=false;
                yaw=0f;
                return;
            }
            if (Cursor.lockState!=CursorLockMode.Locked)
            {
                movement=Vector2.zero; jump=false;
                if (f.padActive) Capture(true);
                else { if (f.blue) Capture(true); return; }
            }
            if (f.reset && manager)
            {
                manager.ResetChamber();
                movement=Vector2.zero; jump=false; yaw=0f;
                return;
            }
            movement=f.movement;
            jump|=f.jump;
            yaw+=f.look.x;
            float pitch=Mathf.DeltaAngle(0f,carrier.eye.localEulerAngles.x);
            carrier.eye.localRotation=Quaternion.Euler(Mathf.Clamp(pitch-f.look.y,-86f,86f),0f,0f);
            if (f.interact) carrier.Interact();
            if (f.clear) carrier.portals.Clear();
            if (f.blue) carrier.portals.TryPlace(Channel.Blue,carrier.Aim);
            if (f.orange) carrier.portals.TryPlace(Channel.Orange,carrier.Aim);
            if (f.lift && manager)
                foreach (Actuator device in manager.resetAlso)
                    if (device is SlideDeck deck) deck.SetActiveState(!deck.IsActive);
        }

        private void FixedUpdate()
        {
            if (body.position.y < killY)
            {
                if (manager) manager.ResetChamber();
                else carrier.ResetState();
                return;
            }

            Quaternion heading = Quaternion.Euler(0f, yaw, 0f) * body.rotation;
            body.MoveRotation(heading);
            yaw = 0f;
            Vector3 wish = heading * new Vector3(movement.x, 0f, movement.y) * walkSpeed;
            bool grounded = Physics.SphereCast(body.position, 0.295f, Vector3.down,
                out RaycastHit floor, 0.68f, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore) && floor.normal.y > 0.6f;
            if (grounded && floor.rigidbody && floor.rigidbody.TryGetComponent(out SlideDeck deck))
                wish += Vector3.ProjectOnPlane(deck.Velocity, Vector3.up);
            Vector3 horizontal = Vector3.ProjectOnPlane(body.linearVelocity, Vector3.up);
            Vector3 delta = wish - horizontal;
            if (grounded || movement.sqrMagnitude > 0f)
                body.AddForce(Vector3.ClampMagnitude(delta, (grounded ? 42f : 7f) *
                    Time.fixedDeltaTime), ForceMode.VelocityChange);
            if (grounded && jump) body.AddForce(Vector3.up * 5.4f, ForceMode.VelocityChange);
            jump = false;
        }

        private void OnGUI()
        {
            if (label == null) label = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold
            };
            float x = Screen.width * 0.5f;
            float y = Screen.height * 0.5f;
            Rect line = new Rect(x - 100f, y - 14f, 200f, 28f);
            GUI.color = Color.black;
            GUI.Label(new Rect(line.x + 1, line.y + 1, line.width, line.height), "+", label);
            GUI.color = Color.white;
            GUI.Label(line, "+", label);
            if (Time.time < until) GUI.Box(new Rect(x - 55f, y + 20f, 110f, 24f), message);
            string status = carrier.portals.Paired ? "PAIRED" :
                carrier.portals.Blue ? "BLUE" : carrier.portals.Orange ? "ORANGE" : "EMPTY";
            if (carrier.Held) status += "    /    CARRYING";
            if (manager) status += manager.IsSolved ? "    /    UNLOCKED" : "    /    LOCKED";
            GUI.Box(new Rect(x - 156f, 14f, 312f, 26f), status);
            string help = GameControls.UsingPad
                ? "LS Move    RS Look    LT / RT Gates    A Jump    X Carry    B Clear    RB Lifts    View Reset    Menu Release"
                : "WASD / Arrows Move    Space Jump    E Carry    Mouse Gates    C Clear    L Lifts    R Reset    Esc Release";
            if (Cursor.lockState!=CursorLockMode.Locked)
                help="Click or move a stick to resume";
            GUI.Box(new Rect(10f, Screen.height - 37f, Screen.width - 20f, 27f), help);
        }
    }
}
