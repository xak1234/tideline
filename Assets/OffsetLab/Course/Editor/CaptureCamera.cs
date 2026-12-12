using System.IO;
using UnityEngine;
using UnityEditor;

namespace OffsetLab.Tide.EditorTools
{
    public static class CaptureCamera
    {
        [MenuItem("Tools/Offset Lab/Capture camera preview")]
        public static void Save()
        {
            if (!Camera.main) return;
            Directory.CreateDirectory("TidePreviews");
            string name = "TidePreviews/" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            Camera camera=Camera.main;
            RenderTexture target=RenderTexture.GetTemporary(1120,630,24,RenderTextureFormat.ARGB32);
            RenderTexture old=RenderTexture.active;
            camera.targetTexture=target;
            camera.Render();
            RenderTexture.active=target;
            Texture2D img=new Texture2D(1120,630,TextureFormat.RGB24,false);
            img.ReadPixels(new Rect(0,0,1120,630),0,0);
            img.Apply();
            File.WriteAllBytes(name+".jpg",img.EncodeToJPG(88));
            camera.targetTexture=null;
            RenderTexture.active=old;
            Object.Destroy(img);
            RenderTexture.ReleaseTemporary(target);
        }

    }
}
