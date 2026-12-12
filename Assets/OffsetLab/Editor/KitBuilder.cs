using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace OffsetLab.EditorTools
{
    public static partial class KitBuilder
    {
        public const string Root = "Assets/OffsetLab/Generated";
        public const string ScenePath = Root + "/EquipmentBench.unity";
        private const string Prefabs = Root + "/Prefabs/";
        private static readonly Dictionary<string, Material> Paint = new Dictionary<string, Material>();

        [MenuItem("Tools/Offset Lab/Build Phase 1 kit")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Build in Edit Mode.");
            if (AssetDatabase.IsValidFolder(Root))
            {
                Debug.LogWarning("Offset Lab output already exists. No assets changed. Open the equipment bench or move the output folder first.");
                return;
            }
            if (!Shader.Find("Universal Render Pipeline/Lit") ||
                !Shader.Find("Universal Render Pipeline/Unlit"))
                throw new InvalidOperationException("Install Universal RP before building the kit.");

            Scene previous = SceneManager.GetActiveScene();
            bool single = SceneManager.sceneCount == 1 && string.IsNullOrEmpty(previous.path);
            if (single && !Application.isBatchMode && previous.isDirty)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                single = string.IsNullOrEmpty(previous.path);
            }
            Scene work = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,
                single ? NewSceneMode.Single : NewSceneMode.Additive);
            SceneManager.SetActiveScene(work);
            try
            {
                AssetDatabase.CreateFolder("Assets/OffsetLab", "Generated");
                AssetDatabase.CreateFolder(Root, "Prefabs");
                AssetDatabase.CreateFolder(Root, "Materials");
                Palette();
                Panel("PortalWall", 0f, true, "Ceramic");
                Panel("PortalFloor", -90f, true, "Ceramic");
                Panel("PortalCeiling", 90f, true, "Ceramic");
                Panel("BackWall", 0f, false, "Slate");
                Panel("Glass", 0f, false, "Window");
                Panel("Catwalk", -90f, false, "Steel");
                Frame("BlueGate", "Blue");
                Frame("OrangeGate", "Orange");
                Reject();
                Door("DoorEntry", true);
                Door("DoorExit", false);
                Deck("Lift", Vector3.up * 3f);
                Deck("Shuttle", Vector3.right * 3f);
                Cube();
                Plate();
                Field();
                Player();
                GameObject manager = new GameObject("ChamberManager");
                manager.AddComponent<ChamberManager>();
                Save(manager);
                SetUpBench();
                if (!EditorSceneManager.SaveScene(work, ScenePath))
                    throw new InvalidOperationException("Could not save the equipment bench.");
                AssetDatabase.SaveAssets();
                Debug.Log("OFFSET LAB | Built 18 prefabs and one equipment bench.");
            }
            finally
            {
                Paint.Clear();
                if (!single)
                {
                    SceneManager.SetActiveScene(previous);
                    EditorSceneManager.CloseScene(work, true);
                }
            }
        }

        [MenuItem("Tools/Offset Lab/Open equipment bench")]
        public static void OpenBench()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)) Build();
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) &&
                SceneManager.GetActiveScene().path != ScenePath &&
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        private static void Palette()
        {
            Paint.Clear();
            Colour("Ceramic", "#e9eee6");
            Colour("Slate", "#253840");
            Colour("Steel", "#456269");
            Colour("Rubber", "#10222a");
            Colour("Brass", "#eba751");
            Colour("Mint", "#58dbc0");
            Colour("Window", "#75c9ce54", false, true);
            Colour("Curtain", "#51efe04a", true, true);
            Colour("Beam", "#7af2de", true);
            Colour("Blue", "#28a9ff", true);
            Colour("Orange", "#ff7b1c", true);
            Colour("Red", "#ff3949", true);
            Colour("Green", "#40ff91", true);
            Colour("Ivory", "#ffedbb", true);
        }

        private static void Colour(string key, string hex, bool unlit = false, bool glass = false)
        {
            if (!ColorUtility.TryParseHtmlString(hex, out Color colour))
                throw new ArgumentException(hex, nameof(hex));
            Material material = new Material(Shader.Find("Universal Render Pipeline/" +
                (unlit ? "Unlit" : "Lit"))) { name = key };
            material.SetColor("_BaseColor", colour);
            if (!unlit) material.SetFloat("_Smoothness", 0.32f);
            if (glass)
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                material.SetOverrideTag("RenderType", "Transparent");
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.SetShaderPassEnabled("ShadowCaster", false);
                material.renderQueue = (int)RenderQueue.Transparent;
            }
            AssetDatabase.CreateAsset(material, Root + "/Materials/" + key + ".mat");
            Paint.Add(key, material);
        }

        private static GameObject Child(GameObject parent, string name, Vector3 position)
        {
            GameObject child = new GameObject(name);
            child.transform.SetParent(parent.transform, false);
            child.transform.localPosition = position;
            return child;
        }

        // Visual boxes never supply unintended colliders. All solids are explicit.
        private static Renderer Box(GameObject parent, string name, string paint,
            float x, float y, float z, float w, float h, float d)
        {
            GameObject shape = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(shape.GetComponent<Collider>());
            shape.name = name;
            shape.transform.SetParent(parent.transform, false);
            shape.transform.localPosition = new Vector3(x, y, z);
            shape.transform.localScale = new Vector3(w, h, d);
            Renderer mesh = shape.GetComponent<Renderer>();
            mesh.sharedMaterial = Paint[paint];
            if (paint == "Window" || paint == "Curtain")
                mesh.shadowCastingMode = ShadowCastingMode.Off;
            return mesh;
        }

        private static BoxCollider Solid(GameObject target, Vector3 size, Vector3 center = default)
        {
            BoxCollider box = target.AddComponent<BoxCollider>();
            box.size = size;
            box.center = center;
            return box;
        }

        private static Rigidbody Body(GameObject target, bool movingPart, float mass = 1f)
        {
            Rigidbody body = target.AddComponent<Rigidbody>();
            body.mass = mass;
            body.isKinematic = movingPart;
            body.useGravity = !movingPart;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            if (!movingPart) body.constraints = RigidbodyConstraints.FreezeRotation;
            return body;
        }

        private static void Save(GameObject root)
        {
            string path = Prefabs + root.name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path, out bool ok);
            Object.DestroyImmediate(root);
            if (!ok) throw new InvalidOperationException("Could not write " + path);
        }

        private static GameObject Asset(string name)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + name + ".prefab");
            return prefab ? prefab : throw new InvalidOperationException("Missing prefab " + name);
        }

        private static void Panel(string name, float angle, bool portal, string material)
        {
            GameObject root = new GameObject(name);
            GameObject face = Child(root, "Face", Vector3.zero);
            face.transform.localRotation = Quaternion.Euler(angle, 0f, 0f);
            Solid(face, new Vector3(4f, 4f, 0.2f));
            face.AddComponent<PanelFace>().finish = portal
                ? PanelFace.Finish.PortalSurface : PanelFace.Finish.NonPortal;
            bool window = material == "Window";
            Box(face, "Skin", material, 0f, 0f, 0f, 3.98f, 3.98f, 0.192f);
            if (!window) Box(face, "Backing", "Rubber", 0f, 0f, -0.09f, 4f, 4f, 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                Box(face, "Rail " + s, "Steel", s * 1.974f, 0f, 0f, 0.05f, 4f, 0.2f);
                Box(face, "Joint " + s, "Steel", 0f, s * 1.974f, 0f, 3.9f, 0.05f, 0.2f);
                if (!window)
                {
                    Box(face, "Index " + s, portal ? "Steel" : "Brass", s * 1.78f,
                        s * 1.86f, 0.098f, 0.22f, 0.032f, 0.004f);
                    Box(face, "Notch " + s, portal ? "Slate" : "Mint", s * 1.88f,
                        s * 1.77f, 0.098f, 0.028f, 0.12f, 0.004f);
                }
            }
            if (window)
            {
                for (int i = 0; i < 6; i++)
                    Box(face, "Frost " + i, "Ceramic", 0.58f * i - 1.45f, -0.43f, 0.098f,
                        0.22f, 0.045f, 0.004f);
            }
            else if (!portal)
            {
                for (int i = -6; i <= 6; i++)
                    Box(face, "Flute " + i, "Rubber", 0f, i * 0.27f, 0.098f,
                        3.54f, 0.045f, 0.004f);
            }
            Save(root);
        }

        private static void Frame(string name, string paint)
        {
            GameObject root = new GameObject(name);
            Box(root, "Recess", "Rubber", 0, 0, 0, 1.46f, 2.34f, 0.015f);
            for (int s = -1; s <= 1; s += 2)
            {
                Box(root, "Edge " + s, paint, s * 0.72f, 0, 0.015f, 0.08f, 2.4f, 0.025f);
                Box(root, "End " + s, paint, 0, s * 1.16f, 0.015f, 1.36f, 0.08f, 0.025f);
                for (int i = 0; i < (paint == "Blue" ? 1 : 2); i++)
                {
                    Renderer mark = Box(root, "Chevron " + s + "-" + i, paint, s * 0.15f,
                        i * 0.22f - (paint == "Blue" ? 0f : 0.11f), 0.02f, 0.34f, 0.035f, 0.01f);
                    mark.transform.localRotation = Quaternion.Euler(0f, 0f, -s * 27f);
                }
            }
            Save(root);
        }

        private static void Reject()
        {
            GameObject root = new GameObject("Miss");
            for (int s = -1; s <= 1; s += 2)
                Box(root, "Stroke " + s, "Red", 0f, 0f, 0f, 0.35f, 0.05f, 0.012f)
                    .transform.localRotation = Quaternion.Euler(0, 0, s * 45f);
            Save(root);
        }
    }
}
