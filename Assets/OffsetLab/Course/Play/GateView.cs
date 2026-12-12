using UnityEngine;
using UnityEngine.Rendering;

namespace OffsetLab.Tide
{
    // One non-recursive view for each gate. Output cameras are rendered by URP
    // before the main camera, with the destination wall as the near clip plane.
    [RequireComponent(typeof(Carrier))]
    public sealed class GateView : MonoBehaviour
    {
        public Material windowSource;
        private Camera main;
        private PortalPair pair;
        private readonly Lens[] lenses = new Lens[2];

        private sealed class Lens
        {
            public Camera camera;
            public GameObject plane;
            public Material material;
            public RenderTexture texture;
        }

        private void Start()
        {
            Carrier owner = GetComponent<Carrier>();
            main = owner.eye.GetComponent<Camera>();
            pair = owner.portals;
        }

        private Lens CreateLens()
        {
            Lens lens = new Lens();
            GameObject host = new GameObject("Gate camera");
            host.transform.SetParent(transform, false);
            Camera cam = host.AddComponent<Camera>();
            cam.CopyFrom(main);
            cam.enabled = false;
            cam.depth = main.depth - 5;
            cam.useOcclusionCulling = false;
            cam.allowMSAA = false;
            cam.cullingMask &= ~(1 << 2);
            lens.camera = cam;
            lens.plane = GameObject.CreatePrimitive(PrimitiveType.Quad);
            lens.plane.name = "Through view";
            lens.plane.layer = 2;
            lens.plane.transform.SetParent(transform, true);
            Collider hit = lens.plane.GetComponent<Collider>();
            hit.enabled = false;
            Destroy(hit);
            lens.material = new Material(windowSource);
            Renderer r = lens.plane.GetComponent<Renderer>();
            r.sharedMaterial = lens.material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return lens;
        }

        private void LateUpdate()
        {
            if (!main || !main.enabled || !pair.Paired)
            {
                Hide();
                return;
            }
            View(0, pair.Blue, pair.Orange);
            View(1, pair.Orange, pair.Blue);
        }

        private void View(int i, Transform entry, Transform exit)
        {
            Lens l = lenses[i] ?? (lenses[i] = CreateLens());
            Vector3 pos = main.transform.position;
            bool front = Vector3.Dot(pos - entry.position, entry.forward) > 0.065f;
            l.plane.SetActive(front);
            if (!front) { l.camera.enabled = false; return; }
            l.plane.transform.SetPositionAndRotation(entry.position + entry.forward * 0.036f,
                entry.rotation * Quaternion.Euler(0,180,0));
            l.plane.transform.localScale = new Vector3(1.36f,2.24f,1);
            int w = Mathf.Clamp(main.pixelWidth, 480, 1280);
            int h = Mathf.Max(240, Mathf.RoundToInt(w/main.aspect));
            if (!l.texture || l.texture.width != w || l.texture.height != h)
            {
                if (l.texture) { l.texture.Release(); Destroy(l.texture); }
                l.texture = new RenderTexture(w,h,24) { name = "Tide view", filterMode = FilterMode.Bilinear };
                l.camera.targetTexture = l.texture;
                l.material.SetTexture("_GateTex", l.texture);
            }
            Camera c = l.camera;
            Quaternion q = exit.rotation * Quaternion.Euler(0,180,0) * Quaternion.Inverse(entry.rotation);
            c.transform.SetPositionAndRotation(exit.position + q * (pos - entry.position), q * main.transform.rotation);
            c.aspect = main.aspect;
            c.fieldOfView = main.fieldOfView;
            c.ResetProjectionMatrix();
            Vector3 normal = c.worldToCameraMatrix.MultiplyVector(exit.forward).normalized;
            Vector3 point = c.worldToCameraMatrix.MultiplyPoint(exit.position + exit.forward * 0.055f);
            c.projectionMatrix = c.CalculateObliqueMatrix(new Vector4(normal.x, normal.y, normal.z,
                -Vector3.Dot(normal, point)));
            c.enabled = Vector3.Dot(main.transform.forward, entry.position - pos) > -1.5f;
        }

        private void Hide()
        {
            foreach (Lens l in lenses)
                if (l != null && l.camera) { l.camera.enabled = false; l.plane.SetActive(false); }
        }

        private void OnDisable() => Hide();
        private void OnDestroy()
        {
            foreach (Lens l in lenses)
            {
                if (l == null) continue;
                if (l.camera) l.camera.targetTexture = null;
                if (l.texture) { l.texture.Release(); Destroy(l.texture); }
                if (l.material) Destroy(l.material);
            }
        }
    }
}
