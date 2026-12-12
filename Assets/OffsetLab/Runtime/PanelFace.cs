using UnityEngine;

namespace OffsetLab
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class PanelFace : MonoBehaviour
    {
        public enum Finish { PortalSurface, NonPortal }
        public Finish finish = Finish.NonPortal;
        public const float HalfWidth = 0.76f;
        public const float HalfHeight = 1.2f;
        private const float Rim = 0.06f;

        // Positive local Z is the usable side. Prefab roots and faces have unit scale.
        public bool Fits(RaycastHit hit)
        {
            if (finish != Finish.PortalSurface || !isActiveAndEnabled ||
                Vector3.Dot(hit.normal, transform.forward) < 0.999f) return false;
            BoxCollider box = GetComponent<BoxCollider>();
            Vector3 p = transform.InverseTransformPoint(hit.point) - box.center;
            return Mathf.Abs(p.x) + HalfWidth + Rim <= box.size.x * 0.5f &&
                   Mathf.Abs(p.y) + HalfHeight + Rim <= box.size.y * 0.5f;
        }
    }
}
