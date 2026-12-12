using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        private const string Root = Route.Folder;
        private const string Art = Root + "/Art/";
        private const string ResourcesDir = Root + "/Resources/";
        private const string Prefabs = "Assets/OffsetLab/Generated/Prefabs/";
        private static readonly Dictionary<string, Material> Palette = new Dictionary<string, Material>();
        private static VolumeProfile profile;
        private static Material M(string key) => Palette[key];

        private static Color Html(string hex)
        {
            if (!ColorUtility.TryParseHtmlString("#"+hex, out Color value)) throw new ArgumentException(hex);
            return value;
        }

        private static Material Paint(string id, string hex, float metal = 0, float smooth = 0.4f,
            float glow = 0f, string shader = "Universal Render Pipeline/Lit")
        {
            string path = Art + id + ".mat";
            Material paint = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!paint)
            {
                Shader program = Shader.Find(shader);
                if (!program) throw new InvalidOperationException("Missing shader " + shader);
                paint = new Material(program) { name = id };
                if (paint.HasProperty("_BaseColor")) paint.SetColor("_BaseColor",Html(hex));
                if (paint.HasProperty("_Metallic")) paint.SetFloat("_Metallic",metal);
                if (paint.HasProperty("_Smoothness")) paint.SetFloat("_Smoothness",smooth);
                if (glow > 0)
                {
                    paint.EnableKeyword("_EMISSION");
                    paint.SetColor("_EmissionColor",Html(hex).linear * glow);
                }
                AssetDatabase.CreateAsset(paint,path);
            }
            Palette[id] = paint;
            return paint;
        }

        // Tileable machined finishes, with a recessed seam and a narrow specular lip.
        // Bake once at edit time. All instances share the imported textures.
        private static void Finish(string name, bool grille, params Material[] targets)
        {
            string path = Art + name + ".png";
            Texture2D map = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (!map)
            {
                const int n = 512;
                var random = new System.Random(grille ? 105 : 93);
                var tex = new Texture2D(n,n,TextureFormat.RGB24,false);
                Color32[] pixels = new Color32[n*n];
                for (int j=0;j<n;j++)
                {
                    float brush = (float)random.NextDouble()*5f;
                    for (int i=0;i<n;i++)
                    {
                        int edge = Mathf.Min(Mathf.Min(i,n-1-i), Mathf.Min(j,n-1-j));
                        float detail = Mathf.PerlinNoise(12f*i/n,12f*j/n)*9f;
                        float v = 233 + brush + detail + (float)random.NextDouble()*6;
                        float groove = j%16;
                        if (grille) v -= groove < 3 ? 55 : groove == 3 ? -7 : 0;
                        if (edge < 2) v = 86;
                        else if (edge < 5) v = edge==2 ? 252 : 186;
                        else if (edge < 18) v -= 28f*(18-edge)/13;
                        float dx = Mathf.Min(i,n-1-i)-15f;
                        float dy = Mathf.Min(j,n-1-j)-15f;
                        float r = dx*dx+dy*dy;
                        if (r < 18) v = r<7 ? 58 : dy<0 ? 252 : 130;
                        byte b = (byte)Mathf.Clamp(v,0,255);
                        pixels[j*n+i] = new Color32(b,b,b,255);
                    }
                }
                tex.SetPixels32(pixels);
                tex.Apply();
                File.WriteAllBytes(path,tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                imp.mipmapEnabled = true;
                imp.filterMode = FilterMode.Trilinear;
                imp.anisoLevel = 8;
                imp.textureCompression = TextureImporterCompression.CompressedHQ;
                imp.SaveAndReimport();
                map = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }
            foreach (Material target in targets)
            {
                if (target.GetTexture("_BaseMap") == map) continue;
                target.SetTexture("_BaseMap",map);
                EditorUtility.SetDirty(target);
            }
        }

        private static void Materials()
        {
            Palette.Clear();
            Paint("Ink","142732",0.32f);
            Paint("Steel","4c6672",0.55f,0.52f);
            Paint("Deck","586f75",0.24f,0.33f);
            Paint("Wall","647c85",0.32f);
            Paint("Enamel","fafdf4",0.03f,0.48f,0.13f);
            Paint("Rubber","0f1d24",0.03f,0.23f);
            Paint("Gold","efa747",0.38f,0.43f);
            Paint("Copper","bf6835",0.56f,0.48f);
            Paint("Jade","18887c",0.38f,0.42f);
            Paint("Paper","efefd9",0.1f);
            Paint("Lamp","e4f7ef",0,0.46f,3.5f);
            Paint("Amber","ffb449",0,0.34f,2.3f);
            Paint("Mint","5af1c4",0,0.4f,2.25f);
            Paint("Blue","28a9ff",0,0.37f,2.7f);
            Paint("Orange","ff7b1c",0,0.42f,2.35f);
            Paint("Fail","ff4056",0,0.4f,2f);
            Paint("Sea","287487",0,0,0,"OffsetLab/TidalWater");
            Paint("View","ffffff",0,0,0,"OffsetLab/Through");
            Paint("Type","ffffff",0,0,0,"OffsetLab/HullType");
            Finish("BakedEnamel",false,M("Enamel"),M("Wall"),M("Deck"));
            Finish("BakedRibs",true,M("Ink"),M("Steel"));

            string path = Art+"TideLighting.asset";
            profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (!profile)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile,path);
                Bloom bloom = profile.Add<Bloom>();
                bloom.intensity.Override(0.24f);
                bloom.threshold.Override(1.05f);
                bloom.scatter.Override(0.6f);
                AssetDatabase.AddObjectToAsset(bloom,profile);
                Vignette shade = profile.Add<Vignette>();
                shade.intensity.Override(0.18f);
                shade.smoothness.Override(0.38f);
                AssetDatabase.AddObjectToAsset(shade,profile);
                Tonemapping tone = profile.Add<Tonemapping>();
                tone.mode.Override(TonemappingMode.Neutral);
                AssetDatabase.AddObjectToAsset(tone,profile);
                EditorUtility.SetDirty(profile);
            }
            AssetDatabase.SaveAssets();
        }

        private static GameObject Node(string name, Transform parent, Vector3 position)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent,false);
            go.transform.localPosition = position;
            return go;
        }

        private static GameObject Form(Transform group, string name, string finish, Vector3 p,
            Vector3 size, bool solid=false, PrimitiveType shape=PrimitiveType.Cube)
        {
            GameObject obj = GameObject.CreatePrimitive(shape);
            obj.name = name;
            obj.transform.SetParent(group,false);
            obj.transform.localPosition = p;
            obj.transform.localScale = size;
            if (!solid) Object.DestroyImmediate(obj.GetComponent<Collider>());
            Renderer r = obj.GetComponent<Renderer>();
            r.sharedMaterial = M(finish);
            if (shape != PrimitiveType.Cube || finish=="Sea") r.shadowCastingMode = ShadowCastingMode.Off;
            return obj;
        }

        private static Renderer Part(Transform t, string colour,float x,float y,float z,
            float w,float h,float d, string name="Trim")
        {
            return Form(t,name,colour,new Vector3(x,y,z),new Vector3(w,h,d)).GetComponent<Renderer>();
        }

        private static Transform Tube(Transform t, string colour, Vector3 a, Vector3 b, float radius)
        {
            Transform pipe = Form(t,"Conduit",colour,(a+b)*0.5f,
                new Vector3(radius*2f,Vector3.Distance(a,b)*0.5f,radius*2f),false,PrimitiveType.Cylinder).transform;
            pipe.localRotation=Quaternion.FromToRotation(Vector3.up,(b-a).normalized);
            return pipe;
        }

        private static void Words(Transform parent,string value,Vector3 pos,float size,string colour="eaf7ed",float yaw=0)
        {
            GameObject g = Node("Sign "+value,parent,pos);
            TextMesh label = g.AddComponent<TextMesh>();
            label.font = UnityEngine.Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.GetComponent<MeshRenderer>().sharedMaterial = M("Type");
            label.gameObject.AddComponent<SignFace>();
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 88;
            label.characterSize = size/8.8f;
            label.fontStyle = FontStyle.Bold;
            label.color = Html(colour);
            label.text = value;
            g.transform.localRotation = Quaternion.Euler(0,yaw,0);
        }

        private static void SaveResource(GameObject g)
        {
            string path = ResourcesDir + g.name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(g,path,out bool ok);
            Object.DestroyImmediate(g);
            if (!ok) throw new InvalidOperationException(path);
        }

        private static void Projector()
        {
            if (File.Exists(ResourcesDir+"TideProjector.prefab")) return;
            GameObject g = new GameObject("TideProjector");
            ProjectorRig rig = g.AddComponent<ProjectorRig>();
            Transform t = g.transform;
            ShapeProjector(t,rig);
            foreach (Renderer r in g.GetComponentsInChildren<Renderer>())
            {
                r.shadowCastingMode=ShadowCastingMode.Off;
                r.gameObject.layer=2;
            }
            t.localPosition=new Vector3(0.144f,-0.124f,0.226f);
            t.localRotation=Quaternion.Euler(-9,-17,-5);
            t.localScale=Vector3.one*0.68f;
            SaveResource(g);
        }
    }
}
