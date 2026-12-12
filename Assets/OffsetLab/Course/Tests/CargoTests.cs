#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace OffsetLab.Tide.Tests
{
    public sealed partial class RouteTests
    {
        private IEnumerator Stand(Vector3 p,Vector3 look)
        {
            body.position=p+Vector3.up*0.92f;
            body.rotation=Quaternion.LookRotation(look);
            body.linearVelocity=Vector3.zero;
            actor.eye.localRotation=Quaternion.identity;
            yield return Tick(3);
            yield return null;
        }

        private IEnumerator PickUp()
        {
            LoadCube cube=room.manager.cubes[0];
            yield return Stand(cube.transform.position+Vector3.back*1.5f-Vector3.up*0.4f,Vector3.forward);
            actor.eye.LookAt(cube.transform);
            Physics.SyncTransforms();
            Assert.IsTrue(actor.Interact());
            Assert.AreSame(cube,actor.Held);
            yield return Tick(3);
        }

        private IEnumerator CarryThrough(Transform gate)
        {
            Vector3 outward=gate.forward;
            Vector3 center=gate.position;
            body.position=center+outward*1.23f-Vector3.up*0.68f;
            body.rotation=Quaternion.LookRotation(-outward);
            actor.eye.localRotation=Quaternion.identity;
            body.linearVelocity=-outward*3.8f;
            actor.Held.GetComponent<Rigidbody>().position=center+outward*0.41f;
            yield return Tick(5);
            Assert.IsTrue(actor.Held,"A held cube must remain held after crossing.");
            Assert.Greater(Vector3.Distance(center,body.position),4f);
        }

        private IEnumerator Deposit()
        {
            Assert.IsTrue(actor.Held);
            Vector3 position=room.relay.transform.position;
            body.position=position+Vector3.back*1.74f+Vector3.up*0.92f;
            body.rotation=Quaternion.identity;
            body.linearVelocity=Vector3.zero;
            actor.eye.localRotation=Quaternion.identity;
            Rigidbody cube=actor.Held.GetComponent<Rigidbody>();
            cube.position=position+Vector3.up*1.55f;
            yield return Tick(4);
            Assert.IsFalse(room.relay.IsActive);
            Assert.IsTrue(actor.Interact());
            yield return Tick(36);
            Assert.IsTrue(room.relay.IsActive);
        }

        [UnityTest]
        public IEnumerator CargoRoundTripUnlocksAndTransfersToUndertow()
        {
            yield return Open(2);
            Photo("cargo");
            Aim(Channel.Blue,new Vector3(-9.68f,1.6f,-1.5f));
            Aim(Channel.Orange,new Vector3(9.68f,1.6f,1));
            WalkInto(Pair.Blue);
            yield return Tick(5);
            Assert.Greater(body.position.x,5);
            yield return PickUp();
            yield return CarryThrough(Pair.Orange);
            Assert.Less(body.position.x,-5);
            yield return Deposit();
            Assert.IsTrue(room.manager.IsSolved);
            yield return ThroughExit(3);
        }

        [UnityTest]
        public IEnumerator FieldDestroysCargoThenShootingThroughFieldAllowsReturn()
        {
            yield return Open(3);
            Photo("undertow");
            yield return Stand(new Vector3(-3.5f,0,-2f),Vector3.forward);
            Aim(Channel.Blue,new Vector3(-3.5f,1.6f,-7.77f));
            Aim(Channel.Orange,new Vector3(-3.5f,1.6f,10.77f));
            yield return PickUp();
            body.position=new Vector3(-3.5f,0.93f,1);
            actor.Held.GetComponent<Rigidbody>().position=new Vector3(-3.5f,1.45f,1.65f);
            yield return Tick(4);
            Assert.IsFalse(Pair.Blue || Pair.Orange);
            Assert.IsTrue(room.manager.cubes[0].Dissolving);
            yield return Stand(new Vector3(-3.5f,0,4f),Vector3.back);
            Aim(Channel.Blue,new Vector3(-3.5f,1.6f,-7.77f));
            Aim(Channel.Orange,new Vector3(-3.5f,1.6f,10.77f));
            yield return Tick(23);
            WalkInto(Pair.Orange);
            yield return Tick(4);
            Assert.Less(body.position.z,-4);
            yield return PickUp();
            yield return CarryThrough(Pair.Blue);
            Assert.Greater(body.position.z,7);
            yield return Deposit();
            Assert.IsTrue(room.manager.IsSolved);
            yield return ThroughExit(4);
        }
    }
}
#endif
