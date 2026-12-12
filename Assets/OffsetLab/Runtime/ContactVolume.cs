using System;
using UnityEngine;

namespace OffsetLab
{
    // Resample occupied volumes, including sleeping bodies. No stale trigger counts
    // after a collider is disabled, destroyed, teleported or picked up in place.
    internal sealed class ContactVolume
    {
        private Collider[] contacts = new Collider[8];
        public Collider this[int index] => contacts[index];

        public int Read(BoxCollider box)
        {
            Transform t = box.transform;
            Vector3 scale = t.lossyScale;
            Vector3 size = Vector3.Scale(box.size, new Vector3(
                Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
            return Read(t.TransformPoint(box.center), size * 0.5f, t.rotation);
        }

        public int Read(Vector3 center, Vector3 half, Quaternion rotation)
        {
            while (true)
            {
                int count = Physics.OverlapBoxNonAlloc(center, half, contacts,
                    rotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                if (count < contacts.Length) return count;
                Array.Resize(ref contacts, contacts.Length * 2);
            }
        }
    }
}
