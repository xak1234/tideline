using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        [MenuItem("Tools/Offset Lab/Play route/Open 08  Refraction")]
        public static void OpenEight() => Open(8);
        [MenuItem("Tools/Offset Lab/Play route/Open 09  Switchyard")]
        public static void OpenNine() => Open(9);
        [MenuItem("Tools/Offset Lab/Generate missing scenes/08 and 09")]
        public static void FifthPair() => BuildPair(8);

        private static LineRenderer LightPath(Transform parent,string name)
        {
            LineRenderer line=Node(name,parent,Vector3.zero).AddComponent<LineRenderer>();
            line.positionCount=2;
            line.useWorldSpace=true;
            line.sharedMaterial=M("Sunbeam");
            line.widthMultiplier=0.054f;
            line.numCapVertices=6;
            line.shadowCastingMode=ShadowCastingMode.Off;
            line.receiveShadows=false;
            line.SetPosition(0,parent.position);
            line.SetPosition(1,parent.position);
            return line;
        }

        private static void Lantern(Bay b,Vector3 pos,float yaw,PuzzleSignal power=null)
        {
            Transform t=Node("Light source",b.props,pos).transform;
            t.localRotation=Quaternion.Euler(0,yaw,0);
            Tube(t,"Steel",Vector3.back*0.43f,Vector3.back*0.14f,0.65f);
            Tube(t,"Copper",Vector3.back*0.18f,Vector3.back*0.09f,0.56f);
            Tube(t,"Ink",Vector3.back*0.1f,Vector3.back*0.04f,0.49f);
            Tube(t,"Sunline",Vector3.back*0.05f,Vector3.back*0.02f,0.32f);
            LightLink guide=t.gameObject.AddComponent<LightLink>();
            guide.gates=b.manager.player.portals;
            guide.power=power;
            guide.incident=LightPath(t,"Incident light");
            guide.transmitted=LightPath(t,"Transferred light");
            guide.transmitted.enabled=false;
        }

        private static LightCell Dial(Bay b,Vector3 pos,float yaw,string name)
        {
            Transform t=Node(name,b.props,pos).transform;
            t.localRotation=Quaternion.Euler(0,yaw,0);
            Tube(t,"Steel",Vector3.back*0.37f,Vector3.back*0.11f,1.06f);
            Tube(t,"Ink",Vector3.back*0.12f,Vector3.back*0.055f,0.98f);
            Tube(t,"Copper",Vector3.back*0.07f,Vector3.back*0.018f,0.59f);
            Tube(t,"Rubber",Vector3.back*0.03f,Vector3.forward*0.01f,0.51f);
            Tube(t,"Amber",Vector3.zero,Vector3.forward*0.034f,0.17f);
            SphereCollider sensor=t.gameObject.AddComponent<SphereCollider>();
            sensor.radius=0.54f;
            sensor.center=Vector3.back*0.46f;
            LightCell cell=t.gameObject.AddComponent<LightCell>();
            cell.bars=new Renderer[16];
            cell.room=b.room;
            cell.label=name;
            cell.dark=M("Steel"); cell.charging=M("Sunline"); cell.online=M("Mint");
            for(int i=0;i<cell.bars.Length;i++)
            {
                float a=i*360f/cell.bars.Length;
                float angle=a*Mathf.Deg2Rad;
                Renderer part=Part(t,"Steel",-0.77f*Mathf.Sin(angle),0.77f*Mathf.Cos(angle),0,0.21f,0.265f,0.12f);
                part.transform.localRotation=Quaternion.Euler(0,0,a);
                cell.bars[i]=part;
            }
            b.signals.Add(cell);
            return cell;
        }

        private static SlideDeck Cover(Bay b,float x,float z,PuzzleSignal signal)
        {
            Transform t=Node("Retracting cover",b.props,new Vector3(x,2.13f,z)).transform;
            BoxCollider block=t.gameObject.AddComponent<BoxCollider>();
            block.size=new Vector3(4.28f,4.24f,0.19f);
            Rigidbody body=t.gameObject.AddComponent<Rigidbody>();
            body.isKinematic=true;
            body.useGravity=false;
            body.interpolation=RigidbodyInterpolation.Interpolate;
            Part(t,"Cobalt",0,0,0,4.28f,4.24f,0.19f);
            for(int i=0;i<9;i++)
                Part(t,"Steel",0,-1.9f+i*0.47f,-0.106f,4.24f,0.049f,0.04f);
            Part(t,"Ink",0,0,-0.14f,4.1f,1.04f,0.14f);
            Words(t,"CHARGE   /   A",Vector3.back*0.23f,0.34f,"ffb85f");
            SlideDeck cover=t.gameObject.AddComponent<SlideDeck>();
            cover.localOffset=Vector3.up*4.4f;cover.speed=3.9f;
            signal.directOutputs=new Actuator[]{cover};
            b.extras.Add(cover);
            return cover;
        }

        private static void Refraction()
        {
            Bay b=new Bay(8,10,-9,13,8.6f,new Vector3(0,0,-6.8f),25,2,0,0,
                "Route the amber light to the far dial.",
                "Place a gate where the light hits the right wall. Place the other on the far left tile. Step out of the beam while the dial fills, then walk through.");
            Station(b,"Cobalt","LIGHT DIAL","FAR BANK");
            b.Deck(-10,10,-9,-0.1f);
            b.Deck(-10,10,6.1f,13);
            Lantern(b,new Vector3(-9.45f,1.62f,-3.5f),90);
            b.Panel(new Vector3(9.65f,2,-3.5f),-90);
            Board(b,"LIGHT   /   IN",new Vector3(9.5f,4.5f,-3.5f),90,"ffbf69");
            b.Panel(new Vector3(-9.65f,2,8.55f),90);
            Board(b,"LIGHT   /   OUT",new Vector3(-9.48f,4.5f,8.55f),-90);
            Dial(b,new Vector3(9.46f,1.62f,8.55f),-90,"Far dial");
            Board(b,"RECEIVER",new Vector3(9.39f,3.26f,8.55f),90,"ffbf69");
            b.Check(new Vector3(0,1.48f,9.53f),new Vector3(20,4,6.85f));
            Arrows(b,0,0,8.9f,6);
            b.Complete();
        }

        private static void Switchyard()
        {
            Bay b=new Bay(9,12,-11,14,10,new Vector3(3.65f,0,-8.9f),-13,3,-4,0,
                "Charge both dials and return the cargo.",
                "Keep blue where the beam ends. Send orange to A, wait for the cover to lift, then send it to B. Bring the far cube back to the switch. Cross the bridge.");
            Station(b,"Ochre","DIAL A","DIAL B","CARGO");
            b.Deck(-12,12,-11,4.2f);
            b.Deck(-12,12,10.4f,14);
            Lantern(b,new Vector3(0,1.62f,-10.5f),0);
            b.Panel(new Vector3(0,2,3.6f),180);
            Board(b,"LIGHT   /   IN",new Vector3(0,4.55f,3.44f),0,"ffbf69");
            b.Panel(new Vector3(-8,2,3.6f),180);
            Board(b,"01   /   A",new Vector3(-8,4.55f,3.44f));
            b.Panel(new Vector3(8,2,13.73f),180);
            Board(b,"02   /   B",new Vector3(8,4.55f,13.21f));
            LightCell first=Dial(b,new Vector3(-8,1.62f,-10.54f),0,"Dial A");
            Board(b,"A",new Vector3(-8,3.23f,-10.52f),180,"ffbf69",1.2f);
            Cover(b,8,13.36f,first);
            LightCell second=Dial(b,new Vector3(8,1.62f,-10.54f),0,"Dial B");
            Board(b,"B",new Vector3(8,3.23f,-10.52f),180,"ffbf69",1.2f);
            Causeway(b,-4,4.2f,10.4f,second);
            Crate(b,new Vector3(3.7f,0,12.02f));
            Switch(b,new Vector3(-4,0,-1.9f));
            b.Complete();
        }
    }
}
