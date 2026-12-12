using UnityEngine;

namespace OffsetLab.EditorTools
{
    public static partial class KitBuilder
    {
        private static void Door(string name, bool opened)
        {
            GameObject root = new GameObject(name);
            GameObject carriage = Child(root, "Leaf", Vector3.up * 1.45f);
            GameObject leaf = Child(carriage, "Shutter", Vector3.zero);
            Solid(leaf, new Vector3(2.38f, 2.9f, 0.22f));
            Box(leaf, "Armour", "Slate", 0, 0, 0, 2.38f, 2.9f, 0.22f);
            for (int s = -1; s <= 1; s += 2)
            {
                Box(leaf, "Seam " + s, "Rubber", 0f, 0f, s * 0.115f, 0.055f, 2.9f, 0.01f);
                Box(leaf, "Belt " + s, "Steel", 0, -0.75f, s * 0.12f, 2.38f, 0.15f, 0.015f);
                for (int i = 0; i < 3; i++)
                    Box(leaf, "Latch " + s + "-" + i, "Brass", -0.25f + i * 0.25f,
                        0, s * 0.12f, 0.1f, 0.36f, 0.02f).transform.localRotation =
                        Quaternion.Euler(0, 0, -22f);
                Box(root, "Post " + s, "Steel", s * 1.31f, 1.55f, 0f, 0.22f, 3.1f, 0.44f);
                Solid(root, new Vector3(0.22f, 3.1f, 0.44f), new Vector3(s * 1.31f, 1.55f, 0f));
            }
            Box(root, "Header", "Rubber", 0, 3.1f, 0, 2.85f, 0.4f, 0.5f);
            Solid(root, new Vector3(2.85f, 0.4f, 0.5f), Vector3.up * 3.1f);
            SlidingDoor door = root.AddComponent<SlidingDoor>();
            door.leaf = Body(carriage, true);
            door.shutter = leaf.transform;
            leaf.SetActive(!opened);
            door.startOpen = opened;
            door.indicator = Box(root, "Status", opened ? "Green" : "Red",
                0, 3.1f, 0, 1.5f, 0.13f, 0.53f);
            door.locked = Paint["Red"];
            door.unlocked = Paint["Green"];
            GameObject guard = Child(root, "Clearance", Vector3.up * 1.45f);
            guard.layer = 2;
            door.safetyZone = Solid(guard, new Vector3(2.38f, 2.9f, 0.76f));
            door.safetyZone.isTrigger = true;
            Save(root);
        }

        private static void Deck(string name, Vector3 offset)
        {
            GameObject root = new GameObject(name);
            Solid(root, new Vector3(2.6f, 0.2f, 2.6f), Vector3.down * 0.1f);
            Body(root, true);
            root.AddComponent<SlideDeck>().localOffset = offset;
            Box(root, "Tray", "Steel", 0, -0.11f, 0, 2.6f, 0.18f, 2.6f);
            Box(root, "Pad", "Slate", 0, -0.01f, 0, 2.4f, 0.02f, 2.4f);
            for (int s = -1; s <= 1; s += 2)
            {
                Box(root, "Stripe " + s, "Brass", s * 1.25f, -0.01f, 0, 0.1f, 0.02f, 2.6f);
                Box(root, "Strip " + s, "Beam", 0, -0.01f, s * 1.25f, 2.4f, 0.02f, 0.1f);
                Box(root, "Direction " + s, "Mint", s * 0.19f, 0.001f, 0, 0.47f, 0.002f, 0.1f)
                    .transform.localRotation = Quaternion.Euler(0, s * 32f, 0);
            }
            Save(root);
        }

        private static void Cube()
        {
            GameObject root = new GameObject("LoadCube");
            Solid(root, Vector3.one * 0.8f);
            Body(root, false, 12f);
            GameObject shell = Child(root, "Shell", Vector3.zero);
            root.AddComponent<LoadCube>().shell = shell.transform;
            Box(shell, "Core", "Brass", 0, 0, 0, 0.74f, 0.74f, 0.74f);
            for (int s = -1; s <= 1; s += 2)
            {
                Box(shell, "Band " + s, "Slate", s * 0.25f, 0, 0, 0.09f, 0.8f, 0.8f);
                Box(shell, "Grip " + s, "Rubber", 0, 0, s * 0.373f, 0.31f, 0.18f, 0.02f);
                Box(shell, "Label " + s, "Ivory", 0, 0, s * 0.387f, 0.21f, 0.037f, 0.01f);
                Box(shell, "Side " + s, "Slate", s * 0.382f, 0, 0, 0.025f, 0.09f, 0.66f);
            }
            Save(root);
        }

        private static void Plate()
        {
            GameObject root = new GameObject("Plate");
            root.layer = 2;
            Solid(root, new Vector3(1.5f, 0.17f, 1.5f), Vector3.up * 0.105f).isTrigger = true;
            GameObject basePlate = Child(root, "Plinth", Vector3.zero);
            Solid(basePlate, new Vector3(1.84f, 0.055f, 1.84f), Vector3.up * 0.0275f);
            Box(basePlate, "Base", "Rubber", 0, 0.0275f, 0, 1.84f, 0.055f, 1.84f);
            GameObject cap = Child(root, "Cap", Vector3.up * 0.087f);
            Box(cap, "Top", "Mint", 0, 0, 0, 1.5f, 0.07f, 1.5f);
            for (int s = -1; s <= 1; s += 2)
                Box(cap, "Tick " + s, "Slate", s * 0.44f, 0.036f, 0, 0.065f, 0.002f, 1.18f);
            PressurePlate plate = root.AddComponent<PressurePlate>();
            plate.cap = cap.transform;
            plate.idle = Paint["Ivory"];
            plate.held = Paint["Green"];
            plate.lamp = Box(basePlate, "Status", "Ivory", 0, 0.056f, -0.83f, 1.4f, 0.014f, 0.055f);
            Save(root);
        }

        private static void Field()
        {
            GameObject root = new GameObject("ResetField");
            root.layer = 2;
            Solid(root, new Vector3(3f, 3.25f, 0.32f), Vector3.up * 1.625f).isTrigger = true;
            root.AddComponent<ResetField>();
            Box(root, "Film", "Curtain", 0, 1.625f, 0, 3f, 3.25f, 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                GameObject post = Child(root, "Emitter " + s, new Vector3(s * 1.58f, 1.625f, 0));
                Solid(post, new Vector3(0.16f, 3.25f, 0.29f));
                Box(post, "Post", "Slate", 0, 0, 0, 0.16f, 3.25f, 0.29f);
                Box(post, "Spine", "Beam", 0, 0, 0, 0.065f, 3.23f, 0.3f);
            }
            for (int i = 0; i < 12; i++)
                Box(root, "Line " + i, "Beam", 0, 0.17f + i * 0.265f, 0, 3f, 0.009f, 0.03f);
            Save(root);
        }

        private static void Player()
        {
            GameObject root = new GameObject("Player");
            root.tag = "Player";
            CapsuleCollider capsule = root.AddComponent<CapsuleCollider>();
            capsule.height = 1.8f;
            capsule.radius = 0.32f;
            Body(root, false, 75f);
            GameObject eye = Child(root, "Eye", Vector3.up * 0.7f);
            eye.tag = "MainCamera";
            eye.transform.localRotation = Quaternion.Euler(20f, 0, 0);
            Camera camera = eye.AddComponent<Camera>();
            camera.nearClipPlane = 0.04f;
            camera.fieldOfView = 70f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.12f, 0.205f, 0.25f);
            eye.AddComponent<AudioListener>();
            AudioSource speaker = root.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            speaker.spatialBlend = 0f;
            Carrier carrier = root.AddComponent<Carrier>();
            carrier.eye = eye.transform;
            PortalPair gates = root.AddComponent<PortalPair>();
            gates.blueFrame = Asset("BlueGate");
            gates.orangeFrame = Asset("OrangeGate");
            gates.declineFlash = Asset("Miss");
            carrier.portals = gates;
            root.AddComponent<BenchPilot>();
            Save(root);
        }
    }
}
