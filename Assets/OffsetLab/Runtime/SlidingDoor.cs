using UnityEngine;

namespace OffsetLab
{
    public sealed class SlidingDoor : Actuator
    {
        public Rigidbody leaf;
        public Transform shutter;
        public BoxCollider safetyZone;
        public Renderer indicator;
        public Material locked, unlocked;
        public bool startOpen;
        [Min(0.1f)] public float rise = 2.9f;
        [Min(0.1f)] public float speed = 3.6f;
        private readonly ContactVolume volume = new ContactVolume();
        private Vector3 closed;
        private bool requested;
        public override bool IsActive => requested;
        public bool IsObstructed { get; private set; }
        public bool IsFullyOpen => (leaf.position - OpenPosition).sqrMagnitude < 0.0001f;
        private Vector3 OpenPosition => closed + transform.up * rise;

        private void Awake()
        {
            closed = leaf.position;
            ResetState();
        }

        public override void SetActiveState(bool active)
        {
            requested = active;
            indicator.sharedMaterial = active ? unlocked : locked;
        }

        private bool Occupied()
        {
            int count = volume.Read(safetyZone);
            for (int i = 0; i < count; i++)
            {
                Rigidbody body = volume[i].attachedRigidbody;
                if (body && body != leaf && !body.isKinematic) return true;
            }
            return false;
        }

        private void FixedUpdate()
        {
            // An approach to a fully locked leaf must never count as an obstruction.
            IsObstructed = !requested && leaf.position != closed && Occupied();
            Vector3 target = requested || IsObstructed ? OpenPosition : closed;
            if (leaf.position == target) return;
            Vector3 next = Vector3.MoveTowards(leaf.position, target, speed * Time.fixedDeltaTime);
            leaf.MovePosition(next);
            Retract(Vector3.Distance(next, closed));
        }

        // The shutter rolls into its header, so the visual and solid never protrude
        // into the floor above. The leaf body itself keeps unit scale.
        private void Retract(float distance)
        {
            float left = 1f - Mathf.Clamp01(distance / rise);
            if (left <= 0.0001f)
            {
                shutter.gameObject.SetActive(false);
                return;
            }
            shutter.localPosition = Vector3.down * (distance * 0.5f);
            shutter.localScale = new Vector3(1f, left, 1f);
            if (!shutter.gameObject.activeSelf) shutter.gameObject.SetActive(true);
        }

        public override void ResetState()
        {
            SetActiveState(startOpen);
            IsObstructed = false;
            leaf.position = requested ? OpenPosition : closed;
            Retract(requested ? rise : 0f);
        }
    }
}
