using UnityEngine;

namespace OffsetLab.Tide
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class Departure : MonoBehaviour
    {
        public CourseRoom room;
        public bool returning;
        private void OnTriggerEnter(Collider other) => Check(other);
        private void OnTriggerStay(Collider other) => Check(other);
        private void Check(Collider other)
        {
            Rigidbody body = other.attachedRigidbody;
            if (!body || body.gameObject != room.manager.player.gameObject || !room.Running) return;
            if (returning) room.Travel(room.number - 1);
            else room.Board();
        }
    }
}
