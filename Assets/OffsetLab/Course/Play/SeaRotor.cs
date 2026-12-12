using UnityEngine;

namespace OffsetLab.Tide
{
    public sealed class SeaRotor : MonoBehaviour
    {
        public float degreesPerSecond;
        private void Update() => transform.Rotate(Vector3.forward, degreesPerSecond * Time.deltaTime, Space.Self);
    }
}
