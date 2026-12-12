using UnityEngine;
using UnityEngine.Events;

namespace OffsetLab
{
    public abstract class PuzzleSignal : MonoBehaviour
    {
        public Actuator[] directOutputs = new Actuator[0];
        public UnityEvent<bool> changed = new UnityEvent<bool>();
        public bool IsActive { get; private set; }

        protected void SetSignal(bool value)
        {
            if (value == IsActive) return;
            IsActive = value;
            foreach (Actuator target in directOutputs)
                if (target) target.SetActiveState(value);
            changed.Invoke(value);
        }

        public virtual void ResetState() => SetSignal(false);

        protected virtual void OnDisable() => SetSignal(false);
    }
}
