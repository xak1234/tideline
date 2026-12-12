using UnityEngine;

namespace OffsetLab
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class Carrier : MonoBehaviour
    {
        public Transform eye;
        public PortalPair portals;
        [Min(0.1f)] public float reach = 3.1f;
        [Min(0.1f)] public float holdDistance = 1.75f;
        public LoadCube Held { get; private set; }
        public Ray Aim => new Ray(eye.position, eye.forward);
        public Vector3 HandPosition => Aim.GetPoint(holdDistance);
        private Rigidbody body;
        private Vector3 spawn;
        private Quaternion facing, eyeRotation;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            spawn = body.position;
            facing = body.rotation;
            eyeRotation = eye.localRotation;
        }

        public bool Interact()
        {
            if (Held)
            {
                Drop();
                return true;
            }
            if (!Physics.Raycast(Aim, out RaycastHit hit, reach, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore)) return false;
            if (!hit.rigidbody || !hit.rigidbody.TryGetComponent(out LoadCube cube)) return false;
            if (!cube.TryHold(this)) return false;
            Held = cube;
            return true;
        }

        public void Drop()
        {
            LoadCube cube = Held;
            Held = null;
            if (cube) cube.Release();
        }

        public void Cleanse()
        {
            if (portals) portals.Clear();
            if (Held) Held.Fizzle();
        }

        public void ResetState()
        {
            if (Held) Held.Respawn();
            if (portals) portals.Clear();
            body.position = spawn;
            body.rotation = facing;
            eye.localRotation = eyeRotation;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        private void OnDisable() => Drop();
    }
}
