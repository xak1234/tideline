using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace OffsetLab.EditorTools
{
    public static partial class KitBuilder
    {
        private static GameObject Place(string name, float x, float y, float z, float yaw = 0f)
        {
            GameObject item = (GameObject)PrefabUtility.InstantiatePrefab(Asset(name));
            item.transform.SetPositionAndRotation(new Vector3(x, y, z), Quaternion.Euler(0, yaw, 0));
            PrefabUtility.RecordPrefabInstancePropertyModifications(item.transform);
            return item;
        }

        private static void SetUpBench()
        {
            // Open test stand. All equipment can be reached without solving anything.
            for (int x = -6; x <= 6; x += 4)
            {
                for (int z = -4; z <= 4; z += 4)
                    Place(x == 6 ? "Catwalk" : "PortalFloor", x, -0.1f, z);
                Place(x == 6 ? "Glass" : x == 2 ? "BackWall" : "PortalWall", x, 2f, 5.9f, 180f);
            }
            Place("PortalCeiling", -6f, 4.1f, 4f);
            Place("PortalWall", 7.9f, 2f, 0f, -90f);
            Place("PortalWall", -7.9f, 2f, 0f, 90f);
            Place("ResetField", -4, 0, -0.25f);
            SlidingDoor entry = Place("DoorEntry", 4, 0, 2.7f).GetComponent<SlidingDoor>();
            SlidingDoor exit = Place("DoorExit", 0, 0, 2.7f).GetComponent<SlidingDoor>();
            LoadCube cube = Place("LoadCube", 0, 0.43f, -1.55f).GetComponent<LoadCube>();
            PressurePlate plate = Place("Plate", 1.9f, 0, 0).GetComponent<PressurePlate>();
            SlideDeck lift = Place("Lift", 5, 0.12f, -2.8f).GetComponent<SlideDeck>();
            SlideDeck shuttle = Place("Shuttle", -6, 0.12f, -4).GetComponent<SlideDeck>();
            Carrier player = Place("Player", 0, 0.93f, -4).GetComponent<Carrier>();
            ChamberManager manager = Place("ChamberManager", 0, 0, 0).GetComponent<ChamberManager>();
            manager.required = new PuzzleSignal[] { plate };
            manager.cubes = new[] { cube };
            manager.player = player;
            manager.exitDoor = exit;
            manager.resetAlso = new Actuator[] { entry, lift, shuttle };
            BenchPilot pilot = player.GetComponent<BenchPilot>();
            pilot.manager = manager;
            PrefabUtility.RecordPrefabInstancePropertyModifications(manager);
            PrefabUtility.RecordPrefabInstancePropertyModifications(pilot);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.59f, 0.66f, 0.71f);
            Light key = new GameObject("Bench light").AddComponent<Light>();
            key.type = LightType.Directional;
            key.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            key.intensity = 0.94f;
            key.shadows = LightShadows.Soft;
        }
    }
}
