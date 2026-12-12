using UnityEngine;

namespace OffsetLab
{
    [DefaultExecutionOrder(-40)]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class PressurePlate : PuzzleSignal
    {
        public Transform cap;
        [Min(0f)] public float travel = 0.065f;
        [Min(0.01f)] public float speed = 0.5f;
        public Renderer lamp;
        public Material idle, held;
        private readonly ContactVolume volume = new ContactVolume();
        private BoxCollider sensor;
        private Vector3 rest;

        private void Awake()
        {
            sensor = GetComponent<BoxCollider>();
            rest = cap.localPosition;
            lamp.sharedMaterial = idle;
        }

        private bool IsLoaded()
        {
            if (!sensor.enabled) return false;
            int count = volume.Read(sensor);
            for (int i = 0; i < count; i++)
            {
                Rigidbody body = volume[i].attachedRigidbody;
                if (!body) continue;
                if (body.TryGetComponent(out Carrier actor) && actor.isActiveAndEnabled)
                    return true;
                if (body.TryGetComponent(out LoadCube cube) && cube.CanPress)
                    return true;
            }
            return false;
        }

        private void FixedUpdate()
        {
            bool active = IsLoaded();
            if (active != IsActive) lamp.sharedMaterial = active ? held : idle;
            SetSignal(active);
            Vector3 target = rest + Vector3.down * (IsActive ? travel : 0f);
            cap.localPosition = Vector3.MoveTowards(cap.localPosition, target,
                speed * Time.fixedDeltaTime);
        }

        public override void ResetState()
        {
            cap.localPosition = rest;
            lamp.sharedMaterial = idle;
            base.ResetState();
        }

        protected override void OnDisable()
        {
            if (cap && lamp && sensor) ResetState();
            else base.OnDisable();
        }
    }
}
