#if UNITY_EDITOR
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace OffsetLab.Tide.Tests
{
    public sealed partial class RouteTests
    {
        private CourseRoom room;
        private Carrier actor;
        private Rigidbody body;
        private PortalPair Pair => actor.portals;

        private static IEnumerator Tick(int n=2)
        {
            Physics.SyncTransforms();
            while(n-->0) yield return new WaitForFixedUpdate();
        }

        private IEnumerator Open(int id)
        {
            Time.timeScale=1;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Route.PathFor(id),
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            room=Object.FindFirstObjectByType<CourseRoom>();
            Assert.IsNotNull(room);
            Assert.AreEqual(id,room.number);
            actor=room.manager.player;
            room.motor.ReadDesktopInput=false;
            body=actor.GetComponent<Rigidbody>();
            Assert.IsNotNull(actor.eye.GetComponentInChildren<ProjectorRig>());
            Assert.AreEqual(room,room.departure.room);
            Assert.IsFalse(room.manager.IsSolved);
            yield return Tick(3);
        }

        private void Photo(string name)
        {
            if(!File.Exists("TidePhotos.on"))return;
            UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Offset Lab/Capture camera preview");
            File.Copy("TidePreviews/"+SceneManager.GetActiveScene().name+".jpg",name+".jpg",true);
        }

        private void Aim(Channel colour,Vector3 point)
        {
            Ray r=new Ray(actor.eye.position,point-actor.eye.position);
            Assert.IsTrue(room.motor.Place(colour,r),"Unreachable socket at "+point);
        }

        private void WalkInto(Transform frame)
        {
            body.position=frame.position+frame.forward*0.335f;
            body.rotation=Quaternion.LookRotation(-frame.forward);
            body.linearVelocity=-frame.forward*4.2f;
            Physics.SyncTransforms();
        }

        private IEnumerator ThroughExit(int next)
        {
            Assert.IsTrue(room.manager.IsSolved);
            yield return Tick(48);
            Assert.IsTrue(room.manager.exitDoor.IsFullyOpen);
            Vector3 cabin=room.departure.transform.position;
            body.position=new Vector3(cabin.x,cabin.y-0.4f,cabin.z);
            body.linearVelocity=Vector3.zero;
            yield return Tick(3);
            Assert.IsTrue(room.Leaving || room.Completed);
            float end=Time.realtimeSinceStartup+20f;
            while(Time.realtimeSinceStartup<end)
            {
                if(next==Route.Titles.Length && room && room.Completed)break;
                if(next<Route.Titles.Length && SceneManager.GetActiveScene().path==Route.PathFor(next))break;
                yield return null;
            }
            if(next==Route.Titles.Length) Assert.IsTrue(room.Completed);
            else Assert.AreEqual(Route.PathFor(next),SceneManager.GetActiveScene().path);
        }

        [UnityTearDown]
        public IEnumerator ResetClock()
        {
            Time.timeScale=1;
            Scene previous=SceneManager.GetActiveScene();
            if(previous.path.StartsWith(Route.Folder+"/Scenes/",System.StringComparison.Ordinal)
                || previous.path==Route.Bench)
            {
                Scene blank=SceneManager.CreateScene("Clean test stand");
                SceneManager.SetActiveScene(blank);
                yield return SceneManager.UnloadSceneAsync(previous);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator BenchPlateCabinUsesTheWeightedSwitch()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Route.Bench,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            BenchLink link=Object.FindFirstObjectByType<BenchLink>();
            Assert.IsNotNull(link);
            ChamberManager m=link.manager;
            Rigidbody pilot=m.player.GetComponent<Rigidbody>();
            pilot.position=new Vector3(0,0.92f,4.6f);
            yield return Tick(5);
            Assert.AreEqual(Route.Bench,SceneManager.GetActiveScene().path);
            m.cubes[0].GetComponent<Rigidbody>().position=m.required[0].transform.position+Vector3.up*0.48f;
            float end=Time.realtimeSinceStartup+15;
            while (SceneManager.GetActiveScene().path==Route.Bench && Time.realtimeSinceStartup<end)
                yield return null;
            Assert.AreEqual(Route.PathFor(0),SceneManager.GetActiveScene().path);
        }

        [UnityTest]
        public IEnumerator BenchGreenCabinOpensIntake()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Route.Bench,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            BenchLink link=Object.FindFirstObjectByType<BenchLink>();
            Assert.IsNotNull(link);
            link.manager.player.GetComponent<Rigidbody>().position=new Vector3(4,1,4.8f);
            float end=Time.realtimeSinceStartup+15;
            while (SceneManager.GetActiveScene().path==Route.Bench && Time.realtimeSinceStartup<end)
                yield return null;
            Assert.AreEqual(Route.PathFor(0),SceneManager.GetActiveScene().path);
        }

        [UnityTest]
        public IEnumerator IntakeSeedTransitResetAndWalkThroughCabin()
        {
            yield return Open(0);
            Assert.IsTrue(Pair.Orange && !Pair.Blue);
            Photo("intake");
            Aim(Channel.Blue,new Vector3(-4,2,7.77f));
            Assert.IsTrue(Pair.Paired);
            body.position=new Vector3(-4,0.93f,4.6f);
            yield return Tick(4);
            yield return null; yield return null;
            Photo("paired");
            WalkInto(Pair.Blue);
            yield return Tick(4);
            Assert.IsTrue(room.manager.IsSolved && body.position.x>0);
            room.Restart();
            yield return Tick(4);
            Assert.IsTrue(Pair.Orange && !Pair.Blue);
            Assert.IsFalse(room.manager.IsSolved);
            Aim(Channel.Blue,new Vector3(-4,2,7.77f));
            WalkInto(Pair.Blue);
            yield return Tick(4);
            yield return ThroughExit(1);
        }

        [UnityTest]
        public IEnumerator WalkFromSpawnThroughIntakeWithoutRepositioning()
        {
            yield return Open(0);
            Assert.IsTrue(room.motor.Place(Channel.Blue,actor.Aim));
            float deadline=Time.realtimeSinceStartup+18f;
            while (room && room.Running && Time.realtimeSinceStartup<deadline)
            {
                room.motor.SetMovement(Vector2.up,false);
                yield return new WaitForFixedUpdate();
            }
            if (room) Assert.IsTrue(room.Leaving,"Stopped at "+body.position);
            while(SceneManager.GetActiveScene().path!=Route.PathFor(1) && Time.realtimeSinceStartup<deadline+4)
                yield return null;
            Assert.AreEqual(Route.PathFor(1),SceneManager.GetActiveScene().path);
        }

        [UnityTest]
        public IEnumerator BreakwaterTwoGatesAndFallRecovery()
        {
            yield return Open(1);
            Photo("breakwater");
            body.position=new Vector3(0,-2.2f,0);
            yield return Tick(3);
            Assert.Greater(body.position.y,0.85f);
            yield return null;
            Aim(Channel.Orange,new Vector3(3.8f,2,11.77f));
            Aim(Channel.Blue,new Vector3(-8.7f,2,-4.3f));
            WalkInto(Pair.Blue);
            yield return Tick(5);
            Assert.IsTrue(room.manager.IsSolved);
            Assert.Greater(body.position.z,5f);
            yield return ThroughExit(2);
        }
    }
}
#endif
