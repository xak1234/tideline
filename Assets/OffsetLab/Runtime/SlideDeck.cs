using UnityEngine;
using UnityEngine.Events;

namespace OffsetLab
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SlideDeck : Actuator
    {
        public Vector3 localOffset = new Vector3(0f, 3f, 0f);
        [Min(0.1f)] public float speed = 1.8f;
        public UnityEvent<bool> arrived = new UnityEvent<bool>();
        private Rigidbody body;
        private Vector3 home;
        private bool requested, travelling;
        public override bool IsActive => requested;
        public Vector3 Velocity { get; private set; }
        public bool AtTarget => !travelling;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            home = body.position;
        }

        public override void SetActiveState(bool active)
        {
            if (requested == active) return;
            requested = active;
            travelling = true;
        }

        private void FixedUpdate()
        {
            Velocity = Vector3.zero;
            if (!travelling) return;
            Vector3 goal = requested ? home + transform.TransformDirection(localOffset) : home;
            if (body.position == goal)
            {
                travelling = false;
                arrived.Invoke(requested);
                return;
            }
            Vector3 next = Vector3.MoveTowards(body.position, goal, speed * Time.fixedDeltaTime);
            Velocity = (next - body.position) / Time.fixedDeltaTime;
            body.MovePosition(next);
        }

        public override void ResetState()
        {
            requested = travelling = false;
            Velocity = Vector3.zero;
            body.position = home;
        }
    }
}
