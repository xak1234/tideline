using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        [MenuItem("Tools/Offset Lab/Play route/Open 10  Updraft")]
        public static void OpenTen() => Open(10);
        [MenuItem("Tools/Offset Lab/Play route/Open 11  Daybreak")]
        public static void OpenEleven() => Open(11);
        [MenuItem("Tools/Offset Lab/Generate missing scenes/10 and 11")]
        public static void SixthPair() => BuildPair(10);

        private static void Vent(Bay b,float x,float z,PuzzleSignal signal)
        {
            Transform well=Node("Vent",b.props,new Vector3(x,0,z)).transform;
            Updraft fan=well.gameObject.AddComponent<Updraft>();
            fan.rider=b.manager.player.GetComponent<Rigidbody>();
            fan.rotor=Node("Turbine",well,Vector3.up*0.063f).transform;
            fan.on=M("Glow");
            fan.off=M("Copper");
            fan.rim=Tube(well,"Copper",Vector3.up*0.005f,Vector3.up*0.032f,1.73f).GetComponent<Renderer>();
            Tube(well,"Rubber",Vector3.up*0.032f,Vector3.up*0.055f,1.58f);
            Tube(well,"Steel",Vector3.up*0.055f,Vector3.up*0.077f,0.33f);
            Tube(well,"Mint",Vector3.up*0.077f,Vector3.up*0.085f,0.2f);
            for(int i=0;i<12;i++)
            {
                float a=i*30*Mathf.Deg2Rad;
                Part(fan.rotor,"Steel",0.88f*Mathf.Sin(a),0,0.88f*Mathf.Cos(a),0.27f,0.012f,1.03f)
                    .transform.localRotation=Quaternion.Euler(0,i*30+24,0);
                Part(well,"Paper",1.79f*Mathf.Sin(a),0.026f,1.79f*Mathf.Cos(a),0.14f,0.02f,0.2f)
                    .transform.localRotation=Quaternion.Euler(0,i*30,0);
            }
            fan.rings=new LineRenderer[6];
            for(int i=0;i<fan.rings.Length;i++)
            {
                LineRenderer ring=Node("Flow",well,Vector3.zero).AddComponent<LineRenderer>();
                ring.useWorldSpace=false;
                ring.loop=true;
                ring.positionCount=64;
                ring.sharedMaterial=fan.on;
                ring.shadowCastingMode=ShadowCastingMode.Off;
                ring.receiveShadows=false;
                ring.widthMultiplier=0.035f;
                for(int j=0;j<64;j++)
                {
                    float a=j*Mathf.PI/32;
                    ring.SetPosition(j,new Vector3(Mathf.Sin(a)*1.51f,0,Mathf.Cos(a)*1.51f));
                }
                fan.rings[i]=ring;
                ring.enabled=false;
            }
            signal.directOutputs=new Actuator[]{fan};
            b.extras.Add(fan);
            Arrows(b,x,0,z-3.5f,3);
            for(int s=-1;s<=1;s+=2)
            {
                Tube(well,"Steel",new Vector3(s*1.8f,0,1.93f),new Vector3(s*1.8f,6.1f,1.93f),0.115f);
                for(int j=0;j<8;j++)
                    Part(well,"Glow",s*1.8f,0.55f+j*0.7f,1.81f,0.13f,0.26f,0.04f);
            }
            Board(b,"AIR   /   UP",new Vector3(x,4.53f,z+1.77f),0,"9debff",3.37f);
        }

        private static void UpdraftRoom()
        {
            Bay b=new Bay(10,11,-10,12,12,new Vector3(-4.5f,0,-7.7f),17,0,-4.5f,6,
                "Power the fan and ride to the upper deck.",
                "Link the side walls and bring the cube to the plate. Walk into the glowing rings. Hold forward as you rise to step off at the top.");
            Station(b,"Verdigris","FAN POWER","UPPER DECK");
            b.Deck(-11,2,-10,4.35f);
            b.Deck(7.4f,10.98f,-8.7f,0.75f);
            b.Panel(new Vector3(-10.66f,2,-4.6f),90);
            b.Panel(new Vector3(10.66f,2,-4.6f),-90);
            Board(b,"CARGO",new Vector3(10.44f,4.5f,-4.6f),90,"ffbf69");
            Crate(b,new Vector3(9,0,-2.35f));
            PressurePlate plate=Switch(b,new Vector3(-0.42f,0,-1.56f));
            b.Block("Cobalt",new Vector3(-4.5f,2.76f,4.56f),new Vector3(13,5.56f,0.42f));
            b.Deck(-11,2,4.35f,12,6);
            Vent(b,-4.5f,2.34f,plate);
            b.Check(new Vector3(-4.5f,7.25f,8.5f),new Vector3(12.9f,3.4f,6.9f));
            Arrows(b,-4.5f,6,5,8);
            b.Complete();
        }

        private static void Daybreak()
        {
            Bay b=new Bay(11,12,-18,14,14,new Vector3(0,0,-15.7f),15,3,5,3.2f,
                "Power the light, ride the fan and launch.",
                "Drop cargo through the floor to the high plate. Link the two tiles on the left to power the fan. Ride up, then pair the shaft floor with the high outlet.");
            Station(b,"Ochre","CARGO","DIAL","LAUNCH");
            DropTile(b,5.75f,-11,-12,12,-18,-7.2f);
            b.Deck(-12,3.6f,-7.2f,-0.15f);
            Crate(b,new Vector3(1.77f,0,-11.15f));
            b.Deck(3.6f,12,-6.75f,-0.15f,3.2f);
            b.Block("Cobalt",new Vector3(7.8f,1.37f,-3.45f),new Vector3(8.4f,2.75f,6.6f));
            Vector3 delivery=new Vector3(8,3.2f,-3.35f);
            Hopper(b,delivery);
            PressurePlate power=Switch(b,delivery);
            Board(b,"01   /   POWER",new Vector3(7.83f,1.58f,-6.84f),0,"ffbc62");
            Lantern(b,new Vector3(11.46f,1.62f,-8.86f),-90,power);
            b.Panel(new Vector3(-11.65f,2,-8.86f),90);
            b.Panel(new Vector3(-11.65f,2,-3.45f),90);
            Board(b,"02   /   IN",new Vector3(-11.48f,4.47f,-8.86f),-90,"ffc978");
            Board(b,"02   /   OUT",new Vector3(-11.48f,4.47f,-3.45f),-90);
            LightCell cell=Dial(b,new Vector3(3.28f,1.62f,-3.45f),-90,"Lift circuit");
            b.Block("Ink",new Vector3(-4.2f,2.75f,0.08f),new Vector3(15.6f,5.5f,0.46f));
            b.Deck(-12,-5.05f,-0.15f,4.5f,6);
            Vent(b,-8,-2.16f,cell);
            b.Block("Wall",new Vector3(-4.91f,7.2f,2.16f),new Vector3(0.26f,13.6f,4.59f));
            b.Deck(-4.48f,12,4.61f,14,3.2f);
            DropShaft(b,-8,6.5f,-1);
            Arrows(b,5,3.2f,7.05f,9);
            Board(b,"STATION   /   ONLINE",new Vector3(5,8.21f,13.68f),0,"ffcf80",5.64f);
            b.Complete();
        }
    }
}
