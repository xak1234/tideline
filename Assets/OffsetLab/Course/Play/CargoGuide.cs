using UnityEngine;

namespace OffsetLab.Tide
{
    // Correct only the lateral drift of a loose box close to a linked floor socket.
    // The rigidbody still falls and PortalPair owns the transfer and exit checks.
    [RequireComponent(typeof(ChamberManager))]
    public sealed class CargoGuide : MonoBehaviour
    {
        public Transform tile;
        private ChamberManager manager;
        private void Awake() => manager=GetComponent<ChamberManager>();

        private void FixedUpdate()
        {
            PortalPair pair=manager.player.portals;
            if (!pair.Paired || !tile) return;
            Transform floor=pair.Blue.forward.y>0.99f ? pair.Blue : pair.Orange;
            if(floor.forward.y<0.99f || (floor.position-tile.position).sqrMagnitude>0.08f) return;
            foreach(LoadCube cube in manager.cubes)
            {
                if (!cube || !cube.CanPress) continue;
                Rigidbody body=cube.GetComponent<Rigidbody>();
                Vector3 delta=floor.position-body.position;
                if(delta.y>0 || delta.y < -2.5f || body.linearVelocity.y>0.1f) continue;
                delta.y=0;
                if (delta.sqrMagnitude>1.55f*1.55f || delta.sqrMagnitude<0.004f) continue;
                Vector3 speed=Vector3.ClampMagnitude(delta*9f,4.8f);
                speed.y=body.linearVelocity.y;
                body.linearVelocity=speed;
            }
        }
    }
}
