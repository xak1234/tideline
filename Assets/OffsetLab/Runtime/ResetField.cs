using UnityEngine;

namespace OffsetLab
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class ResetField : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other) => Clean(other);
        private void OnTriggerStay(Collider other) => Clean(other);

        private static void Clean(Collider other)
        {
            Rigidbody body = other.attachedRigidbody;
            if (!body) return;
            if (body.TryGetComponent(out Carrier player)) player.Cleanse();
            else if (body.TryGetComponent(out LoadCube cube)) cube.Fizzle();
        }
    }
}
