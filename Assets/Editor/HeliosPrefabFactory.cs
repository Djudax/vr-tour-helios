using System.IO;
using Helios.Audio;
using Helios.Interaction;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using static Helios.EditorTools.HeliosAssetFactory;

namespace Helios.EditorTools
{
    /// <summary>
    /// Створює 3D-моделі станції як префаби (Assets/Prefabs). Pivot кожної моделі — в її основі.
    /// </summary>
    public static class HeliosPrefabFactory
    {
        private const string PrefabsPath = "Assets/Prefabs";

        public static GameObject Load(string name) =>
            AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsPath}/{name}.prefab");

        public static void CreateAll()
        {
            Directory.CreateDirectory(PrefabsPath);

            Save(CommandConsole());
            Save(PilotChair());
            Save(OxygenGenerator());
            Save(EmergencyBeacon());
            Save(HologramProjector());
            Save(SleepCapsule());
            Save(MessTable());
            Save(StorageLocker());
            Save(ChargingDock());
            Save(EnergyCell());
            Save(OxygenCanister());
            Save(RepairWrench());
            Save(CeilingLamp());

            AssetDatabase.SaveAssets();
        }

        private static void Save(GameObject root)
        {
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsPath}/{root.name}.prefab");
            Object.DestroyImmediate(root);
        }

        // ---------- Статичні моделі ----------

        private static GameObject CommandConsole()
        {
            var root = new GameObject("CommandConsole");
            Part(PrimitiveType.Cube, root, "Base", new Vector3(0, 0.45f, 0), new Vector3(1.6f, 0.9f, 0.6f), "Metal_Dark");
            GameObject desk = Part(PrimitiveType.Cube, root, "Desk", new Vector3(0, 0.95f, 0.05f), new Vector3(1.7f, 0.08f, 0.75f), "Metal_Brushed");
            desk.transform.localRotation = Quaternion.Euler(-15f, 0, 0);
            GameObject screen = Part(PrimitiveType.Cube, root, "Screen", new Vector3(0, 1.35f, 0.32f), new Vector3(1.4f, 0.6f, 0.04f), "Screen_Blue");
            screen.transform.localRotation = Quaternion.Euler(-10f, 0, 0);
            for (int i = 0; i < 5; i++)
            {
                Part(PrimitiveType.Cube, root, $"Key_{i}", new Vector3(-0.5f + i * 0.25f, 1.0f, -0.1f), new Vector3(0.15f, 0.03f, 0.1f),
                    i % 2 == 0 ? "Emissive_Cyan" : "Emissive_Orange");
            }
            return root;
        }

        private static GameObject PilotChair()
        {
            var root = new GameObject("PilotChair");
            Part(PrimitiveType.Cylinder, root, "Stand", new Vector3(0, 0.22f, 0), new Vector3(0.12f, 0.22f, 0.12f), "Metal_Brushed");
            Part(PrimitiveType.Cylinder, root, "Foot", new Vector3(0, 0.02f, 0), new Vector3(0.55f, 0.02f, 0.55f), "Metal_Dark");
            Part(PrimitiveType.Cube, root, "Seat", new Vector3(0, 0.48f, 0), new Vector3(0.55f, 0.1f, 0.55f), "Fabric_Seat");
            Part(PrimitiveType.Cube, root, "Back", new Vector3(0, 0.85f, -0.24f), new Vector3(0.55f, 0.7f, 0.08f), "Fabric_Seat");
            Part(PrimitiveType.Cube, root, "ArmL", new Vector3(-0.3f, 0.62f, 0), new Vector3(0.06f, 0.06f, 0.45f), "Metal_Brushed");
            Part(PrimitiveType.Cube, root, "ArmR", new Vector3(0.3f, 0.62f, 0), new Vector3(0.06f, 0.06f, 0.45f), "Metal_Brushed");
            return root;
        }

        private static GameObject OxygenGenerator()
        {
            var root = new GameObject("OxygenGenerator");
            Part(PrimitiveType.Cube, root, "Platform", new Vector3(0, 0.08f, 0), new Vector3(1.4f, 0.16f, 0.8f), "Metal_Dark");
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -0.35f : 0.35f;
                Part(PrimitiveType.Cylinder, root, $"Tank_{i}", new Vector3(x, 0.86f, 0), new Vector3(0.6f, 0.7f, 0.6f), "Paint_Yellow");
                Part(PrimitiveType.Cylinder, root, $"BandLow_{i}", new Vector3(x, 0.55f, 0), new Vector3(0.63f, 0.05f, 0.63f), "Metal_Brushed");
                Part(PrimitiveType.Cylinder, root, $"BandHigh_{i}", new Vector3(x, 1.2f, 0), new Vector3(0.63f, 0.05f, 0.63f), "Metal_Brushed");
            }
            GameObject indicator = Part(PrimitiveType.Cube, root, "StatusIndicator", new Vector3(0, 1.62f, 0), new Vector3(0.5f, 0.12f, 0.2f), "Paint_White");
            indicator.GetComponent<Renderer>().sharedMaterial = Mat("Paint_White");
            return root;
        }

        private static GameObject EmergencyBeacon()
        {
            var root = new GameObject("EmergencyBeacon");
            Part(PrimitiveType.Cube, root, "Housing", new Vector3(0, 0.2f, 0), new Vector3(0.35f, 0.4f, 0.12f), "Metal_Dark");
            Part(PrimitiveType.Sphere, root, "Lamp", new Vector3(0, 0.46f, 0), new Vector3(0.16f, 0.16f, 0.16f), "Lamp_RedOff");
            return root;
        }

        private static GameObject HologramProjector()
        {
            var root = new GameObject("HologramProjector");
            Part(PrimitiveType.Cylinder, root, "Pedestal", new Vector3(0, 0.45f, 0), new Vector3(0.7f, 0.45f, 0.7f), "Metal_Dark");
            Part(PrimitiveType.Cylinder, root, "EmitterRing", new Vector3(0, 0.91f, 0), new Vector3(0.75f, 0.02f, 0.75f), "Emissive_Cyan");
            Part(PrimitiveType.Sphere, root, "HoloPlanet", new Vector3(0, 1.35f, 0), new Vector3(0.5f, 0.5f, 0.5f), "Hologram_Glass");
            return root;
        }

        private static GameObject SleepCapsule()
        {
            var root = new GameObject("SleepCapsule");
            Part(PrimitiveType.Cube, root, "Bed", new Vector3(0, 0.25f, 0), new Vector3(0.9f, 0.5f, 2.1f), "Paint_White");
            GameObject shell = Part(PrimitiveType.Capsule, root, "Canopy", new Vector3(0, 0.65f, 0), new Vector3(0.85f, 1.0f, 0.5f), "Glass_Window");
            shell.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            Part(PrimitiveType.Cube, root, "Mattress", new Vector3(0, 0.53f, 0), new Vector3(0.8f, 0.06f, 1.9f), "Fabric_Seat");
            Part(PrimitiveType.Cube, root, "StatusStrip", new Vector3(0.46f, 0.35f, 0), new Vector3(0.02f, 0.05f, 1.6f), "Emissive_Cyan");
            return root;
        }

        private static GameObject MessTable()
        {
            var root = new GameObject("MessTable");
            Part(PrimitiveType.Cylinder, root, "Top", new Vector3(0, 0.75f, 0), new Vector3(1.2f, 0.03f, 1.2f), "Metal_Brushed");
            Part(PrimitiveType.Cylinder, root, "Leg", new Vector3(0, 0.37f, 0), new Vector3(0.12f, 0.37f, 0.12f), "Metal_Dark");
            Part(PrimitiveType.Cylinder, root, "Foot", new Vector3(0, 0.02f, 0), new Vector3(0.6f, 0.02f, 0.6f), "Metal_Dark");
            return root;
        }

        private static GameObject StorageLocker()
        {
            var root = new GameObject("StorageLocker");
            Part(PrimitiveType.Cube, root, "Body", new Vector3(0, 0.95f, 0), new Vector3(0.9f, 1.9f, 0.5f), "Hull_NormalMap");
            Part(PrimitiveType.Cube, root, "Divider", new Vector3(0, 0.95f, -0.26f), new Vector3(0.02f, 1.8f, 0.02f), "Metal_Dark");
            Part(PrimitiveType.Cube, root, "HandleL", new Vector3(-0.08f, 1.0f, -0.27f), new Vector3(0.03f, 0.25f, 0.03f), "Metal_Brushed");
            Part(PrimitiveType.Cube, root, "HandleR", new Vector3(0.08f, 1.0f, -0.27f), new Vector3(0.03f, 0.25f, 0.03f), "Metal_Brushed");
            return root;
        }

        private static GameObject ChargingDock()
        {
            var root = new GameObject("ChargingDock");
            Part(PrimitiveType.Cube, root, "Body", new Vector3(0, 0.45f, 0), new Vector3(0.5f, 0.9f, 0.5f), "Metal_Dark");
            Part(PrimitiveType.Cylinder, root, "Slot", new Vector3(0, 0.91f, 0), new Vector3(0.22f, 0.02f, 0.22f), "Emissive_Green");
            var socket = new GameObject("SocketAttach");
            socket.transform.SetParent(root.transform, false);
            socket.transform.localPosition = new Vector3(0, 1.05f, 0);
            return root;
        }

        private static GameObject CeilingLamp()
        {
            var root = new GameObject("CeilingLamp");
            Part(PrimitiveType.Cube, root, "Frame", new Vector3(0, -0.03f, 0), new Vector3(1.2f, 0.06f, 0.3f), "Metal_Dark");
            Part(PrimitiveType.Cube, root, "Diffuser", new Vector3(0, -0.065f, 0), new Vector3(1.1f, 0.01f, 0.22f), "Emissive_Orange");
            return root;
        }

        // ---------- Предмети, які можна взяти ----------

        private static GameObject EnergyCell()
        {
            var root = new GameObject("EnergyCell");
            Part(PrimitiveType.Cylinder, root, "Body", new Vector3(0, 0.12f, 0), new Vector3(0.1f, 0.12f, 0.1f), "Metal_Dark", false);
            Part(PrimitiveType.Cylinder, root, "Band", new Vector3(0, 0.12f, 0), new Vector3(0.105f, 0.025f, 0.105f), "Emissive_Green", false);
            Part(PrimitiveType.Cylinder, root, "Cap", new Vector3(0, 0.25f, 0), new Vector3(0.06f, 0.015f, 0.06f), "Metal_Brushed", false);
            MakeGrabbable(root, new Vector3(0, 0.12f, 0), new Vector3(0.1f, 0.26f, 0.1f), 1.2f, SocketItemType.EnergyCell);
            return root;
        }

        private static GameObject OxygenCanister()
        {
            var root = new GameObject("OxygenCanister");
            Part(PrimitiveType.Capsule, root, "Body", new Vector3(0, 0.22f, 0), new Vector3(0.14f, 0.22f, 0.14f), "Paint_White", false);
            Part(PrimitiveType.Cylinder, root, "Band", new Vector3(0, 0.3f, 0), new Vector3(0.145f, 0.03f, 0.145f), "Paint_Red", false);
            Part(PrimitiveType.Cylinder, root, "Valve", new Vector3(0, 0.46f, 0), new Vector3(0.04f, 0.03f, 0.04f), "Metal_Brushed", false);
            MakeGrabbable(root, new Vector3(0, 0.24f, 0), new Vector3(0.14f, 0.48f, 0.14f), 2f, SocketItemType.OxygenTank);
            return root;
        }

        private static GameObject RepairWrench()
        {
            var root = new GameObject("RepairWrench");
            Part(PrimitiveType.Cube, root, "Handle", new Vector3(0, 0.015f, 0), new Vector3(0.04f, 0.03f, 0.28f), "Metal_Brushed", false);
            Part(PrimitiveType.Cube, root, "JawA", new Vector3(-0.03f, 0.015f, 0.16f), new Vector3(0.02f, 0.03f, 0.06f), "Metal_Brushed", false);
            Part(PrimitiveType.Cube, root, "JawB", new Vector3(0.03f, 0.015f, 0.16f), new Vector3(0.02f, 0.03f, 0.06f), "Metal_Brushed", false);
            Part(PrimitiveType.Cube, root, "Grip", new Vector3(0, 0.016f, -0.08f), new Vector3(0.045f, 0.032f, 0.12f), "Paint_Red", false);
            MakeGrabbable(root, new Vector3(0, 0.015f, 0.02f), new Vector3(0.09f, 0.035f, 0.34f), 0.6f, SocketItemType.Tool);
            return root;
        }

        private static void MakeGrabbable(GameObject root, Vector3 colliderCenter, Vector3 colliderSize, float mass, SocketItemType type)
        {
            var box = root.AddComponent<BoxCollider>();
            box.center = colliderCenter;
            box.size = colliderSize;

            var body = root.AddComponent<Rigidbody>();
            body.mass = mass;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            var grab = root.AddComponent<XRGrabInteractable>();
            grab.throwOnDetach = true;
            grab.useDynamicAttach = true;

            var source = root.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Logarithmic;
            source.minDistance = 0.5f;
            source.maxDistance = 10f;

            var grabAudio = root.AddComponent<GrabbableAudio>();
            HeliosSceneBuilder.SetField(grabAudio, "grabClip", Clip("Grab_Click"));
            HeliosSceneBuilder.SetField(grabAudio, "impactClip", Clip("Impact_Thud"));

            var item = root.AddComponent<SocketItem>();
            HeliosSceneBuilder.SetEnum(item, "itemType", (int)type);
        }

        // ---------- Допоміжне ----------

        public static GameObject Part(PrimitiveType type, GameObject parent, string name, Vector3 position, Vector3 scale,
            string material, bool keepCollider = true)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent.transform, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = Mat(material);
            if (!keepCollider) Object.DestroyImmediate(part.GetComponent<Collider>());
            return part;
        }
    }
}
