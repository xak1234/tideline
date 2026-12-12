using UnityEngine;

namespace OffsetLab.Tide
{
    // Both existing doors now have enclosed destinations. All additions are
    // scoped to this scene so the Phase 1 prefab and bench files stay intact.
    public sealed class BenchLink : MonoBehaviour
    {
        [System.NonSerialized] public ChamberManager manager;
        private bool entering;
        private bool inside;

        private void Update()
        {
            if (!manager || !manager.player || entering) return;
            Vector3 p = manager.player.transform.position;
            inside = p.z > 3.1f && Mathf.Abs(p.x - 4f) < 1.24f && p.y < 2.5f;
            if (p.z > 4.15f && p.z < 5.9f && Mathf.Abs(p.x) < 1.18f &&
                p.y < 2.5f && manager.IsSolved && manager.exitDoor.IsFullyOpen)
            {
                entering = true;
                Route.Load(0);
            }
            else if (inside && p.z > 4.3f)
            {
                entering = true;
                Route.Load(0);
            }
        }

        private void OnGUI()
        {
            if (inside) GUI.Box(new Rect(Screen.width * 0.5f - 138, Screen.height * 0.62f, 276, 30),
                "Walk onto the pad to start Intake");
        }
    }
}
