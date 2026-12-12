using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        // Build the fine trim in the prefab's local frame. Each finish uses a
        // single shared mesh, even where a strip repeats around a curved rim.
        private sealed class Inlay
        {
            private readonly List<Vector3> vertices = new List<Vector3>();
            private readonly List<int> faces = new List<int>();
            private readonly List<Vector2> uv = new List<Vector2>();

            // Profile samples are local depth and radius. Non-circular sections
            // are used for the soft rectangular contours on the lower shell.
            public void Sweep(Matrix4x4 frame, float start, float arc, float roundness,
                              int sides, params float[] profile)
            {
                int count = profile.Length / 2;
                int first = vertices.Count;
                bool closed = Mathf.Approximately(arc, 360f);
                for (int i=0; i <= sides; i++)
                {
                    float u = (float)i / sides;
                    float a = (start + arc * u) * Mathf.Deg2Rad;
                    float x = Mathf.Cos(a), y = Mathf.Sin(a);
                    x = Mathf.Sign(x) * Mathf.Pow(Mathf.Abs(x),roundness);
                    y = Mathf.Sign(y) * Mathf.Pow(Mathf.Abs(y),roundness);
                    for (int j=0; j<count; j++)
                    {
                        float radius = profile[j*2+1];
                        Vector3 point = new Vector3(x*radius,y*radius,profile[j*2]);
                        vertices.Add(0.001f * frame.MultiplyPoint3x4(point));
                        uv.Add(new Vector2(u,(float)j/(count-1)));
                        if (i==sides || j==count-1) continue;
                        int b = first + i*count + j;
                        int c = closed && i==sides-1 ? first+j : b+count;
                        faces.Add(b); faces.Add(c); faces.Add(b+1);
                        faces.Add(b+1); faces.Add(c); faces.Add(c+1);
                    }
                }
            }

            public void Ring(Matrix4x4 frame, params float[] points) =>
                Sweep(frame,0,360,1,64,points);

            public void Bake(Transform owner, string finish)
            {
                string name = "Detail_" + finish;
                string path = Art + name + ".asset";
                Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (!mesh)
                {
                    if (vertices.Count > 65534) throw new InvalidOperationException(name);
                    mesh = new Mesh {name=name};
                    mesh.SetVertices(vertices);
                    mesh.SetUVs(0, uv);
                    mesh.SetTriangles(faces,0);
                    mesh.RecalculateNormals();
                    mesh.RecalculateTangents();
                    mesh.RecalculateBounds();
                    AssetDatabase.CreateAsset(mesh,path);
                }
                GameObject item = Node(name,owner,Vector3.zero);
                item.AddComponent<MeshFilter>().sharedMesh=mesh;
                item.AddComponent<MeshRenderer>().sharedMaterial=M(finish);
            }
        }

        private static void DetailProjector(Transform owner)
        {
            Paint("TideGlass","ffffff",0,0,0,"OffsetLab/Optics");
            Paint("Satin","596268",0.52f,0.37f);
            Paint("Seal","15191f",0.06f,0.45f);
            var dark = new Inlay();
            var satin = new Inlay();
            var skin = new Inlay();
            var white = new Inlay();
            var glass = new Inlay();
            var light = new Inlay();
            var warm = new Inlay();
            var rubber = new Inlay();
            Matrix4x4 axis = Matrix4x4.identity;
            // The two glass windows sit inside stepped, finely fluted bezels.
            for (int sign=-1; sign<=1; sign+=2)
            {
                Matrix4x4 lens = Matrix4x4.Translate(new Vector3(0,26*sign,0));
                dark.Ring(lens,122,24,126,25.9f,145,25.9f,149,25.5f,150,24.6f,150,17.2f,146,16.8f);
                satin.Ring(lens,140,25.6f,140.6f,26,142,26,142.4f,25.7f);
                satin.Ring(lens,148,25.3f,150,25.3f,151.1f,24.7f,151.3f,23,151,22.4f,149.9f,22);
                dark.Ring(lens,149.6f,22.8f,151.9f,22.1f,152.2f,21.2f,152.2f,19,151,18.1f,147.8f,17.7f);
                for (int i=0;i<64;i++)
                    satin.Sweep(lens,i*5.625f,3,1,2,142.4f,25.85f,143,26.22f,146.7f,26.2f,147.4f,25.61f);
                glass.Ring(lens,149,18.7f,150.4f,17.6f,151.5f,14.1f,152.3f,9,152.9f,4,153,0);
                (sign>0 ? warm : light).Ring(lens,150,18.7f,150.5f,18.5f,150.6f,18.1f,150,17.8f);

                float a=sign==1 ? 0 : 180;
                Matrix4x4 body=Matrix4x4.Scale(new Vector3(1,1.03f,1));
                dark.Sweep(body,a+9,162,1,64,-92,72,-91.8f,72.6f,-90.9f,72.8f,-90.6f,72.1f);
                dark.Sweep(body,a+13,154,1,60,95,62.4f,95.5f,63.5f,96.5f,63.4f,97,62.3f);
                dark.Sweep(body,a+42,96,1,40,-43,68,-42,69.4f,-37,69.3f,-36,68);
                // Thin inset channel markers at the upper and lower edges.
                float centre=sign>0 ? 155 : 25;
                foreach (float orientation in new[]{centre,360-centre})
                {
                    dark.Sweep(body,orientation-3,6,1,8,100,61,101,63.5f,119,61.5f,120,59);
                    (orientation<180 ? warm : light).Sweep(body,orientation-1.6f,3.2f,1,6,
                        102,63,103,63.7f,117,62,118,60);
                }
                // Side ferrules and recessed fasteners on the support spine.
                Matrix4x4 plate=Matrix4x4.Rotate(Quaternion.Euler(0,sign*90,0));
                for(int j=0;j<2;j++)
                {
                    float z=j==0 ? -53 : 68;
                    float offset=j==0 ? 64 : 58;
                    foreach (int side in new[]{-1,1})
                    {
                        Matrix4x4 fastener=Matrix4x4.Translate(new Vector3(0,side*28,z))*plate;
                        dark.Sweep(fastener,0,360,1,20,offset-11,5.5f,offset+1.4f,5.5f,offset+2.5f,4.5f,offset+2.5f,0);
                        satin.Sweep(fastener,0,360,1,16,offset+2,3.7f,offset+3.2f,3.5f,offset+3.5f,2.9f,offset+3.5f,1.6f,offset+2.5f,1.4f);
                    }
                }
            }

            glass.Ring(axis,-39,36,-36,38.1f,38,38.1f,41,36);
            // Rear cap and concentric indicator rings are visible in first person.
            satin.Ring(axis,-134,25,-134.2f,26,-134,28,-131,30,-129,31);
            dark.Ring(axis,-129,34,-130.2f,36,-130,42,-127,45,-124,45);
            white.Ring(axis,-125,50,-126,52,-124.7f,55,-123,57,-121,59,-120,58);
            for(int i=0;i<28;i++)
                satin.Sweep(axis,i*360f/28f,6,1,3,-130.4f,37,-130.6f,39.5f,-130.3f,41.9f);

            Matrix4x4 handle=Matrix4x4.TRS(new Vector3(0,-46,-65),Quaternion.Euler(105,0,0),new Vector3(0.8f,1,1));
            rubber.Sweep(handle,0,360,.67f,48,0,34,23,37,34,35,43,30,58,28,96,28.8f,
                120,30,133,32,139,34,146,34,151,30,152,0);
            dark.Sweep(handle,0,360,.67f,48,17,33,20,38,27,38.5f,35,35,40,31,42,29);
            for(int j=0;j<11;j++)
            {
                float z=47+j*6.8f;
                float r=28.5f+j*.13f+Mathf.Max(0,59-z)*.09f;
                dark.Sweep(handle,2,176,.67f,28,z,r-.9f,z+.7f,r+.55f,z+3,r+.65f,z+4,r-1);
            }
            skin.Sweep(handle,195,150,.65f,36,24,34,29,38.3f,36,37.6f,51,32.6f,112,33.4f,
                127,35,138,36,142,34,143,31);
            satin.Sweep(handle,0,360,.67f,48,140,33,142,35.3f,146,35.3f,149,33,149,31);
            dark.Sweep(handle,0,360,.67f,48,148,30,150,33,153,32.2f,155,29,155,0);
            for(int i=0;i<2;i++)
            {
                float start= i==0 ? 203 : 319;
                dark.Sweep(handle,start,18,.65f,12,48,32,50,33,112,34,118,33);
                satin.Sweep(handle,start+7,4,.65f,6,51,33,55,33.25f,110,34.12f,112,34);
            }
            // Mounting collar follows the curvature at the base of the body.
            skin.Sweep(handle,4,172,.72f,42,5,48,18,46,30,42,33,38,32,35);
            dark.Bake(owner,"Seal");
            satin.Bake(owner,"Satin");
            white.Bake(owner,"Nickel");
            skin.Bake(owner,"Porcelain");
            glass.Bake(owner,"TideGlass");
            light.Bake(owner,"Blue");
            warm.Bake(owner,"Orange");
            rubber.Bake(owner,"Rubber");
        }
    }
}
