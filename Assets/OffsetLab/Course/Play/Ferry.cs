using UnityEngine;

namespace OffsetLab.Tide
{
    public sealed class Ferry : MonoBehaviour
    {
        public SlideDeck platform;
        public CourseRoom room;
        private float aboard;

        private void FixedUpdate()
        {
            if (!room.Running || platform.IsActive || !room.manager.IsSolved)
            {
                aboard = 0;
                return;
            }
            Vector3 p = platform.transform.InverseTransformPoint(room.manager.player.transform.position);
            if (Mathf.Abs(p.x) > 1.13f || Mathf.Abs(p.z) > 1.11f || p.y < 0.65f || p.y > 1.1f)
            {
                aboard = 0;
                return;
            }
            if (aboard == 0) room.Toast("Ferry ready. Stand still to ride.");
            aboard += Time.fixedDeltaTime;
            if (aboard > 0.5f) platform.SetActiveState(true);
        }
    }
}
