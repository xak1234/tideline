using UnityEngine;
using UnityEngine.Events;

namespace OffsetLab
{
    [DefaultExecutionOrder(-20)]
    public sealed class ChamberManager : MonoBehaviour
    {
        public PuzzleSignal[] required = new PuzzleSignal[0];
        public SlidingDoor exitDoor;
        public bool allowEmpty;
        public Carrier player;
        public LoadCube[] cubes = new LoadCube[0];
        public Actuator[] resetAlso = new Actuator[0];
        public UnityEvent<bool> solvedChanged = new UnityEvent<bool>();
        public bool IsSolved { get; private set; }

        private void Start() => Evaluate();
        private void FixedUpdate() => Evaluate();

        public bool AllActive()
        {
            if (required.Length == 0) return allowEmpty;
            foreach (PuzzleSignal signal in required)
                if (!signal || !signal.isActiveAndEnabled || !signal.IsActive) return false;
            return true;
        }

        public void Evaluate()
        {
            bool next = AllActive();
            if (exitDoor && exitDoor.IsActive != next) exitDoor.SetActiveState(next);
            if (next == IsSolved) return;
            IsSolved = next;
            solvedChanged.Invoke(next);
        }

        // Explicit membership keeps resets local when several managers share a scene.
        [ContextMenu("Reset chamber (Play Mode)")]
        public void ResetChamber()
        {
            if (!Application.isPlaying) return;
            if (player) player.ResetState();
            foreach (LoadCube cube in cubes) if (cube) cube.Respawn();
            foreach (PuzzleSignal signal in required) if (signal) signal.ResetState();
            foreach (Actuator device in resetAlso) if (device) device.ResetState();
            if (exitDoor) exitDoor.ResetState();
            Physics.SyncTransforms();
            Evaluate();
        }
    }
}
