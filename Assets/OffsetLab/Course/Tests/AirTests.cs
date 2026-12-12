#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace OffsetLab.Tide.Tests
{
    public sealed partial class RouteTests
    {
        private IEnumerator RideColumn()
        {
            Updraft fan=Object.FindFirstObjectByType<Updraft>();
            Assert.IsTrue(fan && fan.IsActive);
            yield return Stand(fan.transform.position+Vector3.back*2.67f,Vector3.forward);
            room.motor.SetMovement(Vector2.up,false);
            bool rising=false;
            for(int i=0;i<168;i++)
            {
                yield return new WaitForFixedUpdate();
                rising|=fan.Lifting;
                if(body.position.z>fan.transform.position.z+3.33f) break;
            }
            room.motor.StopInput();
            yield return Tick(12);
            Assert.IsTrue(rising,"Missed column");
            Assert.Greater(body.position.z,fan.transform.position.z+3.05f,"Stopped at "+body.position);
            Assert.AreEqual(6.90f,body.position.y,0.12f,"Wrong landing height at "+body.position);
            Assert.IsFalse(fan.Lifting);
        }

        [UnityTest]
        public IEnumerator SwitchyardExitLoadsUpdraft()
        {
            yield return Open(9);
            Aim(Channel.Blue,new Vector3(0,1.62f,3.6f));
            Aim(Channel.Orange,new Vector3(-8,1.62f,3.6f));
            yield return Tick(100);
            Aim(Channel.Orange,new Vector3(8,1.62f,13.73f));
            yield return Tick(110);
            room.manager.cubes[0].GetComponent<Rigidbody>().position=room.relay.transform.position+Vector3.up*0.49f;
            yield return Tick(9);
            yield return ThroughExit(10);
        }

        [UnityTest]
        public IEnumerator UpdraftCarriesPlayerOntoBalcony()
        {
            yield return Open(10);
            Assert.IsFalse(Object.FindFirstObjectByType<Updraft>().IsActive);
            Aim(Channel.Blue,new Vector3(-10.66f,1.62f,-4.6f));
            Aim(Channel.Orange,new Vector3(10.66f,1.62f,-4.6f));
            WalkInto(Pair.Blue);
            yield return Tick(5);
            Assert.Greater(body.position.x,7.4f);
            yield return PickUp();
            yield return CarryThrough(Pair.Orange);
            yield return Deposit();
            Assert.IsFalse(room.manager.IsSolved);
            yield return Stand(new Vector3(-4.5f,0,-5.6f),new Vector3(0,0,1));
            yield return null;
            Photo("updraft");
            yield return RideColumn();
            Assert.IsTrue(room.manager.IsSolved);
            yield return ThroughExit(11);
        }

        [UnityTest]
        public IEnumerator DaybreakChainsPowerAirAndMomentumThenFinishes()
        {
            yield return Open(11);
            Photo("daybreak");
            Aim(Channel.Orange,new Vector3(8,8.95f,-3.35f));
            Aim(Channel.Blue,new Vector3(5.75f,0,-11));
            yield return PickUp();
            yield return DropAt(new Vector3(5.75f,0,-11));
            yield return Tick(59);
            Assert.IsTrue(room.relay.IsActive,"The cargo must reach the high switch");
            Assert.IsFalse(room.manager.IsSolved);
            yield return Stand(new Vector3(-3,0,-11.5f),Vector3.forward);
            Aim(Channel.Blue,new Vector3(-11.65f,1.62f,-8.86f));
            Aim(Channel.Orange,new Vector3(-11.65f,1.62f,-3.45f));
            yield return Tick(45);
            Assert.IsTrue(room.manager.required[1].IsActive);
            Assert.IsFalse(room.manager.IsSolved);
            yield return RideColumn();
            yield return Drop(-8,6.5f,-1);
            yield return ThroughExit(12);
            Assert.IsTrue(room.Completed);
            Assert.AreEqual(0,Time.timeScale);
        }

        [UnityTest]
        public IEnumerator DaybreakInterlockAndResetAreRepeatable()
        {
            yield return Open(11);
            yield return Stand(new Vector3(-3,0,-11.5f),Vector3.forward);
            Aim(Channel.Blue,new Vector3(-11.65f,1.62f,-8.86f));
            Aim(Channel.Orange,new Vector3(-11.65f,1.62f,-3.45f));
            yield return Tick(43);
            Assert.IsFalse(room.manager.required[1].IsActive,"No light before cargo");
            room.manager.cubes[0].GetComponent<Rigidbody>().position=room.relay.transform.position+Vector3.up*0.48f;
            yield return Tick(53);
            Assert.IsTrue(Object.FindFirstObjectByType<Updraft>().IsActive);
            room.Restart();
            yield return Tick(5);
            Assert.IsFalse(Object.FindFirstObjectByType<Updraft>().IsActive);
            foreach(PuzzleSignal signal in room.manager.required) Assert.IsFalse(signal.IsActive);
            Assert.IsFalse(Pair.Paired || room.manager.IsSolved);
        }
    }
}
#endif
