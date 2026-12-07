using System.Collections.Generic;
using System.Linq;
using Helios.Core;
using Helios.Interaction;
using Helios.UI;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;
using UnityEngine.XR.Interaction.Toolkit.UI;
using static Helios.EditorTools.HeliosAssetFactory;
using static Helios.EditorTools.HeliosPrefabFactory;

namespace Helios.EditorTools
{
    /// <summary>
    /// Збирає сцену туру «Орбітальна станція Геліос»:
    /// командний модуль → перехідний шлюз → житловий модуль (1 unit = 1 м).
    /// </summary>
    public static class HeliosSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/HeliosStation.unity";

        private const float WallThickness = 0.2f;
        private const float DoorWidth = 1.4f;
        private const float DoorHeight = 2.2f;

        private static Transform stationRoot, spaceRoot, lightingRoot, xrRoot, interactiveRoot, navigationRoot, audioRoot, uiRoot;
        private static Font uiFont;

        [MenuItem("Helios/1. Створити ресурси (матеріали, звуки, префаби)", priority = 1)]
        public static void CreateAssets()
        {
            HeliosAssetFactory.CreateAll();
            HeliosPrefabFactory.CreateAll();
            Debug.Log("[Helios] Ресурси створено.");
        }

        [MenuItem("Helios/2. Зібрати сцену станції", priority = 2)]
        public static void BuildScene()
        {
            if (Load("CommandConsole") == null) CreateAssets();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            stationRoot = Root("Станція_Геліос");
            spaceRoot = Root("Космос");
            lightingRoot = Root("Освітлення");
            xrRoot = Root("XR");
            interactiveRoot = Root("Інтерактивні_об'єкти");
            navigationRoot = Root("Навігація");
            audioRoot = Root("Звук");
            uiRoot = Root("Інтерфейс_UI");

            BuildCommandModule();
            BuildAirlock();
            BuildLivingModule();
            BuildSpace();
            BuildLighting();
            BuildInteractables();
            BuildNavigation();
            BuildAudio();
            Transform head = BuildXRRig(out GameObject[] locomotion);
            BuildUserInterface(head, locomotion);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("[Helios] Сцену зібрано: " + ScenePath);
        }

        // ==================== Приміщення ====================

        private static void BuildCommandModule()
        {
            Transform room = Group(stationRoot, "Командний_модуль");
            // x: -5..5, z: 0..10, стеля 3 м
            Floor(room, new Vector3(0, 0, 5), new Vector2(10, 10), 3f);
            Wall(room, "Стіна_Південь", new Vector3(0, 1.5f, -0.1f), new Vector3(10.4f, 3f, WallThickness));
            Wall(room, "Стіна_Захід", new Vector3(-5.1f, 1.5f, 5), new Vector3(WallThickness, 3f, 10));
            WallWithWindow(room, "Стіна_Схід", 5.1f, 0f, 10f, 3f);
            WallWithDoor(room, "Стіна_Північ", 10.1f, -5.2f, 5.2f, 3f);

            Place("CommandConsole", room, new Vector3(0, 0, 1.2f), 180f, true);
            Place("PilotChair", room, new Vector3(-0.6f, 0, 2.3f), 180f, true);
            Place("PilotChair", room, new Vector3(0.6f, 0, 2.3f), 180f, true);
            Place("StorageLocker", room, new Vector3(-4.6f, 0, 8.5f), 90f, true);
            Place("StorageLocker", room, new Vector3(-4.6f, 0, 7.5f), 90f, true);
            Place("ChargingDock", room, new Vector3(-4.4f, 0, 3.5f), 90f, true);
        }

        private static void BuildAirlock()
        {
            Transform room = Group(stationRoot, "Перехідний_шлюз");
            // x: -1..1, z: 10..14, стеля 2.5 м — темна зона
            Floor(room, new Vector3(0, 0, 12), new Vector2(2, 4), 2.5f);
            Wall(room, "Стіна_Захід", new Vector3(-1.1f, 1.25f, 12), new Vector3(WallThickness, 2.5f, 4));
            Wall(room, "Стіна_Схід", new Vector3(1.1f, 1.25f, 12), new Vector3(WallThickness, 2.5f, 4));
            for (int i = 0; i < 3; i++)
            {
                Wall(room, $"Ребро_{i}", new Vector3(0, 2.4f, 10.8f + i * 1.2f), new Vector3(2.2f, 0.2f, 0.15f), "Metal_Dark");
            }
        }

        private static void BuildLivingModule()
        {
            Transform room = Group(stationRoot, "Житловий_модуль");
            // x: -4..4, z: 14..22, стеля 3 м
            Floor(room, new Vector3(0, 0, 18), new Vector2(8, 8), 3f);
            WallWithDoor(room, "Стіна_Південь", 13.9f, -4.2f, 4.2f, 3f);
            Wall(room, "Стіна_Північ", new Vector3(0, 1.5f, 22.1f), new Vector3(8.4f, 3f, WallThickness));
            Wall(room, "Стіна_Захід", new Vector3(-4.1f, 1.5f, 18), new Vector3(WallThickness, 3f, 8));
            Wall(room, "Стіна_Схід", new Vector3(4.1f, 1.5f, 18), new Vector3(WallThickness, 3f, 8));

            Place("SleepCapsule", room, new Vector3(-3.2f, 0, 20.4f), 0f, true);
            Place("SleepCapsule", room, new Vector3(-2.0f, 0, 20.4f), 0f, true);
            Place("SleepCapsule", room, new Vector3(-0.8f, 0, 20.4f), 0f, true);
            Place("MessTable", room, new Vector3(2.2f, 0, 17.5f), 0f, true);
            Place("PilotChair", room, new Vector3(2.2f, 0, 16.5f), 0f, true);
            Place("PilotChair", room, new Vector3(2.2f, 0, 18.5f), 180f, true);
            Place("StorageLocker", room, new Vector3(3.6f, 0, 21.3f), 180f, true);
        }

        private static void Floor(Transform room, Vector3 center, Vector2 size, float ceilingHeight)
        {
            Wall(room, "Підлога", center + Vector3.down * 0.05f, new Vector3(size.x, 0.1f, size.y), "Floor_Glossy");
            Wall(room, "Стеля", center + Vector3.up * (ceilingHeight + 0.05f), new Vector3(size.x, 0.1f, size.y), "Hull_Matte");
        }

        private static void WallWithDoor(Transform room, string name, float z, float xMin, float xMax, float height)
        {
            float half = DoorWidth / 2f;
            float leftWidth = -half - xMin;
            float rightWidth = xMax - half;
            Wall(room, name + "_L", new Vector3(xMin + leftWidth / 2f, height / 2f, z), new Vector3(leftWidth, height, WallThickness), "Hull_NormalMap");
            Wall(room, name + "_R", new Vector3(half + rightWidth / 2f, height / 2f, z), new Vector3(rightWidth, height, WallThickness), "Hull_NormalMap");
            Wall(room, name + "_Перемичка", new Vector3(0, (DoorHeight + height) / 2f, z), new Vector3(DoorWidth, height - DoorHeight, WallThickness), "Hull_NormalMap");
            Wall(room, name + "_Рамка", new Vector3(0, DoorHeight + 0.03f, z), new Vector3(DoorWidth, 0.06f, WallThickness + 0.04f), "Emissive_Cyan");
        }

        private static void WallWithWindow(Transform room, string name, float x, float zMin, float zMax, float height)
        {
            const float windowZMin = 3f, windowZMax = 7f, windowYMin = 0.9f, windowYMax = 2.4f;
            Wall(room, name + "_A", new Vector3(x, height / 2f, (zMin + windowZMin) / 2f), new Vector3(WallThickness, height, windowZMin - zMin), "Hull_NormalMap");
            Wall(room, name + "_B", new Vector3(x, height / 2f, (windowZMax + zMax) / 2f), new Vector3(WallThickness, height, zMax - windowZMax), "Hull_NormalMap");
            Wall(room, name + "_Низ", new Vector3(x, windowYMin / 2f, 5f), new Vector3(WallThickness, windowYMin, windowZMax - windowZMin), "Hull_NormalMap");
            Wall(room, name + "_Верх", new Vector3(x, (windowYMax + height) / 2f, 5f), new Vector3(WallThickness, height - windowYMax, windowZMax - windowZMin), "Hull_NormalMap");
            GameObject glass = Wall(room, "Ілюмінатор", new Vector3(x, (windowYMin + windowYMax) / 2f, 5f),
                new Vector3(0.04f, windowYMax - windowYMin, windowZMax - windowZMin), "Glass_Window");
            GameObjectUtility.SetStaticEditorFlags(glass, StaticEditorFlags.BatchingStatic);
        }

        private static GameObject Wall(Transform parent, string name, Vector3 position, Vector3 size, string material = "Hull_Matte")
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = position;
            wall.transform.localScale = size;
            wall.GetComponent<Renderer>().sharedMaterial = Mat(material);
            MarkStatic(wall);
            return wall;
        }

        // ==================== Космос ====================

        private static void BuildSpace()
        {
            GameObject planet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            planet.name = "Планета_Кеплер";
            planet.transform.SetParent(spaceRoot, false);
            planet.transform.localPosition = new Vector3(60, -10, 5);
            planet.transform.localScale = Vector3.one * 60f;
            planet.GetComponent<Renderer>().sharedMaterial = Mat("Planet_Kepler");
            planet.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            Object.DestroyImmediate(planet.GetComponent<Collider>());
            planet.AddComponent<SlowRotator>();

            RenderSettings.skybox = null;
        }

        // ==================== Освітлення ====================

        private static void BuildLighting()
        {
            // Сонце: Mixed — запечене непряме світло + динамічні тіні для предметів
            Light sun = NewLight("Сонце_Directional", LightType.Directional, lightingRoot, new Vector3(0, 10, 0), new Color(1f, 0.95f, 0.85f), 1.1f);
            sun.transform.rotation = Quaternion.Euler(35f, -70f, 0);
            sun.lightmapBakeType = LightmapBakeType.Mixed;
            sun.shadows = LightShadows.Soft;

            // Environment Lighting — немає повністю чорних зон
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.32f, 0.36f, 0.45f);
            RenderSettings.ambientEquatorColor = new Color(0.2f, 0.22f, 0.26f);
            RenderSettings.ambientGroundColor = new Color(0.1f, 0.1f, 0.12f);

            // Point Lights
            Light commandFill = NewLight("Point_Командний_Загальне", LightType.Point, lightingRoot, new Vector3(0, 2.7f, 5), new Color(1f, 0.92f, 0.8f), 2.2f, 9f);
            commandFill.lightmapBakeType = LightmapBakeType.Baked;
            Light airlock = NewLight("Point_Шлюз_Тьмяне", LightType.Point, lightingRoot, new Vector3(0, 2.2f, 12), new Color(0.3f, 0.6f, 1f), 0.4f, 3f);
            airlock.lightmapBakeType = LightmapBakeType.Baked;
            Light living = NewLight("Point_Житловий_Тепле", LightType.Point, lightingRoot, new Vector3(0, 2.7f, 18), new Color(1f, 0.8f, 0.6f), 1.8f, 8f);
            living.lightmapBakeType = LightmapBakeType.Baked;

            // Spot Lights
            Light consoleSpot = NewLight("Spot_Пульт", LightType.Spot, lightingRoot, new Vector3(0, 2.9f, 1.8f), new Color(0.7f, 0.9f, 1f), 3f, 6f);
            consoleSpot.transform.rotation = Quaternion.Euler(80f, 180f, 0);
            consoleSpot.spotAngle = 60f;
            consoleSpot.lightmapBakeType = LightmapBakeType.Baked;
            Light capsuleSpot = NewLight("Spot_Капсули_сну", LightType.Spot, lightingRoot, new Vector3(-2f, 2.9f, 19.8f), new Color(0.6f, 0.8f, 1f), 2.5f, 5f);
            capsuleSpot.transform.rotation = Quaternion.Euler(90f, 0, 0);
            capsuleSpot.spotAngle = 75f;
            capsuleSpot.lightmapBakeType = LightmapBakeType.Baked;

            // Декоративні світильники
            Place("CeilingLamp", stationRoot, new Vector3(0, 3f, 5), 0f, true);
            Place("CeilingLamp", stationRoot, new Vector3(0, 3f, 18), 0f, true);

            // Light Probe Group у кожному приміщенні
            ProbeGroup("LightProbes_Командний", new Vector3(-4.5f, 0, 0.5f), new Vector3(4.5f, 0, 9.5f), 4, 4);
            ProbeGroup("LightProbes_Шлюз", new Vector3(-0.8f, 0, 10.2f), new Vector3(0.8f, 0, 13.8f), 2, 3);
            ProbeGroup("LightProbes_Житловий", new Vector3(-3.5f, 0, 14.5f), new Vector3(3.5f, 0, 21.5f), 4, 4);

            Lightmapping.lightingSettings = HeliosProjectSetup.GetOrCreateLightingSettings();
        }

        private static Light NewLight(string name, LightType type, Transform parent, Vector3 position, Color color, float intensity, float range = 10f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var light = go.AddComponent<Light>();
            light.type = type;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = type == LightType.Directional ? LightShadows.Soft : LightShadows.None;
            return light;
        }

        private static void ProbeGroup(string name, Vector3 min, Vector3 max, int countX, int countZ)
        {
            var go = new GameObject(name);
            go.transform.SetParent(lightingRoot, false);
            var group = go.AddComponent<LightProbeGroup>();
            var positions = new List<Vector3>();
            foreach (float y in new[] { 0.3f, 1.2f, 2.2f })
            for (int ix = 0; ix < countX; ix++)
            for (int iz = 0; iz < countZ; iz++)
            {
                float x = Mathf.Lerp(min.x, max.x, countX == 1 ? 0.5f : ix / (float)(countX - 1));
                float z = Mathf.Lerp(min.z, max.z, countZ == 1 ? 0.5f : iz / (float)(countZ - 1));
                positions.Add(new Vector3(x, y, z));
            }
            group.probePositions = positions.ToArray();
        }

        // ==================== Взаємодія ====================

        private static void BuildInteractables()
        {
            // --- 3 предмети, які можна взяти ---
            Place("EnergyCell", interactiveRoot, new Vector3(-0.4f, 1.02f, 0.95f), 0f, false).name = "Енергоелемент_1";
            Place("EnergyCell", interactiveRoot, new Vector3(2.2f, 0.78f, 17.3f), 0f, false).name = "Енергоелемент_2";
            Place("OxygenCanister", interactiveRoot, new Vector3(2.5f, 0.78f, 17.8f), 0f, false).name = "Балон_кисню";
            Place("RepairWrench", interactiveRoot, new Vector3(0.4f, 1.02f, 0.95f), 30f, false).name = "Ремонтний_ключ";

            // --- Сокет із фільтром: зарядний док приймає тільки енергоелементи ---
            GameObject dock = GameObject.Find("Станція_Геліос/Командний_модуль/ChargingDock");
            Transform attach = dock.transform.Find("SocketAttach");
            var socketGo = new GameObject("Сокет_Зарядний_док");
            socketGo.transform.SetParent(interactiveRoot, false);
            socketGo.transform.position = attach.position;
            var trigger = socketGo.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.15f;
            var socket = socketGo.AddComponent<FilteredSocketInteractor>();
            socket.attachTransform = attach;
            socket.showInteractableHoverMeshes = true;
            Light socketLight = NewLight("Індикатор_доку", LightType.Point, socketGo.transform, attach.position + Vector3.up * 0.2f, Color.red, 0.8f, 1.5f);
            socketLight.lightmapBakeType = LightmapBakeType.Realtime;
            SetField(socket, "statusLight", socketLight);
            SetField(socket, "insertAudio", AddSpatialSource(socketGo, Clip("Socket_Charge"), false, false, 1f, 8f));

            // --- 3 об'єкти, що реагують на промінь ---
            // 1) Аварійний маяк: вмикає світло + сирена
            GameObject beacon = Place("EmergencyBeacon", interactiveRoot, new Vector3(-4.95f, 1.6f, 6.5f), 90f, false);
            beacon.name = "Аварійний_маяк";
            Light beaconLight = NewLight("Point_Маяк_Червоний", LightType.Point, beacon.transform, beacon.transform.position + new Vector3(0.4f, 0.45f, 0), new Color(1f, 0.1f, 0.05f), 2.5f, 5f);
            beaconLight.lightmapBakeType = LightmapBakeType.Realtime;
            beaconLight.enabled = false;
            var beaconScript = beacon.AddComponent<LightSwitchActivatable>();
            Renderer lamp = beacon.transform.Find("Lamp").GetComponent<Renderer>();
            SetField(beaconScript, "targetLight", beaconLight);
            SetField(beaconScript, "lampRenderer", lamp);
            SetField(beaconScript, "lampOnMaterial", Mat("Lamp_RedOn"));
            SetField(beaconScript, "lampOffMaterial", Mat("Lamp_RedOff"));
            SetField(beaconScript, "highlightRenderer", lamp);
            SetField(beaconScript, "activationAudio", AddSpatialSource(beacon, Clip("Beacon_Alarm"), false, false, 1f, 15f));
            Label(beacon.transform, "АВАРІЙНИЙ МАЯК\n(промінь)", new Vector3(0, 0.8f, 0), 0.0025f);

            // 2) Генератор кисню: змінює колір індикатора режиму
            GameObject generator = Place("OxygenGenerator", interactiveRoot, new Vector3(3.8f, 0, 8.6f), -90f, false);
            generator.name = "Генератор_кисню";
            MarkStatic(generator);
            var generatorScript = generator.AddComponent<ColorCycleActivatable>();
            Renderer indicator = generator.transform.Find("StatusIndicator").GetComponent<Renderer>();
            SetField(generatorScript, "indicatorRenderer", indicator);
            SetField(generatorScript, "highlightRenderer", indicator);
            SetField(generatorScript, "activationAudio", AddSpatialSource(generator, Clip("Activate_Beep"), false, false, 1f, 10f));
            Label(generator.transform, "ГЕНЕРАТОР КИСНЮ\n(промінь)", new Vector3(0, 2.0f, 0), 0.003f);

            // 3) Голограма планети: запускає анімацію обертання
            GameObject hologram = Place("HologramProjector", interactiveRoot, new Vector3(-2.5f, 0, 5.5f), 0f, false);
            hologram.name = "Голограма_планети";
            Transform holoPlanet = hologram.transform.Find("HoloPlanet");
            var spin = hologram.AddComponent<SpinAnimationActivatable>();
            SetField(spin, "rotatingPart", holoPlanet);
            SetField(spin, "highlightRenderer", holoPlanet.GetComponent<Renderer>());
            SetField(spin, "activationAudio", AddSpatialSource(hologram, Clip("Activate_Beep"), false, false, 1f, 10f));
            Label(hologram.transform, "ГОЛОГРАМА ПЛАНЕТИ\n(промінь)", new Vector3(0, 1.95f, 0), 0.003f);
        }


        // ==================== Навігація ====================

        private static void BuildNavigation()
        {
            int teleportLayer = InteractionLayerMask.GetMask("Teleport");
            if (teleportLayer == 0)
            {
                Debug.LogWarning("[Helios] Interaction Layer 'Teleport' не знайдено. Імпортуйте Starter Assets з XR Interaction Toolkit.");
            }

            TeleportArea("Зона_Командний_центр", new Vector3(0, 0.01f, 5.5f), new Vector2(6f, 4.5f), teleportLayer);
            TeleportArea("Зона_Командний_склад", new Vector3(-3f, 0.01f, 8.3f), new Vector2(3f, 2.5f), teleportLayer);
            TeleportArea("Зона_Шлюз", new Vector3(0, 0.01f, 12f), new Vector2(1.6f, 3.4f), teleportLayer);
            TeleportArea("Зона_Житловий", new Vector3(0, 0.01f, 16.5f), new Vector2(6.5f, 3.5f), teleportLayer);
            TeleportAnchor("Якір_Пульт", new Vector3(0, 0.01f, 3.3f), 180f, teleportLayer);
            TeleportAnchor("Якір_Капсули", new Vector3(-2f, 0.01f, 18.6f), 0f, teleportLayer);
            TeleportAnchor("Якір_Ілюмінатор", new Vector3(3.8f, 0.01f, 5f), 90f, teleportLayer);
        }

        private static void TeleportArea(string name, Vector3 position, Vector2 size, int layer)
        {
            GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
            zone.name = name;
            zone.transform.SetParent(navigationRoot, false);
            zone.transform.position = position;
            zone.transform.localScale = new Vector3(size.x, 0.02f, size.y);
            zone.GetComponent<Renderer>().sharedMaterial = Mat("Teleport_Zone");
            zone.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            var area = zone.AddComponent<TeleportationArea>();
            area.interactionLayers = layer;
            area.matchOrientation = MatchOrientation.WorldSpaceUp;
        }

        private static void TeleportAnchor(string name, Vector3 position, float yaw, int layer)
        {
            GameObject anchor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            anchor.name = name;
            anchor.transform.SetParent(navigationRoot, false);
            anchor.transform.position = position;
            anchor.transform.rotation = Quaternion.Euler(0, yaw, 0);
            anchor.transform.localScale = new Vector3(0.9f, 0.01f, 0.9f);
            anchor.GetComponent<Renderer>().sharedMaterial = Mat("Teleport_Zone");
            Object.DestroyImmediate(anchor.GetComponent<CapsuleCollider>());
            var box = anchor.AddComponent<BoxCollider>();
            box.size = new Vector3(1f, 2f, 1f);
            var teleportAnchor = anchor.AddComponent<TeleportationAnchor>();
            teleportAnchor.interactionLayers = layer;
            teleportAnchor.matchOrientation = MatchOrientation.TargetUpAndForward;
        }

        // ==================== Звук ====================

        private static void BuildAudio()
        {
            // Фоновий амбієнт (2D, спільний для станції)
            var ambient = new GameObject("Амбієнт_станції");
            ambient.transform.SetParent(audioRoot, false);
            AudioSource ambientSource = ambient.AddComponent<AudioSource>();
            ambientSource.clip = Clip("Ambient_StationHum");
            ambientSource.loop = true;
            ambientSource.playOnAwake = true;
            ambientSource.spatialBlend = 0f;
            ambientSource.volume = 0.35f;

            // Точкові 3D-джерела у різних приміщеннях
            var generatorHum = new GameObject("3D_Гул_генератора");
            generatorHum.transform.SetParent(audioRoot, false);
            generatorHum.transform.position = new Vector3(3.8f, 1f, 8.6f);
            AddSpatialSource(generatorHum, Clip("Generator_Hum"), true, true, 1f, 8f).volume = 0.7f;

            var ventilation = new GameObject("3D_Вентиляція_житлового");
            ventilation.transform.SetParent(audioRoot, false);
            ventilation.transform.position = new Vector3(-3.5f, 2.6f, 21.5f);
            AddSpatialSource(ventilation, Clip("Ventilation_Loop"), true, true, 1.5f, 10f).volume = 0.6f;
        }

        private static AudioSource AddSpatialSource(GameObject target, AudioClip clip, bool loop, bool playOnAwake, float minDistance, float maxDistance)
        {
            AudioSource source = target.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = loop;
            source.playOnAwake = playOnAwake;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Logarithmic;
            source.minDistance = minDistance;
            source.maxDistance = maxDistance;
            source.dopplerLevel = 0f;
            return source;
        }

        // ==================== XR-риг ====================

        private static Transform BuildXRRig(out GameObject[] locomotionObjects)
        {
            string guid = AssetDatabase.FindAssets("XR Origin (XR Rig) t:Prefab").FirstOrDefault();
            if (guid == null)
            {
                throw new System.InvalidOperationException(
                    "[Helios] Не знайдено префаб 'XR Origin (XR Rig)'. Window → Package Manager → XR Interaction Toolkit → Samples → Import 'Starter Assets'.");
            }

            var rigPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            var rig = (GameObject)PrefabUtility.InstantiatePrefab(rigPrefab, xrRoot);
            rig.transform.position = new Vector3(0, 0, 6.5f);
            rig.transform.rotation = Quaternion.Euler(0, 180f, 0);

            XROrigin origin = rig.GetComponent<XROrigin>();
            origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Floor;
            Camera head = origin.Camera;

            // Лише один Audio Listener — на камері ригу
            foreach (AudioListener listener in Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (listener.gameObject != head.gameObject) Object.DestroyImmediate(listener);
            }
            if (head.GetComponent<AudioListener>() == null) head.gameObject.AddComponent<AudioListener>();

            // Плавний рух: 1.5 м/с — повільніше за ходьбу, щоб зменшити заколисування
            ContinuousMoveProvider move = rig.GetComponentInChildren<ContinuousMoveProvider>(true);
            if (move != null) move.moveSpeed = 1.5f;

            // Дискретні повороти на 45°
            SnapTurnProvider snap = rig.GetComponentInChildren<SnapTurnProvider>(true);
            if (snap != null)
            {
                snap.turnAmount = 45f;
                snap.enabled = true;
            }
            ContinuousTurnProvider smoothTurn = rig.GetComponentInChildren<ContinuousTurnProvider>(true);
            if (smoothTurn != null) smoothTurn.enabled = false;

            AddVignette(head.transform, move);

            Transform locomotionRoot = FindDeep(rig.transform, "Locomotion");
            locomotionObjects = locomotionRoot != null
                ? new[] { locomotionRoot.gameObject }
                : rig.GetComponentsInChildren<LocomotionProvider>(true).Select(p => p.gameObject).Distinct().ToArray();

            return head.transform;
        }

        private static void AddVignette(Transform head, ContinuousMoveProvider move)
        {
            TunnelingVignetteController vignette = head.GetComponentInChildren<TunnelingVignetteController>(true);
            if (vignette == null)
            {
                string guid = AssetDatabase.FindAssets("TunnelingVignette t:Prefab").FirstOrDefault();
                if (guid == null)
                {
                    Debug.LogWarning("[Helios] Префаб TunnelingVignette не знайдено у Starter Assets.");
                    return;
                }
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, head);
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;
                vignette = instance.GetComponent<TunnelingVignetteController>();
            }

            if (move == null) return;
            bool alreadyLinked = vignette.locomotionVignetteProviders.Any(p => p.locomotionProvider == move);
            if (!alreadyLinked)
            {
                vignette.locomotionVignetteProviders.Add(new LocomotionVignetteProvider { locomotionProvider = move, enabled = true });
            }
            EditorUtility.SetDirty(vignette);
        }

        // ==================== Інтерфейс ====================

        private static void BuildUserInterface(Transform head, GameObject[] locomotion)
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.transform.SetParent(uiRoot, false);
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<XRUIInputModule>();

            var uiAudioGo = new GameObject("UI_Audio");
            uiAudioGo.transform.SetParent(uiRoot, false);
            AudioSource uiAudio = uiAudioGo.AddComponent<AudioSource>();
            uiAudio.playOnAwake = false;
            uiAudio.spatialBlend = 0f;

            // --- Головне меню: 80×60 см, 1.7 м від користувача, на рівні очей ---
            var menuGo = new GameObject("Головне_меню");
            menuGo.transform.SetParent(uiRoot, false);
            menuGo.transform.SetPositionAndRotation(new Vector3(0, 1.6f, 4.8f), Quaternion.Euler(0, 180f, 0));
            var menu = menuGo.AddComponent<MainMenuController>();

            RectTransform menuCanvas = WorldCanvas("Canvas_Головне_меню", menuGo.transform, new Vector2(800, 600));
            Panel(menuCanvas, new Color(0.03f, 0.08f, 0.13f, 0.85f));
            Text(menuCanvas, "ВІРТУАЛЬНИЙ ТУР УНІВЕРСИТЕТОМ", new Vector2(0, 220), new Vector2(760, 70), 44, FontStyle.Bold, new Color(0.55f, 0.9f, 1f));
            Text(menuCanvas, "Орбітальна станція «Геліос» на орбіті планети Кеплер", new Vector2(0, 160), new Vector2(760, 40), 26, FontStyle.Normal, Color.white);

            Button startButton = MenuButton(menuCanvas, "ПОЧАТИ", new Vector2(0, 60), uiAudio);
            Button infoButton = MenuButton(menuCanvas, "ІНФО", new Vector2(0, -40), uiAudio);
            Button exitButton = MenuButton(menuCanvas, "ВИХІД", new Vector2(0, -140), uiAudio);
            Text(menuCanvas, "Наведіть промінь контролера на кнопку і натисніть курок", new Vector2(0, -250), new Vector2(760, 40), 22, FontStyle.Italic, new Color(0.7f, 0.8f, 0.9f));

            UnityEventTools.AddPersistentListener(startButton.onClick, menu.StartTour);
            UnityEventTools.AddPersistentListener(exitButton.onClick, menu.ExitApplication);

            // Загальна довідка про станцію: дочірня до меню, тож рухається разом із ним
            InfoPanel aboutPanel = InfoStation(menuGo.transform, "Довідка_станції", Vector3.zero, 0f,
                "СТАНЦІЯ «ГЕЛІОС»",
                "Орбітальна дослідницька станція на висоті 420 км над планетою Кеплер.\n\n" +
                "Командний модуль — пульти навігації та реактора, голографічний стіл, панорамний ілюмінатор.\n" +
                "Перехідний шлюз — герметичний коридор між модулями.\n" +
                "Житловий модуль — капсули сну для трьох членів екіпажу, обідня зона.\n\n" +
                "Екіпаж: 3 особи • Оберт навколо планети: 92 хв",
                uiAudio, null);
            UnityEventTools.AddPersistentListener(infoButton.onClick, aboutPanel.Open);

            SetField(menu, "menuPanel", menuCanvas.gameObject);
            SetArray(menu, "locomotionObjects", locomotion.Cast<Object>().ToArray());
            SetField(menu, "headTransform", head);

            // --- Інформаційні стенди в кожному приміщенні (закріплені на стінах) ---
            InfoStation(uiRoot, "Стенд_Командний_модуль", new Vector3(4.97f, 1.5f, 1.6f), 90f,
                "КОМАНДНИЙ МОДУЛЬ",
                "Центр керування станцією. Тут розташовані пульт навігації, крісла пілотів, " +
                "голографічна модель планети Кеплер та генератор кисню.\n\n" +
                "Спробуйте: вставте енергоелемент у зарядний док біля західної стіни, " +
                "увімкніть аварійний маяк і голограму променем.",
                uiAudio, menu);
            InfoStation(uiRoot, "Стенд_Шлюз", new Vector3(0.97f, 1.5f, 12f), 90f,
                "ПЕРЕХІДНИЙ ШЛЮЗ",
                "Герметичний коридор між модулями. Освітлення тут приглушене — " +
                "перенесіть предмет зі світлого модуля в шлюз і подивіться, як він темнішає (Light Probes).",
                uiAudio, menu);
            InfoStation(uiRoot, "Стенд_Житловий_модуль", new Vector3(-3.97f, 1.5f, 16.5f), -90f,
                "ЖИТЛОВИЙ МОДУЛЬ",
                "Капсули сну для трьох членів екіпажу, обідня зона та шафи зі спорядженням. " +
                "Чути роботу системи вентиляції — звук зміщується, коли ви повертаєте голову.",
                uiAudio, menu);
        }

        /// <param name="menu">Якщо задано — на стенді є кнопки «Відкрити» та «Головне меню».</param>
        private static InfoPanel InfoStation(Transform parent, string name, Vector3 localPosition, float yaw, string title, string body,
            AudioSource uiAudio, MainMenuController menu)
        {
            bool isWallStand = menu != null;
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPosition;
            root.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            var infoPanel = root.AddComponent<InfoPanel>();

            GameObject openButtonRoot = null;
            if (isWallStand)
            {
                RectTransform buttonCanvas = WorldCanvas("Canvas_Кнопки_стенду", root.transform, new Vector2(300, 240));
                Panel(buttonCanvas, new Color(0.03f, 0.08f, 0.13f, 0.8f));
                Text(buttonCanvas, "ІНФОРМАЦІЙНИЙ СТЕНД", new Vector2(0, 85), new Vector2(280, 40), 22, FontStyle.Bold, new Color(0.55f, 0.9f, 1f));
                Button open = MenuButton(buttonCanvas, "ВІДКРИТИ ІНФО", new Vector2(0, 10), uiAudio, new Vector2(250, 65));
                Button toMenu = MenuButton(buttonCanvas, "ГОЛОВНЕ МЕНЮ", new Vector2(0, -75), uiAudio, new Vector2(250, 65));
                UnityEventTools.AddPersistentListener(open.onClick, infoPanel.Open);
                UnityEventTools.AddPersistentListener(toMenu.onClick, menu.ShowMenu);
                openButtonRoot = buttonCanvas.gameObject;
            }

            // Локальна -Z дивиться на користувача: панель виступає зі стіни до нього
            RectTransform canvas = WorldCanvas("Canvas_Панель_інфо", root.transform, new Vector2(800, 600));
            canvas.localPosition = new Vector3(0, isWallStand ? 0.1f : 0f, isWallStand ? -0.3f : -0.03f);
            Panel(canvas, new Color(0.03f, 0.08f, 0.13f, 0.92f));
            Text(canvas, title, new Vector2(0, 240), new Vector2(760, 70), 44, FontStyle.Bold, new Color(0.55f, 0.9f, 1f));
            Text(canvas, body, new Vector2(0, 10), new Vector2(740, 380), 28, FontStyle.Normal, Color.white, TextAnchor.UpperLeft);
            Button close = MenuButton(canvas, "ЗАКРИТИ", new Vector2(0, -235), uiAudio, new Vector2(260, 70));
            UnityEventTools.AddPersistentListener(close.onClick, infoPanel.Close);

            SetField(infoPanel, "panelRoot", canvas.gameObject);
            SetField(infoPanel, "openButton", openButtonRoot);
            return infoPanel;
        }

        private static RectTransform WorldCanvas(string name, Transform parent, Vector2 pixelSize)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 3f;
            go.AddComponent<TrackedDeviceGraphicRaycaster>();
            var rect = (RectTransform)go.transform;
            rect.sizeDelta = pixelSize;
            rect.localScale = Vector3.one * 0.001f; // 1 px = 1 мм → 800×600 px = 80×60 см
            return rect;
        }

        private static void Panel(RectTransform canvas, Color color)
        {
            var go = new GameObject("Фон", typeof(RectTransform));
            go.transform.SetParent(canvas, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            go.AddComponent<Image>().color = color;

            var border = new GameObject("Рамка", typeof(RectTransform));
            border.transform.SetParent(canvas, false);
            var borderRect = (RectTransform)border.transform;
            borderRect.anchorMin = new Vector2(0, 1);
            borderRect.anchorMax = new Vector2(1, 1);
            borderRect.sizeDelta = new Vector2(0, 6);
            borderRect.anchoredPosition = new Vector2(0, -3);
            border.AddComponent<Image>().color = new Color(0.1f, 0.8f, 1f);
        }

        private static Text Text(RectTransform parent, string content, Vector2 position, Vector2 size, int fontSize, FontStyle style,
            Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var go = new GameObject("Текст", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var text = go.AddComponent<Text>();
            text.font = uiFont;
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static Button MenuButton(RectTransform parent, string label, Vector2 position, AudioSource uiAudio, Vector2? size = null)
        {
            var go = new GameObject("Кнопка_" + label, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchoredPosition = position;
            rect.sizeDelta = size ?? new Vector2(340, 80);
            var image = go.AddComponent<Image>();
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            var feedback = go.AddComponent<VRButtonFeedback>();
            SetField(feedback, "audioSource", uiAudio);
            SetField(feedback, "hoverClip", Clip("UI_Hover"));
            SetField(feedback, "clickClip", Clip("UI_Click"));
            Text(rect, label, Vector2.zero, rect.sizeDelta, 32, FontStyle.Bold, Color.white);
            return button;
        }

        private static void Label(Transform parent, string content, Vector3 localPosition, float scale)
        {
            var go = new GameObject("Підпис", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 3f;
            var rect = (RectTransform)go.transform;
            rect.sizeDelta = new Vector2(400, 120);
            rect.localPosition = localPosition;
            rect.localRotation = Quaternion.Euler(0, 180f, 0);
            rect.localScale = Vector3.one * scale;
            Text(rect, content, Vector2.zero, rect.sizeDelta, 40, FontStyle.Bold, new Color(0.9f, 0.95f, 1f));
        }

        // ==================== Утиліти ====================

        private static Transform Root(string name) => new GameObject(name).transform;

        private static Transform Group(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        private static GameObject Place(string prefabName, Transform parent, Vector3 position, float yaw, bool isStatic)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(Load(prefabName), parent);
            instance.transform.position = position;
            instance.transform.rotation = Quaternion.Euler(0, yaw, 0);
            if (isStatic) MarkStatic(instance);
            return instance;
        }

        private static void MarkStatic(GameObject go)
        {
            const StaticEditorFlags flags = StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic |
                                            StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic |
                                            StaticEditorFlags.ReflectionProbeStatic;
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
            {
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, flags);
            }
        }

        private static Transform FindDeep(Transform parent, string name)
        {
            foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == name) return child;
            }
            return null;
        }

        public static void SetField(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetEnum(Object target, string field, int value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).enumValueIndex = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
