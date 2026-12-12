#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace OffsetLab.Tide.Tests
{
    public sealed partial class RouteTests
    {
        [UnityTest]
        public IEnumerator RainfallBridgeExitLoadsRefraction()
        {
            yield return Open(7);
            room.manager.cubes[0].GetComponent<Rigidbody>().position=room.relay.transform.position+Vector3.up*0.48f;
            yield return Tick(78);
            yield return ThroughExit(8);
        }

        [UnityTest]
        public IEnumerator RefractionNeedsUnbrokenLightAndArrival()
        {
            yield return Open(8);
            Photo("refraction");
            Aim(Channel.Blue,new Vector3(9.65f,1.62f,-3.5f));
            Aim(Channel.Orange,new Vector3(-9.65f,1.62f,8.55f));
            LightCell dial=(LightCell)room.manager.required[0];
            yield return Tick(11);
            Assert.Greater(dial.Charge,0);
            Assert.IsFalse(dial.IsActive);
            room.ClearLinks();
            yield return Tick(10);
            Assert.AreEqual(0,dial.Charge,0.01f);
            Aim(Channel.Orange,new Vector3(9.65f,1.62f,-3.5f));
            Aim(Channel.Blue,new Vector3(-9.65f,1.62f,8.55f));
            yield return Tick(42);
            Assert.IsTrue(dial.IsActive);
            Assert.IsFalse(room.manager.IsSolved);
            WalkInto(Pair.Orange);
            yield return Tick(5);
            Assert.Greater(body.position.z,6);
            Assert.IsTrue(room.manager.IsSolved);
            yield return ThroughExit(9);
        }

        [UnityTest]
        public IEnumerator SwitchyardLocksSecondTargetUntilFirstCharges()
        {
            yield return Open(9);
            Photo("switchyard");
            Vector3 target=new Vector3(8,1.62f,13.73f);
            Assert.IsFalse(room.motor.Place(Channel.Orange,new Ray(actor.eye.position,target-actor.eye.position)));
            Aim(Channel.Blue,new Vector3(0,1.62f,3.6f));
            Aim(Channel.Orange,new Vector3(-8,1.62f,3.6f));
            yield return Tick(102);
            Assert.IsTrue(room.manager.required[0].IsActive);
            Assert.IsFalse(room.manager.required[1].IsActive);
            Aim(Channel.Orange,target);
            yield return Tick(109);
            Assert.IsTrue(room.manager.required[1].IsActive);
            Assert.IsFalse(room.manager.IsSolved);
            WalkInto(Pair.Blue);
            yield return Tick(5);
            Assert.Greater(body.position.z,10.4f);
            yield return PickUp();
            yield return CarryThrough(Pair.Orange);
            yield return Deposit();
            Assert.IsTrue(room.manager.IsSolved);
            room.Restart();
            yield return Tick(4);
            foreach(PuzzleSignal signal in room.manager.required) Assert.IsFalse(signal.IsActive);
            Assert.IsFalse(Pair.Paired);
        }
    }
}
#endif
