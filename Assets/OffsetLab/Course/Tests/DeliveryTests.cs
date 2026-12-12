#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace OffsetLab.Tide.Tests
{
    public sealed partial class RouteTests
    {
        private IEnumerator TakeAt(int index)
        {
            LoadCube item=room.manager.cubes[index];
            yield return Stand(item.transform.position+Vector3.back*1.67f-Vector3.up*0.4f,Vector3.forward);
            actor.eye.LookAt(item.transform);
            Physics.SyncTransforms();
            Assert.IsTrue(actor.Interact());
            Assert.AreSame(item,actor.Held);
            yield return Tick(3);
        }

        private IEnumerator DropAt(Vector3 target)
        {
            Assert.IsTrue(actor.Held);
            body.position=target+Vector3.up*0.92f+Vector3.back*1.71f;
            body.rotation=Quaternion.identity;
            actor.eye.localRotation=Quaternion.identity;
            body.linearVelocity=Vector3.zero;
            actor.Held.GetComponent<Rigidbody>().position=target+Vector3.up*1.57f;
            yield return Tick(4);
            actor.Drop();
            yield return Tick(42);
        }

        [UnityTest]
        public IEnumerator TwinLocksRequiresBothCargoLoads()
        {
            yield return Open(6);
            Photo("locks");
            Assert.AreEqual(2,room.manager.required.Length);
            for(int i=0;i<2;i++)
            {
                int s=2*i-1;
                yield return Stand(new Vector3(0,0,-5.4f),Vector3.forward);
                if(i==0) Aim(Channel.Blue,new Vector3(0,1.62f,2.8f));
                Aim(Channel.Orange,new Vector3(s*12.64f,1.62f,-1));
                WalkInto(Pair.Blue);
                yield return Tick(5);
                Assert.Greater(s*body.position.x,9f);
                yield return TakeAt(i);
                yield return CarryThrough(Pair.Orange);
                yield return DropAt(room.manager.required[i].transform.position);
                Assert.IsTrue(room.manager.required[i].IsActive);
                Assert.AreEqual(i==1,room.manager.IsSolved);
            }
            yield return ThroughExit(7);
        }

        [UnityTest]
        public IEnumerator RainfallRoutesLooseBoxAndLiftsBridge()
        {
            yield return Open(7);
            Photo("rain");
            Aim(Channel.Orange,new Vector3(-4,5.75f,10));
            Aim(Channel.Blue,new Vector3(0,0,-1.5f));
            yield return PickUp();
            yield return DropAt(new Vector3(0.84f,0,-1.5f));
            yield return Tick(107);
            Assert.IsTrue(room.manager.IsSolved,"Cargo did not reach the suspended delivery tile");
            SlideDeck bridge=(SlideDeck)room.manager.resetAlso[1];
            Assert.IsTrue(bridge.IsActive && bridge.AtTarget);
            Assert.AreEqual(0,bridge.transform.position.y,0.02f);
            yield return Stand(new Vector3(4,0,0.35f),Vector3.forward);
            room.motor.SetMovement(Vector2.up,false);
            yield return Tick(83);
            room.motor.StopInput();
            Assert.Greater(body.position.z,7.5f);
            Assert.IsFalse(room.Leaving);
            room.Restart();
            yield return Tick(3);
            Assert.IsFalse(room.manager.IsSolved || bridge.IsActive);
            Assert.Less(bridge.transform.position.y,-2);
        }
    }
}
#endif
