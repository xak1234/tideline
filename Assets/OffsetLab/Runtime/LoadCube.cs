using UnityEngine;

namespace OffsetLab
{
    [RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
    public sealed class LoadCube : MonoBehaviour
    {
        public Transform shell;
        [Min(0.01f)] public float dissolveSeconds = 0.42f;
        public float killY = -12f;
        public bool Dissolving { get; private set; }
        public bool IsHeld => holder;
        public bool CanPress => isActiveAndEnabled && !IsHeld && !Dissolving;
        private Rigidbody body;
        private BoxCollider shape;
        private Carrier holder;
        private Vector3 spawn, scale;
        private Quaternion rotation;
        private float remaining;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            shape = GetComponent<BoxCollider>();
            spawn = body.position;
            rotation = body.rotation;
            scale = shell.localScale;
        }

        internal bool TryHold(Carrier actor)
        {
            if (!CanPress) return false;
            holder = actor;
            body.useGravity = false;
            body.WakeUp();
            return true;
        }

        internal void Release()
        {
            holder = null;
            body.useGravity = true;
            body.linearVelocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            if (Dissolving)
            {
                remaining -= Time.fixedDeltaTime;
                float size = Mathf.Clamp01(remaining / dissolveSeconds);
                shell.localScale = scale * (size * size);
                if (remaining <= 0f) Respawn();
                return;
            }
            if (body.position.y < killY)
            {
                Respawn();
                return;
            }
            if (!holder) return;

            Vector3 error = holder.HandPosition - body.position;
            Vector3 fromEye = body.position - holder.eye.position;
            if (error.sqrMagnitude > 9f ||
                (Physics.Raycast(holder.eye.position, fromEye, out RaycastHit hit,
                    fromEye.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                 && hit.rigidbody != body && hit.rigidbody != holder.GetComponent<Rigidbody>()))
            {
                holder.Drop();
                return;
            }
            // A bounded physical grip. The box remains solid against walls and the grid.
            Vector3 desired = Vector3.ClampMagnitude(error * 14f, 10f);
            body.AddForce(desired - body.linearVelocity, ForceMode.VelocityChange);
        }

        public void Fizzle()
        {
            if (Dissolving) return;
            if (holder) holder.Drop();
            Dissolving = true;
            remaining = dissolveSeconds;
            shape.enabled = false;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
        }

        public void Respawn()
        {
            if (holder) holder.Drop();
            Dissolving = false;
            body.position = spawn;
            body.rotation = rotation;
            body.isKinematic = false;
            body.useGravity = true;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            shell.localScale = scale;
            shape.enabled = true;
            body.WakeUp();
        }

        private void OnDisable()
        {
            if (holder) holder.Drop();
        }
    }
}
