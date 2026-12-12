using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        [MenuItem("Tools/Offset Lab/Play route/Open 00  Intake")]
        public static void OpenStart() => Open(0);
        [MenuItem("Tools/Offset Lab/Play route/Open 01  Breakwater")]
        public static void OpenOne() => Open(1);

        private static void Open(int i)
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode &&
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Route.PathFor(i));
        }

        [MenuItem("Tools/Offset Lab/Generate missing scenes/00 and 01")]
        public static void FirstPair() => BuildPair(0);

        private static void BuildPair(int start)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Use Edit Mode to generate the route.");
            foreach(string f in new[]{"Art","Scenes","Resources"})
                if(!AssetDatabase.IsValidFolder(Root+"/"+f)) AssetDatabase.CreateFolder(Root,f);
            Scene old = SceneManager.GetActiveScene();
            bool single = string.IsNullOrEmpty(old.path);
            if (single && old.isDirty && !Application.isBatchMode)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                single = string.IsNullOrEmpty(old.path);
            }
            Materials();
            if (start >= 6) StationMaterials();
            for(int i=start;i<start+2;i++)
            {
                string path = Route.PathFor(i);
                if (File.Exists(path)) { Debug.Log("Preserving "+path); continue; }
                Scene s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,
                    single ? NewSceneMode.Single : NewSceneMode.Additive);
                SceneManager.SetActiveScene(s);
                try
                {
                    Projector();
                    Annex();
                    switch(i)
                    {
                        case 0: Intake(); break;
                        case 1: Breakwater(); break;
                        case 2: Cargo(); break;
                        case 3: Undertow(); break;
                        case 4: HeadPressure(); break;
                        case 5: HighTide(); break;
                        case 6: TwinLocks(); break;
                        case 7: Rainfall(); break;
                        case 8: Refraction(); break;
                        case 9: Switchyard(); break;
                        case 10: UpdraftRoom(); break;
                        case 11: Daybreak(); break;
                        default: throw new ArgumentOutOfRangeException(nameof(start));
                    }
                    if (!EditorSceneManager.SaveScene(s,path)) throw new IOException(path);
                    Debug.Log("TIDE saved "+path);
                }
                finally
                {
                    if(!single) { SceneManager.SetActiveScene(old); EditorSceneManager.CloseScene(s,true); }
                }
            }
            AssetDatabase.SaveAssets();
            Palette.Clear();
        }

        private static void Annex()
        {
            if (File.Exists(ResourcesDir+"TideAnnex.prefab")) return;
            GameObject g = new GameObject("TideAnnex");
            g.AddComponent<BenchLink>();
            for(int i=0;i<2;i++)
            {
                float x=i*4;
                Transform t=Node("Link "+i,g.transform,new Vector3(x,0,2.7f)).transform;
                for(int s=-1;s<=1;s+=2)
                {
                    Form(t,"Wall","Wall",new Vector3(1.33f*s,1.65f,1.57f),new Vector3(0.22f,3.3f,3.1f),true);
                    Part(t,"Mint",1.209f*s,0.3f,1.57f,0.02f,0.06f,3f);
                }
                Form(t,"Roof","Ink",new Vector3(0,3.18f,1.55f),new Vector3(2.85f,0.24f,3.05f),true);
                Form(t,"Cab","Ink",new Vector3(0,1.5f,2.95f),new Vector3(2.5f,3.1f,0.11f),true);
                Part(t,"Lamp",0,3f,1.6f,1.65f,0.08f,0.45f);
                Part(t,"Mint",0,0.012f,1.93f,2.24f,0.02f,0.8f);
                Part(t,"Ink",0,3.52f,0,2.83f,0.47f,0.39f);
                Words(t,i==0?"00   /   PLATE EXIT":"00   /   DIRECT",new Vector3(0,3.53f,-0.21f),0.235f);
                Words(t,"INTAKE",new Vector3(0,1.7f,2.87f),0.42f);
                Words(t,"STEP ONTO THE PAD",new Vector3(0,1.2f,2.87f),0.145f,"7ffad0");
            }
            SaveResource(g);
        }

        private sealed class Bay
        {
            internal readonly CourseRoom room;
            internal readonly ChamberManager manager;
            internal readonly Transform structure, props;
            internal readonly List<Actuator> extras=new List<Actuator>();
            internal readonly List<PuzzleSignal> signals=new List<PuzzleSignal>();
            internal readonly List<LoadCube> loads=new List<LoadCube>();
            internal readonly float width, back, front, height;
            internal readonly int id;

            internal Bay(int index,float half,float rear,float forward,float top,
                Vector3 spawn,float yaw,float pitch,float exitX,float exitY,string objective,string hint)
            {
                id=index; width=half;back=rear;front=forward;height=top;
                structure=new GameObject("01  /  Architecture").transform;
                props=new GameObject("02  /  Mechanisms").transform;
                GameObject controller=new GameObject("00  /  "+Route.Titles[id]);
                manager=controller.AddComponent<ChamberManager>();
                room=controller.AddComponent<CourseRoom>();
                controller.AddComponent<CourseHud>();
                room.manager=manager;room.number=id;room.objective=objective;room.hint=hint;
                GameObject player=Place("Player",spawn+Vector3.up*0.925f,yaw);
                player.GetComponent<BenchPilot>().enabled=false;
                manager.player=player.GetComponent<Carrier>();
                manager.player.eye.localRotation=Quaternion.Euler(pitch,0,0);
                room.motor=player.AddComponent<CourseMotor>();
                room.motor.room=room;
                player.AddComponent<GateView>().windowSource=M("View");
                var lens=manager.player.eye.GetComponent<Camera>();
                lens.fieldOfView=70f;
                lens.backgroundColor=Html("b3d6e0");
                lens.farClipPlane=225;
                var data=lens.GetUniversalAdditionalCameraData();
                data.renderPostProcessing=true;
                data.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                data.antialiasingQuality=AntialiasingQuality.High;
                Hull();
                Lock(spawn.x,spawn.y,back,true);
                Lock(exitX,exitY,front,false);
                Scenery();
            }

            internal GameObject Place(string key,Vector3 p,float yaw=0)
            {
                GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+key+".prefab");
                if (!prefab) throw new InvalidOperationException("Phase 1 is missing "+key);
                GameObject item=(GameObject)PrefabUtility.InstantiatePrefab(prefab,props);
                item.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0));
                return item;
            }

            internal Transform Block(string key,Vector3 c,Vector3 scale,string name="Bulkhead")
                => Form(structure,name,key,c,scale,true).transform;

            internal void Deck(float x1,float x2,float z1,float z2,float y=0)
            {
                float w=x2-x1, depth=z2-z1;
                int nx=Mathf.CeilToInt(w/3.2f),nz=Mathf.CeilToInt(depth/3.2f);
                Block("Ink",new Vector3((x1+x2)/2,y-0.23f,(z1+z2)/2),
                    new Vector3(w,0.46f,depth),"Deck collision");
                for(int i=0;i<nx;i++)
                    for(int j=0;j<nz;j++)
                        Part(structure,"Deck",x1+(i+0.5f)*w/nx,y-0.014f,z1+(j+0.5f)*depth/nz,
                            w/nx-0.014f,0.03f,depth/nz-0.014f,"Floor tile");
                for(int s=0;s<2;s++)
                {
                    float z=s==0?z1+0.055f:z2-0.055f;
                    Part(structure,"Gold",(x1+x2)/2,y+0.005f,z,w-0.1f,0.01f,0.085f);
                    Part(structure,"Amber",(x1+x2)/2,y-0.18f,s==0?z1:z2,w,0.045f,0.02f);
                }
            }

            internal Transform Panel(Vector3 p,float yaw=0,bool floor=false)
            {
                GameObject tile=Place(floor?"PortalFloor":"PortalWall",p,yaw);
                tile.name="Gate socket "+p;
                Transform face=tile.transform.Find("Face");
                face.Find("Skin").GetComponent<Renderer>().sharedMaterial=M("Enamel");
                for(int s=-1;s<=1;s+=2)
                {
                    Part(face,"Lamp",s*1.84f,0,0.105f,0.032f,1.84f,0.009f);
                    Part(face,"Gold",0,s*1.805f,0.105f,0.72f,0.052f,0.009f);
                }
                if(!floor)
                    Form(structure,"Socket backing","Ink",p-face.forward*0.14f,
                        new Vector3(4.19f,4.19f,0.16f),true).transform.localRotation=face.rotation;
                return face;
            }

            internal PassSignal Check(Vector3 center,Vector3 size,Vector3 direction=default,float min=0)
            {
                GameObject box=Node("Pass sensor",props,center);
                box.layer=2;
                BoxCollider c=box.AddComponent<BoxCollider>();
                c.size=size;c.isTrigger=true;
                PassSignal sensor=box.AddComponent<PassSignal>();
                sensor.direction=direction;sensor.minimumSpeed=min;
                signals.Add(sensor);
                room.receiver=sensor;
                return sensor;
            }

            internal void Complete()
            {
                manager.required=signals.ToArray();
                manager.cubes=loads.ToArray();
                manager.resetAlso=extras.ToArray();
                foreach(Transform child in props)
                    foreach(Component c in child.GetComponentsInChildren<Component>(true))
                        if (c && PrefabUtility.IsPartOfPrefabInstance(c)) PrefabUtility.RecordPrefabInstancePropertyModifications(c);
            }

            private void Lock(float x,float y,float z,bool inlet)
            {
                float sign=inlet?-1:1;
                float b=y+1.65f;
                for(int s=-1;s<=1;s+=2)
                {
                    float end=x+1.41f*s;
                    float span=Mathf.Abs(s*width-end);
                    Block("Wall",new Vector3(end+s*span*0.5f,height/2-0.5f,z+sign*0.18f),
                        new Vector3(span,height+1,0.36f));
                    Block("Ink",new Vector3(x+s*1.37f,b,z+sign*1.8f),new Vector3(0.29f,3.3f,3.6f));
                    Part(structure,"Mint",x+s*1.21f,y+0.4f,z+sign*1.7f,0.025f,0.055f,3.3f);
                }
                if(y>0) Block("Ink",new Vector3(x,y/2-0.5f,z+sign*0.2f),new Vector3(2.83f,y+1f,0.4f));
                Block("Ink",new Vector3(x,(height+y+3.27f)/2,z+sign*0.2f),
                    new Vector3(2.83f,height-y-3.27f,0.4f));
                Block("Ink",new Vector3(x,b,z+sign*3.62f),new Vector3(2.75f,3.3f,0.26f));
                Block("Steel",new Vector3(x,y+3.14f,z+sign*1.94f),new Vector3(2.73f,0.26f,3.4f));
                Deck(x-1.38f,x+1.38f,inlet?z-3.62f:z,inlet?z:z+3.62f,y);
                Part(structure,"Lamp",x,y+2.985f,z+sign*1.95f,1.6f,0.05f,0.44f);
                Part(structure,"Jade",x,y+0.006f,z+sign*2.1f,2.3f,0.01f,1.6f);
                Part(structure,"Mint",x,y+0.014f,z+sign*1.34f,2.29f,0.006f,0.065f);
                SlidingDoor door=Place(inlet?"DoorEntry":"DoorExit",new Vector3(x,y,z)).GetComponent<SlidingDoor>();
                if (inlet) extras.Add(door); else manager.exitDoor=door;
                string next=inlet?(id==0?"BENCH":$"BACK   /   {id-1:00}"):(id==Route.Titles.Length-1?"FINISH":$"EXIT   /   {id+1:00}");
                Part(structure,"Ink",x,y+3.68f,z,2.86f,0.77f,0.43f);
                Words(structure,next,new Vector3(x,y+3.66f,z-sign*0.228f),0.33f,"edfcff",inlet?180:0);
                Words(structure,inlet?"RETURN":"TRANSFER",new Vector3(x,b,z+sign*3.465f),0.3f,"8bffe2",inlet?180:0);
                GameObject trigger=Node(inlet?"Return link":"Departure link",props,new Vector3(x,y+1.37f,z+sign*2.25f));
                trigger.layer=2;
                BoxCollider box=trigger.AddComponent<BoxCollider>();
                box.size=new Vector3(2.45f,2.8f,1.65f);box.isTrigger=true;
                Departure travel=trigger.AddComponent<Departure>();
                travel.returning=inlet;travel.room=room;
                if (!inlet) room.departure=travel;
            }

            private void Hull()
            {
                float length=front-back;
                float center=(back+front)*0.5f;
                Block("Ink",new Vector3(-width-0.19f,height/2-1,center),new Vector3(0.38f,height+2,length));
                int runs=Mathf.CeilToInt(length/4);
                for(int i=0;i<runs;i++)
                {
                    float z=back+length*(i+0.5f)/runs;
                    float depth=length/runs;
                    for(int j=0;j<Mathf.CeilToInt(height/3.6f);j++)
                        Part(structure,"Wall",-width,1.8f+j*3.6f,z,0.14f,3.55f,depth-0.04f);
                    Block("Steel",new Vector3(width,0.05f,z),new Vector3(0.32f,1.3f,depth));
                    GameObject window=Place("Glass",new Vector3(width+0.05f,2.7f,z),-90f);
                    window.transform.localScale=new Vector3(depth/4f,1,1);
                    if (height>9)
                    {
                        GameObject upper=Place("Glass",new Vector3(width+0.05f,6.7f,z),-90f);
                        upper.transform.localScale=new Vector3(depth/4f,1,1);
                    }
                    float lintel=height>9?8.7f:4.7f;
                    Block("Wall",new Vector3(width,(height+lintel)/2,z),
                        new Vector3(0.36f,height-lintel,depth));
                    Part(structure,"Ink",width-0.14f,height/2,z-depth/2,0.17f,height,0.18f);
                    Part(structure,"Ink",0,height-0.03f,z,width*2,0.26f,depth-0.025f);
                    Part(structure,"Steel",0,height-0.23f,z-depth/2,width*2,0.25f,0.16f);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Part(structure,"Lamp",width*0.47f*side,height-0.21f,z,0.29f,0.12f,depth*0.8f);
                        Part(structure,"Mint",side*(width-0.24f),0.22f,z,0.035f,0.063f,depth*0.95f);
                    }
                }
                Block("Ink",new Vector3(0,height+0.1f,center),new Vector3(width*2,0.2f,length));
                for(int s=0;s<3;s++)
                    Tube(structure,s==1?"Copper":"Steel",new Vector3(-width+0.3f+s*0.29f,height-0.76f,back),
                        new Vector3(-width+0.3f+s*0.29f,height-0.76f,front),0.126f);
                Part(structure,"Ink",0,height-1.07f,front-0.04f,width*2,1.45f,0.2f);
                if(id!=6) Words(structure,$"{id:00}    /    {Route.Titles[id].ToUpperInvariant()}",
                    new Vector3(id==0?-3.3f:0,height-1.04f,front-0.17f),id==0?0.78f:0.89f);
                Part(structure,"Amber",0,height-1.83f,front-0.14f,width*2,0.042f,0.045f);
            }

            private void Scenery()
            {
                Transform yard=new GameObject("03  /  Tidal station").transform;
                Part(yard,"Sea",0,-1.98f,0,250f,0.1f,250f);
                for (int i=0;i<6;i++)
                {
                    float x=width+13f+i%3*9f;
                    float z=back-24f+i*11f;
                    float h=8.5f+(i*23)%7;
                    Vector3 c=new Vector3(x,h,z);
                    Tube(yard,"Paper",new Vector3(x,-2,z),c,0.18f);
                    Transform hub=Node("Turbine",yard,c).transform;
                    hub.localRotation=Quaternion.Euler(0,-70,0);
                    hub.gameObject.AddComponent<SeaRotor>().degreesPerSecond=9f+i*2;
                    Tube(hub,"Steel",Vector3.back*0.36f,Vector3.forward*0.55f,0.39f);
                    for(int j=0;j<3;j++)
                    {
                        Transform blade=Node("Vane",hub,Vector3.zero).transform;
                        blade.localRotation=Quaternion.Euler(0,0,j*120+i*60);
                        Part(blade,"Paper",0,3f,0,0.31f,6f,0.14f);
                        Part(blade,"Gold",0,5.66f,0,0.32f,0.55f,0.15f);
                    }
                }
                RenderSettings.ambientMode=AmbientMode.Trilight;
                RenderSettings.ambientSkyColor=Html("c2dce7");
                RenderSettings.ambientEquatorColor=Html("93aeb8");
                RenderSettings.ambientGroundColor=Html("61777e");
                RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;
                RenderSettings.fogStartDistance=21;RenderSettings.fogEndDistance=81;
                RenderSettings.fogColor=Html("b3d6e0");
                Light sun=Node("Sun",yard,Vector3.zero).AddComponent<Light>();
                sun.type=LightType.Directional;
                sun.transform.rotation=Quaternion.Euler(27,-111,0);
                sun.color=Html("ffebcf");sun.intensity=2.1f;sun.shadows=LightShadows.Soft;
                RenderSettings.sun=sun;
                for(int i=0;i<4;i++)
                {
                    Light lamp=Node("Bounce",yard,new Vector3((i%2==0?-1:1)*width*0.55f,
                        height*(height>9 ? 0.84f : 0.68f),Mathf.Lerp(back,front,i<2?0.29f:0.76f))).AddComponent<Light>();
                    lamp.type=LightType.Point;lamp.range=height*1.7f;
                    lamp.intensity=Mathf.Min(56f,height*height*0.82f);
                    lamp.color=i%2==0?Html("fff2de"):Html("c6f3ff");
                }
                Volume volume=yard.gameObject.AddComponent<Volume>();
                volume.isGlobal=true;
                volume.sharedProfile=profile;
            }
        }
    }
}
