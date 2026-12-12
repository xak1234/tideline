using UnityEngine;

namespace OffsetLab.Tide
{
    // A receiver holds its completed charge so that both gates can be reused.
    [DefaultExecutionOrder(62)]
    [RequireComponent(typeof(SphereCollider))]
    public sealed class LightCell : PuzzleSignal
    {
        public Renderer[] bars;
        public Material dark,charging,online;
        public CourseRoom room;
        public string label;
        public float chargeSeconds=0.65f;
        public float Charge { get; private set; }
        private bool lit;
        private int painted=-1;

        public void Illuminate() => lit=true;

        private void FixedUpdate()
        {
            if(!IsActive && room.Running)
            {
                float step=Time.fixedDeltaTime/Mathf.Max(0.1f,chargeSeconds);
                Charge=Mathf.Clamp01(Charge+(lit ? step : -step*1.7f));
                if(Charge>=1f)
                {
                    SetSignal(true);
                    room.Toast(label+" online");
                }
                RefreshDial();
            }
            lit=false;
        }

        private void RefreshDial()
        {
            int state=IsActive ? bars.Length+1 : Mathf.FloorToInt(Charge*bars.Length);
            if(state==painted) return;
            painted=state;
            for(int i=0;i<bars.Length;i++)
                bars[i].sharedMaterial=IsActive ? online : i<state ? charging : dark;
        }

        public override void ResetState()
        {
            base.ResetState();
            Charge=0;
            lit=false;
            RefreshDial();
        }
    }
}
