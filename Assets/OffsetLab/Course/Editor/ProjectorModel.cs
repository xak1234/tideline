using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        // Revolve a longitudinal profile over part of a circle. The inner
        // return, rim bevels and cut faces give each ceramic panel thickness.
        private static void Shell(Transform mount, string name, float from, float to,
            float gap, string finish, params Vector2[] profilePoints)
        {
            string path = Art + name + ".asset";
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!mesh)
            {
                const int steps = 36;
                var verts = new List<Vector3>();
                var indices = new List<int>();
                var uv = new List<Vector2>();
                int n = profilePoints.Length;
                int ring = n*2;
                for (int a=0;a<=steps;a++)
                {
                    float u=a/(float)steps;
                    float angle=Mathf.Lerp(from,to,u)*Mathf.Deg2Rad;
                    for(int b=0;b<ring;b++)
                    {
                        int k=b<n?b:ring-1-b;
                        Vector2 v=profilePoints[k];
                        float radius=v.y-(b>=n?0.006f:0);
                        float z=v.x;
                        float edge=Mathf.Pow(Mathf.Abs(2*u-1),5);
                        radius-=0.002f*edge;
                        z+=gap*edge*(1-2f*k/(n-1));
                        verts.Add(new Vector3(radius*Mathf.Cos(angle),radius*1.03f*Mathf.Sin(angle),z));
                        uv.Add(new Vector2(u,(float)k/(n-1)));
                        if (a==steps) continue;
                        int i=a*ring+b, j=a*ring+(b+1)%ring;
                        indices.AddRange(new[]{i,i+ring,j,j,i+ring,j+ring});
                    }
                }
                for(int a=0;a<=steps;a+=steps)
                    for(int k=0;k<n-1;k++)
                    {
                        int i=a*ring+k, j=a*ring+ring-k-1;
                        indices.AddRange(a==0 ? new[]{i,i+1,j,j,i+1,j-1} :
                            new[]{i,j,i+1,j,j-1,i+1});
                    }
                mesh=new Mesh { name=name };
                mesh.SetVertices(verts); mesh.SetUVs(0,uv); mesh.SetTriangles(indices,0);
                mesh.RecalculateNormals(); mesh.RecalculateBounds(); mesh.RecalculateTangents();
                AssetDatabase.CreateAsset(mesh,path);
            }
            GameObject skin=Node(name,mount,Vector3.zero);
            skin.AddComponent<MeshFilter>().sharedMesh=mesh;
            skin.AddComponent<MeshRenderer>().sharedMaterial=M(finish);
        }

        private static Renderer Disc(Transform t,string material,float z,float end,float radius,float y=0)
        {
            return Tube(t,material,new Vector3(0,y,z),new Vector3(0,y,end),radius).GetComponent<Renderer>();
        }

        private static void ShapeProjector(Transform t,ProjectorRig rig)
        {
            Paint("Porcelain","f3efe5",0.14f,0.62f,0.075f);
            Paint("Graphite","27313b",0.52f,0.54f);
            Paint("Nickel","8a9296",0.75f,0.68f);
            Paint("Core","36bdfa",0.26f,0.64f,1.15f);
            rig.pulseSource=Paint("Signal","ffffff",0,0,0,"Universal Render Pipeline/Unlit");
            rig.blue=M("Blue");rig.orange=M("Orange");rig.idle=M("Steel");rig.denied=M("Fail");
            Disc(t,"Graphite",-0.126f,-0.049f,0.054f);
            Disc(t,"Rubber",-0.129f,-0.123f,0.043f);
            Disc(t,"Nickel",-0.13f,-0.129f,0.033f);
            Disc(t,"Rubber",-0.132f,-0.13f,0.030f);
            Disc(t,"Graphite",0.058f,0.131f,0.052f);
            Disc(t,"Rubber",-0.055f,0.064f,0.036f);
            DetailProjector(t);
            rig.spindle=Node("Index ring",t,Vector3.zero).transform;
            var lights=new List<Renderer>();
            lights.Add(Disc(t,"Blue",-0.133f,-0.132f,0.024f));
            Disc(t,"Graphite",-0.134f,-0.133f,0.019f);
            lights.Add(Disc(t,"Blue",-0.135f,-0.134f,0.011f));
            for (int i=0;i<2;i++)
            {
                float a=i*180f;
                Shell(t,"Cowl"+i,a+4,a+176,0.011f,"Porcelain",
                    new Vector2(-0.127f,0.052f),new Vector2(-0.123f,0.061f),
                    new Vector2(-0.107f,0.069f),new Vector2(-0.078f,0.073f),
                    new Vector2(-0.046f,0.072f),new Vector2(-0.041f,0.07f));
                Shell(t,"Bridge"+i,a+42,a+138,0.005f,"Porcelain",
                    new Vector2(-0.039f,0.07f),new Vector2(-0.035f,0.072f),
                    new Vector2(0.014f,0.069f),new Vector2(0.052f,0.065f));
                Shell(t,"Front"+i,a+12,a+168,0.012f,"Porcelain",
                    new Vector2(0.054f,0.063f),new Vector2(0.058f,0.066f),
                    new Vector2(0.094f,0.063f),new Vector2(0.126f,0.059f),
                    new Vector2(0.132f,0.054f));
                int s=1-2*i;
                Part(t,"Graphite",s*0.024f,0.062f,-0.083f,0.019f,0.009f,0.049f,"Channel");
                Renderer lamp=Part(t,"Core",s*0.024f,0.067f,-0.083f,0.009f,0.003f,0.036f,"Charge");
                if(i==0)rig.orangeLamp=lamp;
                else rig.blueLamp=lamp;
                for(int j=0;j<2;j++)
                {
                    float y=(j==0?1:-1)*0.028f;
                    Tube(t,"Graphite",new Vector3(s*0.056f,y,-0.062f),
                        new Vector3(s*0.055f,y,0.081f),0.006f);
                    Tube(t,"Nickel",new Vector3(s*0.061f,y,-0.039f),
                        new Vector3(s*0.06f,y,0.052f),0.002f);
                }
                for(int j=0;j<3;j++)
                    Tube(t,"Graphite",new Vector3(s*0.064f,0.014f,-0.102f+j*0.02f),
                        new Vector3(s*0.068f,0.014f,-0.102f+j*0.02f),0.0035f);
            }
            for(int i=0;i<4;i++)
            {
                float z=-0.045f+0.032f*i;
                Disc(t,"Nickel",z,z+0.003f,0.042f);
                lights.Add(Disc(t,"Blue",z+0.003f,z+0.005f,0.041f));
            }
            for (int i=0;i<8;i++)
            {
                float a=Mathf.PI*i/4;
                Transform bar=Part(rig.spindle,"Graphite",0.043f*Mathf.Cos(a),0.043f*Mathf.Sin(a),0.006f,
                    0.004f,0.006f,0.1f).transform;
                bar.localRotation=Quaternion.Euler(0,0,i*45f);
            }
            Part(t,"Graphite",0,0.069f,-0.007f,0.028f,0.009f,0.066f);
            lights.Add(Part(t,"Core",0,0.074f,-0.007f,0.011f,0.002f,0.052f));
            rig.diodes=lights.ToArray();
            rig.pulse=Disc(t,"Lamp",-0.136f,-0.135f,0.014f);
            rig.pulse.enabled=false;
        }
    }
}
