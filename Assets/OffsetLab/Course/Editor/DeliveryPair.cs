using UnityEditor;
using UnityEngine;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        [MenuItem("Tools/Offset Lab/Play route/Open 06  Twin locks")]
        public static void OpenSix() => Open(6);
        [MenuItem("Tools/Offset Lab/Play route/Open 07  Rainfall")]
        public static void OpenSeven() => Open(7);
        [MenuItem("Tools/Offset Lab/Generate missing scenes/06 and 07")]
        public static void FourthPair() => BuildPair(6);

        private static void TwinLocks()
        {
            Bay b=new Bay(6,13,-9,11,8,new Vector3(0,0,-6.9f),0,5,0,0,
                "Keep both switches weighted.",
                "Place blue on the centre wall. Use orange to collect a cube from one side, then move just orange to the other island. Leave a cube on each switch.");
            Station(b,"Ochre","PORT","STARBOARD");
            b.Deck(-4,4,-9,11);
            b.Panel(new Vector3(0,2,2.8f),180);
            Board(b,"06  /  TWIN LOCKS",new Vector3(0,4.49f,2.7f));
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*10.9f;
                b.Deck(x-2.1f,x+2.1f,-5.5f,6.4f);
                b.Panel(new Vector3(s*12.64f,2,-1),-90*s);
                Crate(b,new Vector3(x,0,2.46f));
                Board(b,s<0?"01   /   PORT":"02   /   STARBOARD",new Vector3(12.47f*s,4.51f,-1),s*90,"ffc578");
                Switch(b,new Vector3(2.23f*s,0,-2.13f));
                Arrows(b,s*3.1f,0,2.5f,7);
                for(int i=0;i<3;i++)
                    Part(b.structure,"Amber",s*(3.6f-0.35f*i),0.008f,-2.12f,0.15f,0.012f,0.08f);
                for(int i=0;i<4;i++)
                {
                    float z=-4.65f+3.29f*i;
                    Tube(b.structure,"Steel",new Vector3(x,-2.5f,z),new Vector3(x,-0.4f,z),0.41f);
                }
            }
            b.Complete();
        }

        private static void Rainfall()
        {
            Bay b=new Bay(7,10,-10,13,8.8f,new Vector3(0,0,-7.66f),-6,9,4,0,
                "Drop cargo through the floor to raise the bridge.",
                "Link the white floor to the underside of the suspended tile. Drop the cube over the middle of the floor gate. Cross the rising bridge on the right.");
            Station(b,"Verdigris","CARGO BRIDGE");
            DropTile(b,0,-1.5f,-10,10,-10,1);
            b.Deck(-10,10,7.4f,13);
            Crate(b,new Vector3(3.4f,0,-3.9f));
            Vector3 plate=new Vector3(-4,0,10);
            Hopper(b,plate);
            Causeway(b,4,1,7.4f,Switch(b,plate));
            // A narrow maintenance path gets a stranded traveller back to the cube.
            b.Deck(-9.75f,-6.95f,1,7.4f);
            b.Place("ResetField",new Vector3(-8.35f,0,4.2f));
            Board(b,"RESET",new Vector3(-8.35f,3.72f,4.2f),0,"ffbb70",2.78f);
            Board(b,"BRIDGE",new Vector3(4,4.6f,12.72f));
            b.Complete();
        }
    }
}
