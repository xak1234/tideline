using UnityEngine;

namespace OffsetLab.Tide
{
    // Hold the rider over the fan until their feet clear the upper platform.
    // Above the lip, normal movement takes them out of the column.
    [DefaultExecutionOrder(47)]
    public sealed class Updraft : Actuator
    {
        public Rigidbody rider;
        public Transform rotor;
        public LineRenderer[] rings;
        public Renderer rim;
        public Material on,off;
        public float height=6f;
        public override bool IsActive => running;
        public bool Lifting { get; private set; }
        private bool running;
        private float flow;
        private float angle;

        private void Awake() => ResetState();

        public override void SetActiveState(bool active)
        {
            running=active;
            if(!active) Lifting=false;
            rim.sharedMaterial=active ? on : off;
            foreach(LineRenderer ring in rings) ring.enabled=active;
        }

        public override void ResetState()
        {
            SetActiveState(false);
            flow=0;
            angle=0;
            rotor.localRotation=Quaternion.identity;
        }

        private void FixedUpdate()
        {
            if(!running) return;
            Vector3 delta=rider.position-transform.position;
            float y=delta.y;
            delta.y=0;
            float radius=Lifting ? 2.14f : 1.54f;
            if(delta.sqrMagnitude>radius*radius || y<0.3f || y>height+2.6f)
            {
                Lifting=false;
                return;
            }
            Lifting=true;
            Vector3 v=rider.linearVelocity;
            if(y<height+0.98f)
            {
                v.x=-delta.x*3.8f;
                v.z=-delta.z*3.8f;
            }
            v.y=Mathf.Clamp((height+1.36f-y)*5, -2.5f,5.9f)-Physics.gravity.y*Time.fixedDeltaTime;
            rider.linearVelocity=v;
        }

        private void Update()
        {
            if(!running) return;
            flow=Mathf.Repeat(flow+Time.deltaTime*0.49f,1);
            angle=Mathf.Repeat(angle+Time.deltaTime*136f,360);
            rotor.localRotation=Quaternion.Euler(0,angle,0);
            for(int i=0;i<rings.Length;i++)
            {
                float t=Mathf.Repeat(flow+i/(float)rings.Length,1);
                Transform ring=rings[i].transform;
                ring.localPosition=Vector3.up*(0.16f+t*(height+0.49f));
                ring.localScale=Vector3.one*(0.96f+t*0.2f);
                rings[i].widthMultiplier=0.012f+0.039f*Mathf.Sin(t*Mathf.PI);
            }
        }
    }
}
