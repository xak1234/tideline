using UnityEngine;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        private static void Intake()
        {
            Bay b=new Bay(0,8,-6,8,7,new Vector3(-4,0,-3.7f),0,0,4,0,
                "Left click the white tile. Walk into blue.",
                "Orange is waiting beyond the partition. Face the enamel panel, click once and walk straight through. Follow the green light into the transfer cabin.");
            b.Deck(-8,8,-6,8);
            b.Panel(new Vector3(-4,2,7.77f),180);
            b.room.fixedOrange=b.Panel(new Vector3(4,2,-5.77f));
            b.Block("Steel",new Vector3(0,0.3f,1),new Vector3(0.33f,0.6f,14));
            b.Block("Wall",new Vector3(0,5.8f,1),new Vector3(0.33f,2.4f,14));
            for(int i=0;i<3;i++) b.Place("Glass",new Vector3(0,2.6f,-3+4*i),90);
            for(int s=-1;s<=1;s+=2)
            {
                b.Block("Steel",new Vector3(0,2.6f,1+s*6.5f),new Vector3(0.3f,4,1));
                if(s==1) Part(b.structure,"Mint",0,0.62f,1,0.38f,0.035f,14);
                for(int j=0;j<6;j++)
                {
                    Part(b.structure,"Amber",-4+s*0.19f,0.009f,0.3f+j*1.05f,0.42f,0.008f,0.075f)
                        .transform.localRotation=Quaternion.Euler(0,s*29,0);
                    Part(b.structure,"Mint",4+s*0.55f,0.009f,0.8f+j*1.05f,0.058f,0.008f,0.58f);
                }
            }
            Part(b.structure,"Ink",-4,4.47f,7.84f,4.15f,0.72f,0.21f);
            Words(b.structure,"BLUE  /  LT or LMB",new Vector3(-4,4.47f,7.71f),0.29f,"94e3ff");
            b.Check(new Vector3(4,1.7f,0.9f),new Vector3(7.5f,4f,13.7f));
            b.Complete();
        }

        private static void Breakwater()
        {
            Bay b=new Bay(1,9,-8,12,7.5f,new Vector3(0,0,-5.95f),-10,1,-4,0,
                "Pair the left wall with the far quay.",
                "Place one colour on the tile across the water, then turn left and place the other on your side. Walk into the near gate.");
            b.Deck(-9,9,-8,-1.6f);
            b.Deck(-9,9,4.6f,12);
            b.Panel(new Vector3(-8.7f,2,-4.3f),90);
            b.Panel(new Vector3(3.8f,2,11.77f),180);
            for(int i=0;i<14;i++)
                Part(b.structure,"Gold",-7.8f+i*1.2f,0.006f,-1.91f,0.27f,0.01f,0.34f)
                    .transform.localRotation=Quaternion.Euler(0,24,0);
            Words(b.structure,"FAR    /    02",new Vector3(3.8f,4.68f,11.76f),0.35f);
            Words(b.structure,"NEAR    /    01",new Vector3(-8.67f,4.56f,-4.3f),0.35f,"9be8ff",-90);
            b.Check(new Vector3(0,1.55f,8.3f),new Vector3(18,4.5f,7.4f));
            b.Complete();
        }
    }
}
