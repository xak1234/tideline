using UnityEditor;
using UnityEngine;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        [MenuItem("Tools/Offset Lab/Play route/Open 02  Cargo bay")]
        public static void OpenTwo() => Open(2);
        [MenuItem("Tools/Offset Lab/Play route/Open 03  Undertow")]
        public static void OpenThree() => Open(3);
        [MenuItem("Tools/Offset Lab/Generate missing scenes/02 and 03")]
        public static void SecondPair() => BuildPair(2);

        private static void Freight(Bay b,Vector3 cube,Vector3 plate,float outputZ)
        {
            LoadCube load=b.Place("LoadCube",cube+Vector3.up*0.425f).GetComponent<LoadCube>();
            load.killY=-1.6f;
            b.loads.Add(load);
            PressurePlate pad=b.Place("Plate",plate).GetComponent<PressurePlate>();
            b.signals.Add(pad);
            b.room.relay=pad;
            for(int s=-1;s<=1;s+=2)
            {
                Part(b.structure,"Gold",cube.x+s*0.67f,cube.y+0.008f,cube.z,0.054f,0.01f,1.42f);
                Part(b.structure,"Gold",cube.x,cube.y+0.008f,cube.z+s*0.695f,1.42f,0.01f,0.054f);
            }
            float len=outputZ-plate.z-0.92f;
            Part(b.structure,"Rubber",plate.x,plate.y+0.008f,outputZ-len/2,0.16f,0.01f,len);
            for(int i=0;i<Mathf.FloorToInt(len*2.8f);i++)
                Part(b.structure,"Mint",plate.x,plate.y+0.016f,plate.z+1.08f+i*0.35f,0.06f,0.009f,0.2f);
        }

        private static void Cargo()
        {
            Bay b=new Bay(2,10,-7,10,7.8f,new Vector3(-5.5f,0,-4.8f),36,4,-5.5f,0,
                "Bring the cargo back to the mint switch.",
                "Link the two white side walls. Cross to the small island, look at the amber cube and press E. Carry it through the gate and release it above the switch.");
            b.Deck(-10,-2,-7,10);
            b.Deck(4,10,-4,6);
            b.Panel(new Vector3(-9.68f,2,-1.5f),90);
            b.Panel(new Vector3(9.68f,2,1),-90);
            Freight(b,new Vector3(6.8f,0,3.8f),new Vector3(-5.5f,0,5f),10f);
            Part(b.structure,"Ink",9.65f,4.49f,1f,0.19f,0.81f,4.16f);
            Words(b.structure,"CARGO",new Vector3(9.53f,4.48f,1),0.4f,"ffbc62",90);
            for(int i=0;i<10;i++)
                Part(b.structure,"Amber",-2.18f,0.011f,-6+i*1.6f,0.059f,0.009f,0.56f);
            b.Complete();
        }

        private static void Undertow()
        {
            const float lane=-3.5f;
            Bay b=new Bay(3,8,-8,11,7.5f,new Vector3(0,0,-5.9f),-16,5,3,0,
                "Get the cube past the reset field.",
                "Shots can pass through the field. Walk through empty-handed, then link the white panels at opposite ends. Come back through your gate and carry the cube through it.");
            b.Deck(-8,8,-8,11);
            b.Panel(new Vector3(lane,2,-7.77f));
            b.Panel(new Vector3(lane,2,10.77f),180);
            b.Place("ResetField",new Vector3(lane,0,1));
            b.Block("Wall",new Vector3(-6.53f,3.75f,1),new Vector3(2.94f,7.5f,0.35f));
            b.Block("Wall",new Vector3(lane,5.36f,1),new Vector3(3.23f,4.28f,0.35f));
            b.Block("Ink",new Vector3(3.04f,0.33f,1),new Vector3(9.92f,0.66f,0.36f));
            b.Block("Wall",new Vector3(3.04f,6.08f,1),new Vector3(9.92f,2.84f,0.35f));
            for(int i=0;i<2;i++)
            {
                GameObject panel=b.Place("Glass",new Vector3(0.56f+i*4.96f,2.66f,1f),180);
                panel.transform.localScale=new Vector3(1.24f,1,1);
            }
            Part(b.structure,"Ink",lane,3.64f,1,3.39f,0.72f,0.42f);
            Words(b.structure,"RESET FIELD",new Vector3(lane,3.65f,0.78f),0.31f,"ffbd69");
            Words(b.structure,"RESET FIELD",new Vector3(lane,3.65f,1.22f),0.31f,"ffbd69",180);
            for (int i=0;i<4;i++)
                Part(b.structure,"Amber",lane,0.01f,0.02f+i*0.17f,3.05f,0.008f,0.047f);
            Freight(b,new Vector3(-0.9f,0,-3.35f),new Vector3(3f,0,6.7f),11);
            b.Complete();
        }
    }
}
