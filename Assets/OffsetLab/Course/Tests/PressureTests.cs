#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace OffsetLab.Tide.Tests
{
    public sealed partial class RouteTests
    {
        private IEnumerator Drop(float x,float z,int side)
        {
            yield return Stand(new Vector3(x,6,z-2.19f),Vector3.forward);
            Aim(Channel.Orange,new Vector3((room.number==4?7.69f:11.69f)*side,8.2f,z));
            Aim(Channel.Blue,new Vector3(x,0,z));
            Assert.IsTrue(Pair.Paired);
            actor.eye.localRotation=Quaternion.Euler(72,0,0);
            yield return null;yield return null;
            Photo("well"+room.number);
            body.position=new Vector3(x,6.89f,z-1.69f);
            body.linearVelocity=new Vector3(0,-0.35f,3.4f);
            float speed=0;
            for(int i=0;i<136;i++)
            {
                yield return new WaitForFixedUpdate();
                speed=Mathf.Max(speed,-side*body.linearVelocity.x);
            }
            Assert.Greater(speed,9.5f,"Should keep vertical speed through the turn. Final pose "+body.position);
            Assert.IsTrue(room.receiver.IsActive,"The flight detector did not fire.");
            Assert.AreEqual(4.1f,body.position.y,0.12f,"Landing "+body.position);
            Assert.IsTrue(room.manager.IsSolved);
        }

        [UnityTest]
        public IEnumerator DropGainsVelocityAndLandsOnUpperWalkway()
        {
            yield return Open(4);
            Photo("pressure");
            yield return Drop(-4,0,-1);
            Assert.Greater(body.position.x,0.1f);
            yield return ThroughExit(5);
        }

        [UnityTest]
        public IEnumerator HighTideNeedsBothSignalsAndTheFerryCarriesTheRider()
        {
            yield return Open(5);
            Photo("tide");
            Aim(Channel.Orange,new Vector3(-11.69f,8,-6));
            Aim(Channel.Blue,new Vector3(11.69f,8,-6));
            WalkInto(Pair.Blue);
            yield return Tick(5);
            Assert.Less(body.position.x,-8f);
            yield return PickUp();
            yield return CarryThrough(Pair.Orange);
            yield return Deposit();
            yield return Tick(46);
            Assert.IsFalse(room.manager.IsSolved);
            Assert.IsTrue(((SlidingDoor)room.manager.resetAlso[1]).IsFullyOpen);
            yield return Drop(8,2.5f,1);
            Assert.Less(body.position.x,4.4f);
            Ferry ferry=room.GetComponent<Ferry>();
            yield return Stand(new Vector3(0,3.2f,6.8f),Vector3.forward);
            yield return Tick(162);
            Assert.IsTrue(ferry.platform.IsActive && ferry.platform.AtTarget);
            Assert.AreEqual(11.9f,body.position.z,0.52f);
            Assert.AreEqual(4.1f,body.position.y,0.09f);
            yield return ThroughExit(6);
        }

        [UnityTest]
        public IEnumerator ResetClearsTheDropAndReturnsTheFerry()
        {
            yield return Open(5);
            SlideDeck deck=room.GetComponent<Ferry>().platform;
            deck.SetActiveState(true);
            room.manager.cubes[0].Fizzle();
            yield return Tick(7);
            Assert.IsFalse(deck.AtTarget);
            room.Restart();
            yield return Tick(4);
            Assert.IsTrue(deck.AtTarget && !deck.IsActive);
            Assert.IsFalse(room.manager.IsSolved || room.relay.IsActive || room.receiver.IsActive);
            Assert.IsFalse(room.manager.cubes[0].Dissolving);
            Assert.AreEqual(6.8f,deck.transform.position.z,0.01f);
        }
    }
}
#endif
