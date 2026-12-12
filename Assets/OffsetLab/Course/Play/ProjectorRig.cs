using UnityEngine;

namespace OffsetLab.Tide
{
    public sealed class ProjectorRig : MonoBehaviour
    {
        public Transform spindle;
        public Renderer[] diodes;
        public Renderer blueLamp, orangeLamp, pulse;
        public Material blue, orange, idle, denied, pulseSource;
        private Carrier actor;
        private Rigidbody body;
        private Vector3 origin;
        private Quaternion angle;
        private float time, response, orbit;
        private Transform lastBlue, lastOrange;
        private Vector3 oldBlue, oldOrange;
        private LineRenderer linkPulse;
        private Vector3 destination;
        private Material traceMaterial;

        public static void Equip(Carrier owner)
        {
            if (owner.eye.GetComponentInChildren<ProjectorRig>(true)) return;
            GameObject kit = Instantiate(Resources.Load<GameObject>("TideProjector"), owner.eye, false);
            kit.GetComponent<ProjectorRig>().Bind(owner);
        }

        private void Bind(Carrier owner)
        {
            actor = owner;
            body = owner.GetComponent<Rigidbody>();
            origin = transform.localPosition;
            angle = transform.localRotation;
            owner.portals.placementResult.AddListener(React);
            GameObject trace = new GameObject("Link pulse");
            trace.layer = 2;
            trace.transform.SetParent(transform, false);
            linkPulse = trace.AddComponent<LineRenderer>();
            linkPulse.positionCount = 2;
            linkPulse.useWorldSpace = true;
            linkPulse.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            linkPulse.enabled = false;
            traceMaterial = new Material(pulseSource);
            linkPulse.sharedMaterial = traceMaterial;
        }

        private void OnDestroy()
        {
            if (traceMaterial) Destroy(traceMaterial);
            if (actor && actor.portals) actor.portals.placementResult.RemoveListener(React);
        }

        private void React(bool ok)
        {
            PortalPair links = actor.portals;
            bool orangeShot = links.Orange && (links.Orange != lastOrange ||
                links.Orange.position != oldOrange);
            bool blueShot = links.Blue && (links.Blue != lastBlue || links.Blue.position != oldBlue);
            Material colour = !ok ? denied : orangeShot && !blueShot ? orange : blue;
            foreach (Renderer r in diodes) r.sharedMaterial = colour;
            pulse.sharedMaterial = colour;
            response = 1f;
            linkPulse.enabled = ok;
            if (ok)
            {
                Transform active = orangeShot && !blueShot ? links.Orange : links.Blue;
                if (!active) active = links.Orange;
                destination = active.position;
                traceMaterial.SetColor("_BaseColor", colour.GetColor("_BaseColor") * 2.2f);
            }
            orbit += orangeShot ? -55f : 55f;
            Remember(links);
        }

        private void Remember(PortalPair links)
        {
            lastBlue = links.Blue;
            lastOrange = links.Orange;
            if (lastBlue) oldBlue = lastBlue.position;
            if (lastOrange) oldOrange = lastOrange.position;
        }

        private void LateUpdate()
        {
            if (!actor) return;
            PortalPair links = actor.portals;
            Remember(links);
            blueLamp.sharedMaterial = links.Blue ? blue : idle;
            orangeLamp.sharedMaterial = links.Orange ? orange : idle;
            float pace = Mathf.Clamp01(Vector3.ProjectOnPlane(body.linearVelocity, Vector3.up).magnitude / 4f);
            time += Time.deltaTime * (1.8f + 7.8f * pace);
            response = Mathf.MoveTowards(response, 0, Time.deltaTime * 4.3f);
            pulse.enabled = response > 0.54f;
            float kick = Mathf.Sin(response * Mathf.PI);
            float lower = actor.Held ? 0.045f : 0;
            transform.localPosition = origin + new Vector3(0.006f * pace * Mathf.Sin(time),
                0.0025f * Mathf.Cos(time * 2) - lower, -0.027f * kick);
            transform.localRotation = angle * Quaternion.Euler(-5f * kick, 0, pace * Mathf.Sin(time) * 1.6f);
            orbit = Mathf.MoveTowards(orbit, 0, Time.deltaTime * 108f);
            spindle.localRotation = Quaternion.Euler(0, 0, orbit + 8f * Mathf.Sin(time * 0.42f));
            if (linkPulse.enabled)
            {
                linkPulse.SetPosition(0, transform.TransformPoint(0,0.028f,0.158f));
                linkPulse.SetPosition(1,destination);
                linkPulse.startWidth=0.009f*response;
                linkPulse.endWidth=0.044f*response;
                if (response < 0.42f || !links.Blue && !links.Orange) linkPulse.enabled=false;
            }
        }
    }
}
