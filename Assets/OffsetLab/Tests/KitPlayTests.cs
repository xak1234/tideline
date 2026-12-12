#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace OffsetLab.Tests
{
    public sealed class KitPlayTests
    {
        private const string Root = "Assets/OffsetLab/Generated/";
        private static readonly Vector3 Origin = new Vector3(300f, 20f, 300f);
        private readonly List<GameObject> created = new List<GameObject>();
        private static Vector3 At(float x, float y, float z) => Origin + new Vector3(x, y, z);

        private GameObject Spawn(string name, float x, float y, float z, float yaw = 0f)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefabs/" + name + ".prefab");
            Assert.That(prefab, Is.Not.Null, "Build the Phase 1 kit first. Missing " + name);
            GameObject item = Object.Instantiate(prefab, At(x, y, z), Quaternion.Euler(0, yaw, 0));
            created.Add(item);
            if (item.TryGetComponent(out BenchPilot pilot)) pilot.enabled = false;
            return item;
        }

        private Carrier Player(float x = 0, float y = 0.91f, float z = -1.5f)
        {
            return Spawn("Player", x, y, z).GetComponent<Carrier>();
        }

        private static IEnumerator Ticks(int count = 2)
        {
            Physics.SyncTransforms();
            for (int i = 0; i < count; i++) yield return new WaitForFixedUpdate();
        }

        private static Ray Shot(float x) => new Ray(At(x, 2, 0), Vector3.forward);

        private PortalPair Pair(Carrier player)
        {
            Spawn("PortalWall", 0, 2, 4, 180);
            Spawn("PortalWall", 4, 2, 4, 180);
            Physics.SyncTransforms();
            PortalPair pair = player.portals;
            Assert.IsTrue(pair.TryPlace(Channel.Blue, Shot(0)));
            Assert.IsTrue(pair.TryPlace(Channel.Orange, Shot(4)));
            return pair;
        }

        [UnityTearDown]
        public IEnumerator CleanUp()
        {
            foreach (GameObject item in created) if (item) Object.Destroy(item);
            created.Clear();
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator WhiteFacesAcceptAndBadHitsKeepTheOriginalPair()
        {
            PortalPair pair = Pair(Player());
            Transform blue = pair.Blue;
            Vector3 original = blue.position;
            int denied = 0;
            pair.placementResult.AddListener(ok => { if (!ok) denied++; });
            Spawn("BackWall", 8, 2, 4, 180);
            Spawn("Glass", 12, 2, 4, 180);
            Spawn("Catwalk", 16, -0.1f, 0);
            Spawn("PortalFloor", 20, -0.1f, 0);
            Spawn("PortalCeiling", 24, 4.1f, 0);
            Physics.SyncTransforms();
            Assert.IsFalse(pair.TryPlace(Channel.Blue, Shot(8)));
            Assert.IsFalse(pair.TryPlace(Channel.Blue, Shot(12)));
            Assert.IsFalse(pair.TryPlace(Channel.Blue, Shot(1.7f)));
            Assert.IsFalse(pair.TryPlace(Channel.Blue, Shot(4)));
            Assert.IsFalse(pair.TryPlace(Channel.Blue, new Ray(At(0, 2, 6), Vector3.back)));
            Assert.IsFalse(pair.TryPlace(Channel.Blue, new Ray(At(16, 2, 0), Vector3.down)));
            Assert.AreEqual(6, denied);
            Assert.AreSame(blue, pair.Blue);
            Assert.AreEqual(original, blue.position);
            Assert.IsTrue(pair.TryPlace(Channel.Blue, new Ray(At(20, 2, 0), Vector3.down)));
            Assert.IsTrue(pair.TryPlace(Channel.Orange, new Ray(At(24, 2, 0), Vector3.up)));
            Assert.IsTrue(pair.Paired);
            pair.Clear();
            Assert.IsFalse(pair.Blue || pair.Orange);
            yield return null;
        }

        [UnityTest]
        public IEnumerator FreeCubeTransfersAndKeepsSpeed()
        {
            Pair(Player());
            Rigidbody cube = Spawn("LoadCube", 0, 2, 3.46f).GetComponent<Rigidbody>();
            cube.useGravity = false;
            cube.linearVelocity = Vector3.forward * 6f;
            yield return Ticks();
            Assert.AreEqual(Origin.x + 4f, cube.position.x, 0.03f);
            Assert.AreEqual(-6f, cube.linearVelocity.z, 0.05f);
        }

        [UnityTest]
        public IEnumerator CarriedLoadAndPlayerCrossTogether()
        {
            Carrier actor = Player(0, 2, 2.55f);
            PortalPair pair = actor.portals;
            Spawn("PortalWall", 0, 2, 4, 180);
            Spawn("PortalWall", 4, 2, 4, 180);
            Physics.SyncTransforms();
            Assert.IsTrue(pair.TryPlace(Channel.Blue, new Ray(At(0, 2, 3.12f), Vector3.forward)));
            Assert.IsTrue(pair.TryPlace(Channel.Orange, Shot(4)));
            LoadCube cube = Spawn("LoadCube", 0, 2, 3.46f).GetComponent<LoadCube>();
            actor.eye.LookAt(cube.transform);
            Physics.SyncTransforms();
            Assert.IsTrue(actor.Interact());
            Rigidbody body = actor.GetComponent<Rigidbody>();
            body.linearVelocity = Vector3.forward * 2f;
            yield return Ticks(3);
            Assert.AreEqual(Origin.x + 4f, body.position.x, 0.05f);
            Assert.AreEqual(body.position.x, cube.GetComponent<Rigidbody>().position.x, 0.05f);
            Assert.AreSame(cube, actor.Held);
        }

        [UnityTest]
        public IEnumerator APlayerPushingALockedDoorCannotTripItsSafetySensor()
        {
            SlidingDoor door = Spawn("DoorExit", 0, 0, 0).GetComponent<SlidingDoor>();
            Rigidbody body = Player(0, 1f, -0.46f).GetComponent<Rigidbody>();
            body.useGravity = false;
            body.linearVelocity = Vector3.forward * 2f;
            yield return Ticks(20);
            Assert.IsFalse(door.IsActive || door.IsObstructed || door.IsFullyOpen);
            Assert.Less(body.position.z, Origin.z - 0.38f);
            Assert.AreEqual(Origin.y + 1.45f, door.leaf.position.y, 0.01f);
        }

        [UnityTest]
        public IEnumerator BlockedExitRefusesTransit()
        {
            Pair(Player());
            Spawn("BackWall", 4, 2, 3.3f);
            Rigidbody cube = Spawn("LoadCube", 0, 2, 3.46f).GetComponent<Rigidbody>();
            cube.linearVelocity = Vector3.forward * 4f;
            yield return Ticks(4);
            Assert.AreEqual(Origin.x, cube.position.x, 0.05f);
        }

        [UnityTest]
        public IEnumerator PlayerTransfersThroughFloorToWall()
        {
            Carrier actor = Player(0, 2, -2);
            Spawn("PortalFloor", 0, -0.1f, 0);
            Spawn("PortalWall", 4, 2, 4, 180);
            Physics.SyncTransforms();
            Assert.IsTrue(actor.portals.TryPlace(Channel.Blue, new Ray(At(0, 2, 0), Vector3.down)));
            Assert.IsTrue(actor.portals.TryPlace(Channel.Orange, Shot(4)));
            Rigidbody body = actor.GetComponent<Rigidbody>();
            body.position = At(0, 0.94f, 0);
            body.linearVelocity = Vector3.down * 7f;
            yield return Ticks();
            Assert.AreEqual(Origin.x + 4f, body.position.x, 0.01f);
            Assert.Less(body.linearVelocity.z, -6.9f);
        }

        [UnityTest]
        public IEnumerator HandUsesFirstSolidAndDropsOntoPlate()
        {
            Spawn("PortalFloor", 0, -0.1f, 0);
            Carrier actor = Player(0, 0.92f, -1.65f);
            LoadCube cube = Spawn("LoadCube", 0, 0.48f, 0).GetComponent<LoadCube>();
            PressurePlate plate = Spawn("Plate", 0, 0, 0).GetComponent<PressurePlate>();
            GameObject barrier = Spawn("Glass", 0, 2, -0.85f);
            yield return Ticks(8);
            actor.eye.LookAt(cube.transform);
            Assert.IsFalse(actor.Interact());
            barrier.SetActive(false);
            Physics.SyncTransforms();
            Assert.IsTrue(actor.Interact());
            Assert.AreSame(cube, actor.Held);
            yield return Ticks(5);
            Assert.IsFalse(plate.IsActive, "A carried load must not power a plate.");
            Assert.IsTrue(actor.Interact());
            yield return Ticks(25);
            Assert.IsFalse(cube.IsHeld);
            Assert.IsTrue(plate.IsActive);
        }

        [UnityTest]
        public IEnumerator FieldClearsPairAndDissolvesCarriedLoadOnce()
        {
            Carrier actor = Player();
            PortalPair pair = Pair(actor);
            LoadCube cube = Spawn("LoadCube", 0, 1.4f, 0.3f).GetComponent<LoadCube>();
            Vector3 home = cube.transform.position;
            actor.eye.LookAt(home);
            Physics.SyncTransforms();
            Assert.IsTrue(actor.Interact());
            Spawn("ResetField", 0, 0, -1.5f);
            yield return Ticks(3);
            Assert.IsFalse(pair.Blue || pair.Orange);
            Assert.IsFalse(actor.Held);
            Assert.IsTrue(cube.Dissolving);
            Assert.IsFalse(cube.GetComponent<Collider>().enabled);
            Assert.Less(cube.shell.localScale.x, 1f);
            yield return Ticks(23);
            Assert.IsFalse(cube.Dissolving);
            Assert.IsTrue(cube.GetComponent<Collider>().enabled);
            Assert.Less(Vector3.Distance(home, cube.GetComponent<Rigidbody>().position), 0.25f);
        }

        [UnityTest]
        public IEnumerator LooseCubeFizzleResetAndOutOfBoundsRestoreTheSameBody()
        {
            Spawn("ResetField", 0, 0, 2);
            LoadCube cube = Spawn("LoadCube", 0, 1, -1).GetComponent<LoadCube>();
            Rigidbody body = cube.GetComponent<Rigidbody>();
            Vector3 home = body.position;
            body.position = At(0, 1, 2);
            yield return Ticks(3);
            Assert.IsTrue(cube.Dissolving);
            cube.Respawn();
            Assert.AreEqual(home, body.position);
            Assert.AreEqual(Vector3.one, cube.shell.localScale);
            Assert.AreEqual(Vector3.zero, body.linearVelocity);
            Assert.IsFalse(body.isKinematic);
            body.position = new Vector3(300f, cube.killY - 1f, 300f);
            yield return Ticks(2);
            Assert.Less(Vector3.Distance(home, body.position), 0.05f);
        }

        [UnityTest]
        public IEnumerator TwoLoadsReleaseOnlyAfterTheLastLeaves()
        {
            Spawn("PortalFloor", 0, -0.1f, 0);
            PressurePlate plate = Spawn("Plate", 0, 0, 0).GetComponent<PressurePlate>();
            float rest = plate.cap.localPosition.y;
            int edges = 0;
            plate.changed.AddListener(value => edges++);
            SlideDeck linked = Spawn("Lift", 5, 0, 0).GetComponent<SlideDeck>();
            plate.directOutputs = new Actuator[] { linked };
            Carrier player = Player(-0.48f, 0.965f, 0);
            LoadCube box = Spawn("LoadCube", 0.48f, 0.47f, 0).GetComponent<LoadCube>();
            yield return Ticks(40);
            Assert.AreEqual(1, edges);
            Assert.IsTrue(linked.IsActive);
            Assert.AreEqual(rest - plate.travel, plate.cap.localPosition.y, 0.001f);
            Assert.AreEqual(plate.held, plate.lamp.sharedMaterial);
            box.Fizzle();
            yield return Ticks();
            Assert.IsTrue(plate.IsActive);
            player.GetComponent<Rigidbody>().position = At(0, 1, -1.6f);
            yield return Ticks(10);
            Assert.IsFalse(plate.IsActive);
            Assert.IsFalse(linked.IsActive);
            Assert.AreEqual(2, edges);
            Assert.AreEqual(rest, plate.cap.localPosition.y, 0.001f);
        }

        [UnityTest]
        public IEnumerator AllRequiredGateAndSafetyReopenThenRelock()
        {
            SlidingDoor exit = Spawn("DoorExit", 0, 0, 4).GetComponent<SlidingDoor>();
            SlidingDoor entry = Spawn("DoorEntry", -4, 0, 4).GetComponent<SlidingDoor>();
            ChamberManager manager = Spawn("ChamberManager", 0, 0, 0).GetComponent<ChamberManager>();
            manager.exitDoor = exit;
            Assert.IsFalse(manager.AllActive());
            Assert.IsTrue(entry.IsActive);
            manager.required = new PuzzleSignal[] { null };
            Assert.IsFalse(manager.AllActive());
            PressurePlate a = Spawn("Plate", 0, 0, 0).GetComponent<PressurePlate>();
            PressurePlate b = Spawn("Plate", 4, 0, 0).GetComponent<PressurePlate>();
            manager.required = new PuzzleSignal[] { a, b };
            Spawn("LoadCube", 0, 0.47f, 0);
            yield return Ticks(5);
            Assert.IsFalse(exit.IsActive);
            LoadCube second = Spawn("LoadCube", 4, 0.47f, 0).GetComponent<LoadCube>();
            yield return Ticks(55);
            Assert.IsTrue(manager.IsSolved);
            Assert.IsTrue(exit.IsFullyOpen);
            Assert.AreEqual(exit.unlocked, exit.indicator.sharedMaterial);
            Rigidbody occupant = Player(0, 1f, 4).GetComponent<Rigidbody>();
            occupant.useGravity = false;
            second.gameObject.SetActive(false);
            yield return Ticks(5);
            Assert.IsFalse(manager.IsSolved);
            Assert.AreEqual(exit.locked, exit.indicator.sharedMaterial);
            Assert.IsTrue(exit.IsObstructed && exit.IsFullyOpen);
            occupant.position = At(0, 1, 6);
            yield return Ticks(55);
            Assert.IsFalse(exit.IsObstructed);
            Assert.AreEqual(Origin.y + 1.45f, exit.leaf.position.y, 0.01f);
        }

        [UnityTest]
        public IEnumerator LiftCarriesPhysicsBodyAndArrivesOncePerLeg()
        {
            SlideDeck lift = Spawn("Lift", 0, 0, 0).GetComponent<SlideDeck>();
            lift.localOffset = Vector3.up;
            Rigidbody rider = Player(0, 0.92f, 0).GetComponent<Rigidbody>();
            List<bool> events = new List<bool>();
            lift.arrived.AddListener(events.Add);
            lift.SetActiveState(true);
            lift.SetActiveState(true);
            yield return Ticks(42);
            Assert.IsTrue(lift.AtTarget);
            Assert.AreEqual(Origin.y + 1f, lift.GetComponent<Rigidbody>().position.y, 0.01f);
            Assert.AreEqual(Origin.y + 1.9f, rider.position.y, 0.06f);
            lift.SetActiveState(false);
            yield return Ticks(42);
            CollectionAssert.AreEqual(new[] { true, false }, events);
            Assert.AreEqual(Origin.y, lift.GetComponent<Rigidbody>().position.y, 0.01f);
        }

        [UnityTest]
        public IEnumerator ResetReleasesGripCancelsTravelAndLeavesUnlistedEquipmentAlone()
        {
            ChamberManager manager = Spawn("ChamberManager", 0, 0, 0).GetComponent<ChamberManager>();
            Carrier actor = Player();
            Pair(actor);
            LoadCube held = Spawn("LoadCube", 0, 1.4f, 0).GetComponent<LoadCube>();
            LoadCube other = Spawn("LoadCube", 10, 1f, 0).GetComponent<LoadCube>();
            LoadCube spare = Spawn("LoadCube", 14, 1f, 0).GetComponent<LoadCube>();
            SlideDeck shuttle = Spawn("Shuttle", -6, 0, 0).GetComponent<SlideDeck>();
            manager.player = actor;
            manager.cubes = new[] { held, spare };
            manager.resetAlso = new Actuator[] { shuttle };
            Vector3 loadHome = held.transform.position;
            Vector3 deckHome = shuttle.transform.position;
            actor.eye.LookAt(loadHome);
            Physics.SyncTransforms();
            Assert.IsTrue(actor.Interact());
            shuttle.SetActiveState(true);
            spare.Fizzle();
            other.Fizzle();
            yield return Ticks(5);
            Assert.Greater(shuttle.GetComponent<Rigidbody>().position.x, deckHome.x);
            manager.ResetChamber();
            manager.ResetChamber();
            Assert.IsFalse(actor.Held || actor.portals.Blue || actor.portals.Orange);
            Assert.IsFalse(spare.Dissolving);
            Assert.IsTrue(other.Dissolving);
            Assert.IsTrue(shuttle.AtTarget);
            Assert.AreEqual(deckHome, shuttle.GetComponent<Rigidbody>().position);
            Assert.AreEqual(loadHome, held.GetComponent<Rigidbody>().position);
            Assert.AreEqual(Vector3.zero, held.GetComponent<Rigidbody>().linearVelocity);
        }

        [UnityTest]
        public IEnumerator SavedBenchIsWiredAndCanResetAfterSolving()
        {
            string path = Root + "EquipmentBench.unity";
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path,
                new LoadSceneParameters(LoadSceneMode.Additive));
            Scene scene = SceneManager.GetSceneByPath(path);
            ChamberManager manager = null;
            foreach (GameObject item in scene.GetRootGameObjects())
                if (item.TryGetComponent(out ChamberManager component)) manager = component;
            Assert.IsNotNull(manager);
            Assert.AreEqual(1, manager.required.Length);
            Assert.AreEqual(3, manager.resetAlso.Length);
            Assert.AreSame(manager, manager.player.GetComponent<BenchPilot>().manager);
            Assert.IsFalse(manager.IsSolved);
            Assert.IsTrue(manager.player.Interact(), "Spawn view should point at the cube.");
            manager.player.Drop();
            Rigidbody body = manager.cubes[0].GetComponent<Rigidbody>();
            body.position = manager.required[0].transform.position + Vector3.up * 0.47f;
            yield return Ticks(55);
            Assert.IsTrue(manager.IsSolved && manager.exitDoor.IsFullyOpen);
            manager.ResetChamber();
            yield return Ticks(3);
            Assert.IsFalse(manager.IsSolved || manager.exitDoor.IsActive);
            Assert.IsFalse(manager.required[0].IsActive);
            yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}
#endif
