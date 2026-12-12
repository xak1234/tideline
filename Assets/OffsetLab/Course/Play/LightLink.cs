using UnityEngine;

namespace OffsetLab.Tide
{
    // Trace the continuous light from its fixture to the first solid surface.
    // A valid gate transforms both the point of incidence and the direction.
    [DefaultExecutionOrder(55)]
    public sealed class LightLink : MonoBehaviour
    {
        public PortalPair gates;
        public PuzzleSignal power;
        public LineRenderer incident,transmitted;
        public bool Linked { get; private set; }

        private static bool Covers(Transform frame,RaycastHit hit)
        {
            if(Vector3.Dot(frame.forward,hit.normal)<0.995f) return false;
            Vector3 p=frame.InverseTransformPoint(hit.point);
            return Mathf.Abs(p.z)<0.04f && Mathf.Abs(p.x)<PanelFace.HalfWidth &&
                Mathf.Abs(p.y)<PanelFace.HalfHeight;
        }

        private static bool Segment(LineRenderer line,Vector3 origin,Vector3 direction,out RaycastHit hit)
        {
            bool solid=Physics.Raycast(origin,direction,out hit,66f,Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            line.SetPosition(0,origin);
            line.SetPosition(1,solid ? hit.point : origin+direction*66f);
            return solid;
        }

        private void FixedUpdate()
        {
            Linked=false;
            incident.enabled=!power || power.IsActive;
            if (!incident.enabled) { transmitted.enabled=false; return; }
            Vector3 aim=transform.forward;
            if(Segment(incident,transform.position,aim,out RaycastHit a) && gates.Paired &&
                a.collider.TryGetComponent(out PanelFace face) && face.finish==PanelFace.Finish.PortalSurface)
            {
                bool blue=Covers(gates.Blue,a);
                if(blue || Covers(gates.Orange,a))
                {
                    Linked=true;
                    Transform entry=blue ? gates.Blue : gates.Orange;
                    Transform exit=blue ? gates.Orange : gates.Blue;
                    Quaternion q=exit.rotation*Quaternion.Euler(0,180,0)*Quaternion.Inverse(entry.rotation);
                    Vector3 from=exit.position+q*(a.point-entry.position)+exit.forward*0.037f;
                    if(Segment(transmitted,from,q*aim,out RaycastHit b) &&
                        b.collider.TryGetComponent(out LightCell cell)) cell.Illuminate();
                }
            }
            transmitted.enabled=Linked;
        }

        private void Update()
        {
            float width=0.31f+Mathf.Sin(Time.time*5f)*0.014f;
            incident.widthMultiplier=transmitted.widthMultiplier=width;
        }
    }
}
