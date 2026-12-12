using UnityEditor;
using UnityEngine;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        [MenuItem("Tools/Offset Lab/Play route/Open 04  Head pressure")]
        public static void OpenFour() => Open(4);
        [MenuItem("Tools/Offset Lab/Play route/Open 05  High tide")]
        public static void OpenFive() => Open(5);
        [MenuItem("Tools/Offset Lab/Generate missing scenes/04 and 05")]
        public static void ThirdPair() => BuildPair(4);

        private static void DropShaft(Bay b,float x,float z,int side)
        {
            float wall=(b.width-0.31f)*side;
            b.room.well=b.Panel(new Vector3(x,-0.1f,z),0,true);
            b.Panel(new Vector3(wall,8.2f,z),-side*90);
            b.Check(new Vector3(wall-side*5.24f,7,z),new Vector3(0.95f,5.75f,3.92f),
                Vector3.left*side,7.9f);
            Part(b.structure,"Ink",wall,10.71f,z,0.21f,0.79f,4.16f);
            Words(b.structure,"OUTLET",new Vector3(wall-side*0.14f,10.69f,z),0.36f,"a8ebff",side*90);
            for (int sign=-1;sign<=1;sign+=2)
            {
                Part(b.structure,"Amber",x+sign*1.94f,0.015f,z,0.065f,0.02f,3.8f);
                Part(b.structure,"Amber",x,0.015f,z+sign*1.94f,3.8f,0.02f,0.065f);
                for(int j=0;j<4;j++)
                    Part(b.structure,"Gold",x+sign*0.24f,6.014f,z-2.26f-j*0.39f,0.56f,0.01f,0.084f)
                        .transform.localRotation=Quaternion.Euler(0,sign*28,0);
                Tube(b.structure,"Steel",new Vector3(wall-side*0.1f,9.95f,z+sign*2.22f),
                    new Vector3(wall-side*0.1f,5.9f,z+sign*2.22f),0.09f);
                Tube(b.structure,"Steel",new Vector3(x+sign*1.96f,-1.9f,z-2),
                    new Vector3(x+sign*1.96f,5.94f,z-2),0.09f);
            }
        }

        private static void HeadPressure()
        {
            Bay b=new Bay(4,8,-9,10,13,new Vector3(-4,6,-6.5f),-19,4,4,3.2f,
                "Link the shaft floor to the high outlet.",
                "Place one gate on the high white wall to your left. Look over the striped edge and place the other on the white tile below. Step off the centre arrows, no jump needed.");
            b.Deck(-8,-1.75f,-9,-2,6);
            b.Deck(0.05f,8,-1.9f,10,3.2f);
            b.Block("Wall",new Vector3(-1.64f,6.4f,-5.5f),new Vector3(0.22f,13f,7));
            DropShaft(b,-4,0,-1);
            for(int i=0;i<4;i++) Part(b.structure,"Mint",4,3.215f,3+i*1.2f,0.49f,0.01f,0.12f);
            b.Complete();
        }

        private static void HighTide()
        {
            Bay b=new Bay(5,12,-10,17.5f,14,new Vector3(7.5f,6,-7.45f),-60,3,0,3.2f,
                "Power the lock, launch, then board the ferry.",
                "Use the side gates for the remote cargo. Weight the switch, pass through the shutter and replace both gates at the drop. After the launch, stand still on the moving deck.");
            b.Deck(4,12,-10,0.5f,6);
            b.Deck(-12,-4,-10,-2,6);
            b.Deck(-4.6f,4.4f,0.5f,5.5f,3.2f);
            b.Deck(-5,5,13.2f,17.5f,3.2f);
            b.Panel(new Vector3(11.69f,8,-6),-90);
            b.Panel(new Vector3(-11.69f,8,-6),90);
            Freight(b,new Vector3(-7f,6,-4.15f),new Vector3(6,6,-4.47f),-1.65f);
            SlidingDoor shutter=b.Place("DoorExit",new Vector3(8f,6,-1.65f)).GetComponent<SlidingDoor>();
            b.room.relay.directOutputs=new Actuator[]{shutter};
            b.extras.Add(shutter);
            b.Block("Wall",new Vector3(5.29f,9.9f,-1.65f),new Vector3(2.6f,8.2f,0.32f));
            b.Block("Wall",new Vector3(10.71f,9.9f,-1.65f),new Vector3(2.6f,8.2f,0.32f));
            b.Block("Ink",new Vector3(8,11.63f,-1.65f),new Vector3(2.85f,4.74f,0.32f));
            Words(b.structure,"DROP",new Vector3(8,9.84f,-1.83f),0.41f,"ffbc62");
            b.Block("Steel",new Vector3(0,5.9f,-1.65f),new Vector3(8f,12.2f,0.3f));
            b.Block("Wall",new Vector3(-8,6.5f,-1.65f),new Vector3(8f,13f,0.3f));
            DropShaft(b,8,2.5f,1);
            SlideDeck deck=b.Place("Shuttle",new Vector3(0,3.2f,6.8f)).GetComponent<SlideDeck>();
            deck.localOffset=new Vector3(0,0,5.1f);
            deck.speed=2.25f;
            b.extras.Add(deck);
            Ferry ferry=b.room.gameObject.AddComponent<Ferry>();
            ferry.platform=deck;ferry.room=b.room;
            for(int s=-1;s<=1;s+=2)
            {
                Tube(b.structure,"Steel",new Vector3(1.06f*s,2.8f,5.5f),new Vector3(1.06f*s,2.8f,13.2f),0.12f);
                Part(b.structure,"Mint",1.3f*s,3.215f,4.76f,0.06f,0.02f,1.39f);
            }
            Words(b.structure,"BOARD",new Vector3(0,3.224f,4.78f),0.45f);
            b.structure.GetChild(b.structure.childCount-1).localRotation=Quaternion.Euler(90,0,0);
            b.Complete();
        }
    }
}
