using UnityEngine;

namespace OffsetLab.Tide
{
    // A landing checkpoint or a directional speed sensor, latched until reset.
    [RequireComponent(typeof(BoxCollider))]
    public sealed class PassSignal : PuzzleSignal
    {
        public Vector3 direction;
        [Min(0)] public float minimumSpeed;
        private void OnTriggerEnter(Collider c) => Sample(c);
        private void OnTriggerStay(Collider c) => Sample(c);
        private void Sample(Collider c)
        {
            Rigidbody b = c.attachedRigidbody;
            if (!b || IsActive || !b.TryGetComponent(out Carrier _)) return;
            if (minimumSpeed > 0 && Vector3.Dot(b.linearVelocity, direction.normalized) < minimumSpeed) return;
            SetSignal(true);
        }
    }
}
