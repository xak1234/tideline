using UnityEngine;
using UnityEngine.Events;

namespace OffsetLab
{
    public enum Channel { Blue, Orange }

    [DefaultExecutionOrder(40)]
    [RequireComponent(typeof(Carrier), typeof(AudioSource))]
    public sealed class PortalPair : MonoBehaviour
    {
        public GameObject blueFrame, orangeFrame, declineFlash;
        [Min(1f)] public float range = 65f;
        public UnityEvent<bool> placementResult = new UnityEvent<bool>();
        public Transform Blue { get; private set; }
        public Transform Orange { get; private set; }
        public bool Paired => Blue && Orange;
        private readonly ContactVolume nearby = new ContactVolume();
        private readonly ContactVolume clearance = new ContactVolume();
        private Carrier owner;
        private AudioSource source;
        private AudioClip accept, deny;

        private void Awake()
        {
            owner = GetComponent<Carrier>();
            source = GetComponent<AudioSource>();
            accept = Chirp(420f, 880f);
            deny = Chirp(210f, 64f);
        }

        private static AudioClip Chirp(float from, float to)
        {
            const int rate = 24000;
            float[] samples = new float[3840];
            float phase = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / samples.Length;
                phase += Mathf.Lerp(from, to, t) * (2f * Mathf.PI / rate);
                samples[i] = 0.24f * Mathf.Sin(phase) * Mathf.Sin(t * Mathf.PI);
            }
            AudioClip clip = AudioClip.Create("Offset tone", samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public bool TryPlace(Channel colour, Ray ray)
        {
            bool hitSomething = Physics.Raycast(ray, out RaycastHit hit, range,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            Transform other = colour == Channel.Blue ? Orange : Blue;
            if (!hitSomething || !hit.collider.TryGetComponent(out PanelFace face) ||
                !face.Fits(hit) || Overlaps(hit, other))
            {
                if (hitSomething)
                {
                    GameObject flash = Instantiate(declineFlash, hit.point + hit.normal * 0.025f,
                        Quaternion.FromToRotation(Vector3.forward, hit.normal));
                    Destroy(flash, 0.18f);
                }
                source.PlayOneShot(deny);
                placementResult.Invoke(false);
                return false;
            }

            Transform frame = colour == Channel.Blue ? Blue : Orange;
            if (!frame) frame = Instantiate(colour == Channel.Blue ? blueFrame : orangeFrame).transform;
            frame.SetPositionAndRotation(hit.point + hit.normal * 0.015f, face.transform.rotation);
            if (colour == Channel.Blue) Blue = frame;
            else Orange = frame;
            source.PlayOneShot(accept);
            placementResult.Invoke(true);
            return true;
        }

        private static bool Overlaps(RaycastHit hit, Transform other)
        {
            if (!other) return false;
            Vector3 local = other.InverseTransformPoint(hit.point);
            return Mathf.Abs(local.z) < 0.05f &&
                Mathf.Abs(local.x) < 2f * PanelFace.HalfWidth &&
                Mathf.Abs(local.y) < 2f * PanelFace.HalfHeight;
        }

        public void Clear()
        {
            if (Blue) Destroy(Blue.gameObject);
            if (Orange) Destroy(Orange.gameObject);
            Blue = Orange = null;
        }

        private void OnDisable() => Clear();

        private void OnDestroy()
        {
            if (accept) Destroy(accept);
            if (deny) Destroy(deny);
        }

        private void FixedUpdate()
        {
            if (!Paired) return;
            Scan(Blue, Orange);
            Scan(Orange, Blue);
        }

        private void Scan(Transform entry, Transform exit)
        {
            int count = nearby.Read(entry.position + entry.forward * 0.52f,
                new Vector3(PanelFace.HalfWidth, PanelFace.HalfHeight, 1.5f), entry.rotation);
            for (int i = 0; i < count; i++)
            {
                Rigidbody body = nearby[i].attachedRigidbody;
                if (!body || body.isKinematic) continue;
                bool isPlayer = body.gameObject == owner.gameObject;
                if (!isPlayer && (!body.TryGetComponent(out LoadCube cube) || !cube.CanPress)) continue;
                TryTransit(body, nearby[i].bounds.extents, isPlayer, entry, exit);
            }
        }

        private static float Extent(Vector3 normal, Vector3 half)
        {
            return Mathf.Abs(normal.x) * half.x + Mathf.Abs(normal.y) * half.y +
                   Mathf.Abs(normal.z) * half.z;
        }

        private bool Blocked(Vector3 center, Vector3 half, Rigidbody traveller, Rigidbody cargo)
        {
            int count = clearance.Read(center, half * 0.99f, Quaternion.identity);
            for (int i = 0; i < count; i++)
            {
                Rigidbody hit = clearance[i].attachedRigidbody;
                if (hit != traveller && (!cargo || hit != cargo))
                    return true;
            }
            return false;
        }

        private static bool Touches(Transform entry, Vector3 center, Vector3 half)
        {
            Vector3 p = entry.InverseTransformPoint(center);
            return p.z >= 0f && p.z <= Extent(entry.forward, half) + 0.055f &&
                Mathf.Abs(p.x) <= PanelFace.HalfWidth - 0.14f &&
                Mathf.Abs(p.y) <= PanelFace.HalfHeight - 0.14f;
        }

        private void TryTransit(Rigidbody body, Vector3 half, bool player,
            Transform entry, Transform exit)
        {
            float inward = -Vector3.Dot(body.linearVelocity, entry.forward);
            if (inward < -0.01f || (inward < 0.01f && entry.forward.y < 0.99f)) return;

            Rigidbody cargo = player && owner.Held ? owner.Held.GetComponent<Rigidbody>() : null;
            Vector3 loadHalf = cargo ? cargo.GetComponent<BoxCollider>().bounds.extents : Vector3.zero;
            if (!Touches(entry, body.position, half))
            {
                // A solid held box reaches a wall before the carrier's capsule.
                if (!cargo || !Touches(entry, cargo.position, loadHalf)) return;
                Vector3 p = entry.InverseTransformPoint(body.position);
                if (p.z < 0f || p.z > 1.42f || Mathf.Abs(p.x) > 0.62f || Mathf.Abs(p.y) > 1.06f)
                    return;
            }

            Quaternion turn = exit.rotation * Quaternion.Euler(0f, 180f, 0f) *
                Quaternion.Inverse(entry.rotation);
            Vector3 target = exit.position + exit.forward * (Extent(exit.forward, half) + 0.125f);
            if (Blocked(target, half, body, cargo)) return;
            Vector3 cargoTarget = target + exit.forward * 1.55f;
            if (cargo)
            {
                Vector3 span = (cargoTarget - target) * 0.5f;
                Vector3 padding = new Vector3(Mathf.Abs(span.x), Mathf.Abs(span.y), Mathf.Abs(span.z));
                if (Blocked(target + span, loadHalf + padding, body, cargo)) return;
            }

            Vector3 velocity = turn * body.linearVelocity;
            body.position = target;
            body.linearVelocity = velocity;
            if (!player) return;
            Vector3 heading = Vector3.ProjectOnPlane(turn * body.transform.forward, Vector3.up);
            if (heading.sqrMagnitude > 0.001f) body.rotation = Quaternion.LookRotation(heading);
            if (cargo)
            {
                cargo.position = cargoTarget;
                cargo.linearVelocity = velocity;
            }
        }
    }
}
