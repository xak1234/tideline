using UnityEngine;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        private static void StationMaterials()
        {
            Paint("Verdigris","337576",0.36f,0.4f);
            Paint("Ochre","db672d",0.27f,0.5f);
            Paint("Cobalt","344e79",0.3f,0.44f);
            Paint("Glow","84eaff",0.07f,0.46f,2.4f);
            Paint("Sunbeam","ffffff",0,0,0,"OffsetLab/Sunline");
            Paint("Sunline","ffb134",0,0.38f,4.8f);
        }

        // Gantries run above the playable space. All decorative trim is collider-free.
        private static void Station(Bay b,string accent,params string[] steps)
        {
            b.room.steps=steps;
            Transform roof=Node("Overhead service rails",b.structure,Vector3.zero).transform;
            float eave=b.height-0.55f;
            for(int i=0;i<3;i++)
            {
                float z=Mathf.Lerp(b.back,b.front,(i+0.5f)/3f);
                Part(roof,accent,0,eave,z,b.width*2,0.48f,0.45f);
                Part(roof,"Steel",0,eave-0.23f,z,b.width*2,0.08f,0.59f);
                for(int s=-1;s<=1;s+=2)
                {
                    float x=s*(b.width-0.42f);
                    Part(roof,"Ink",x,eave-0.84f,z,0.38f,2,0.52f);
                    Part(roof,accent,x-s*0.89f,eave-0.93f,z,0.19f,2.64f,0.36f)
                        .transform.localRotation=Quaternion.Euler(0,0,-s*44);
                    Part(roof,"Glow",x-s*1.6f,eave-0.29f,z,1.7f,0.033f,0.25f);
                }
            }
            for (int s=-1;s<=1;s+=2)
            {
                float z=(b.front+b.back)*0.5f;
                for(int j=0;j<2;j++)
                {
                    float x=s*(b.width*0.62f+0.35f*j);
                    Tube(roof,j==0?"Ink":"Steel",new Vector3(x,eave-0.4f,b.back),
                        new Vector3(x,eave-0.4f,b.front-(b.front-b.back)/6f),0.117f);
                }
            }
        }

        private static void Board(Bay b,string label,Vector3 at,float yaw=0,string colour="a4f5ed",float length=4.1f)
        {
            Transform sign=Node(label,b.structure,at).transform;
            sign.localRotation=Quaternion.Euler(0,yaw,0);
            Part(sign,"Ink",0,0,0,length,0.76f,0.12f);
            Part(sign,"Mint",-length/2+0.05f,0,-0.066f,0.055f,0.6f,0.026f);
            Words(sign,label,Vector3.back*0.071f,0.276f,colour);
        }

        private static void Arrows(Bay b,float x,float y,float z,int count,string mat="Mint")
        {
            for(int j=0;j<count;j++)
                for(int s=-1;s<=1;s+=2)
                    Part(b.structure,mat,x+s*0.161f,y+0.009f,z+0.55f*j,0.38f,0.01f,0.056f)
                        .transform.localRotation=Quaternion.Euler(0,s*29,0);
        }

        private static LoadCube Crate(Bay b,Vector3 floor)
        {
            LoadCube load=b.Place("LoadCube",floor+Vector3.up*0.425f).GetComponent<LoadCube>();
            load.killY=-1.6f;
            b.loads.Add(load);
            for(int s=-1;s<=1;s+=2)
            {
                Part(b.structure,"Amber",floor.x+s*0.75f,floor.y+0.009f,floor.z,0.048f,0.012f,1.54f);
                Part(b.structure,"Amber",floor.x,floor.y+0.009f,floor.z+s*0.75f,1.54f,0.012f,0.048f);
            }
            return load;
        }

        private static PressurePlate Switch(Bay b,Vector3 p)
        {
            PressurePlate pad=b.Place("Plate",p).GetComponent<PressurePlate>();
            b.signals.Add(pad);
            if(!b.room.relay) b.room.relay=pad;
            for(int i=0;i<4;i++)
            {
                float angle=i*Mathf.PI*0.5f;
                Part(b.structure,"Mint",p.x+1.06f*Mathf.Sin(angle),p.y+0.012f,p.z+1.06f*Mathf.Cos(angle),
                    1.3f,0.015f,0.054f).transform.localRotation=Quaternion.Euler(0,90*i,0);
            }
            return pad;
        }

        private static void DropTile(Bay b, float x,float z,float from,float to,float rear,float front,float y=0)
        {
            b.Deck(from,x-2,rear,front,y);
            b.Deck(x+2,to,rear,front,y);
            b.Deck(x-2,x+2,rear,z-2,y);
            b.Deck(x-2,x+2,z+2,front,y);
            Transform face=b.Panel(new Vector3(x,y-0.1f,z),0,true);
            b.room.gameObject.AddComponent<CargoGuide>().tile=face;
            Arrows(b,x,y,z-3.24f,3,"Amber");
        }

        private static void Hopper(Bay b,Vector3 p)
        {
            Vector3 top=p+Vector3.up*5.75f;
            Transform face=b.Place("PortalCeiling",top).transform.Find("Face");
            face.Find("Skin").GetComponent<Renderer>().sharedMaterial=M("Enamel");
            Part(b.structure,"Ink",p.x,top.y+0.24f,p.z,4.56f,0.28f,4.56f);
            for(int i=-1;i<=1;i+=2)
            {
                for(int j=-1;j<=1;j+=2)
                {
                    float x=p.x+i*2.11f, z=p.z+j*2.11f;
                    Tube(b.structure,"Steel",new Vector3(x,top.y+0.23f,z),new Vector3(x,b.height,z),0.084f);
                    Part(b.structure,"Amber",x,top.y,z,0.21f,0.31f,0.21f);
                }
                Part(b.structure,"Glow",p.x+i*2.08f,top.y,p.z,0.09f,0.12f,3.93f);
            }
            Board(b,"CARGO   /   IN",top+new Vector3(0,0.43f,-2.35f));
        }

        private static SlideDeck Causeway(Bay b,float x,float z0,float z1, PuzzleSignal power)
        {
            const float rise=2.65f;
            Transform root=Node("Submersible bridge",b.props,new Vector3(x,-rise,(z0+z1)/2)).transform;
            float span=z1-z0-0.04f;
            BoxCollider shape=root.gameObject.AddComponent<BoxCollider>();
            shape.size=new Vector3(3.2f,0.38f,span);
            shape.center=Vector3.down*0.19f;
            Rigidbody body=root.gameObject.AddComponent<Rigidbody>();
            body.useGravity=false; body.isKinematic=true;
            body.interpolation=RigidbodyInterpolation.Interpolate;
            SlideDeck deck=root.gameObject.AddComponent<SlideDeck>();
            deck.localOffset=Vector3.up*rise;
            deck.speed=2.1f;
            b.extras.Add(deck);
            power.directOutputs=new Actuator[]{ deck };
            Part(root,"Steel",0,-0.22f,0,3.18f,0.32f,span);
            for(int i=0;i<8;i++)
            {
                float z=span*((i+0.5f)/8-0.5f);
                Part(root,"Verdigris",0,-0.035f,z,3f,0.07f,span/8-0.026f);
                Part(root,"Lamp",0,0.004f,z,0.12f,0.006f,0.29f);
            }
            for(int s=-1;s<=1;s+=2)
            {
                Part(root,"Mint",s*1.54f,-0.015f,0,0.1f,0.03f,span);
                Tube(b.structure,"Steel",new Vector3(x+s*1.75f,-0.8f,z0),new Vector3(x+s*1.75f,-0.8f,z1),0.095f);
            }
            Arrows(b,x,0,z0-1.5f,3);
            return deck;
        }
    }
}
