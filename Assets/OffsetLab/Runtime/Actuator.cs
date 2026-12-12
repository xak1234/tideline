using UnityEngine;

namespace OffsetLab
{
    public interface IActivatable
    {
        void SetActiveState(bool active);
    }

    // The concrete base type makes Inspector references type-safe.
    public abstract class Actuator : MonoBehaviour, IActivatable
    {
        public abstract bool IsActive { get; }
        public abstract void SetActiveState(bool active);
        public abstract void ResetState();
    }
}
