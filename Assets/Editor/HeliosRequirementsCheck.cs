using System.Collections.Generic;
using System.Linq;
using System.Text;
using Helios.Interaction;
using Helios.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace Helios.EditorTools
{
    /// <summary>
    /// Самоперевірка сцени за вимогами фінального проєкту VR (розділ 4.2) та Project Validation.
    /// Результат — у Console і у файлі Logs/HeliosRequirements.txt.
    /// </summary>
    public static class HeliosRequirementsCheck
    {
        [MenuItem("Helios/Перевірити вимоги проєкту", priority = 40)]
        public static void Run()
        {
            EditorSceneManager.OpenScene(HeliosSceneBuilder.ScenePath);
            var report = new StringBuilder();
            int failures = 0;

            void Check(string requirement, bool ok, string details = "")
            {
                if (!ok) failures++;
                report.AppendLine($"{(ok ? "[OK]  " : "[FAIL]")} {requirement} {details}");
            }

            // A. Проєкт, риг, простір
            Check("Платформа Android", EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android);
            var cameras = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            Check("Одна камера (риг), без Main Camera", cameras.Length == 1, $"({cameras.Length})");
            var origin = Object.FindFirstObjectByType<Unity.XR.CoreUtils.XROrigin>();
            Check("XR Origin, Tracking Origin = Floor",
                origin != null && origin.RequestedTrackingOriginMode == Unity.XR.CoreUtils.XROrigin.TrackingOriginMode.Floor);
            int prefabTypes = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
                .Select(t => PrefabUtility.GetCorrespondingObjectFromSource(t.gameObject))
                .Where(p => p != null && AssetDatabase.GetAssetPath(p).StartsWith("Assets/Prefabs"))
                .Select(p => p.transform.root.name).Distinct().Count();
            Check("Мінімум 10 різних моделей", prefabTypes >= 10, $"({prefabTypes})");
            int materials = AssetDatabase.FindAssets("t:Material", new[] { "Assets/Materials" }).Length;
            Check("Мінімум 4 матеріали", materials >= 4, $"({materials})");

            // B. Взаємодія
            var grabs = Object.FindObjectsByType<XRGrabInteractable>(FindObjectsSortMode.None);
            Check("Мінімум 3 предмети для захоплення (Rigidbody + Collider)",
                grabs.Count(g => g.GetComponent<Rigidbody>() && g.GetComponent<Collider>()) >= 3, $"({grabs.Length})");
            var rayObjects = Object.FindObjectsByType<RayActivatable>(FindObjectsSortMode.None);
            Check("Мінімум 3 об'єкти, що реагують на промінь", rayObjects.Length >= 3, $"({rayObjects.Length})");
            Check("Сокет з фільтром", Object.FindObjectsByType<FilteredSocketInteractor>(FindObjectsSortMode.None).Length >= 1);
            Check("Предмети на шарі Default (не телепортують)", grabs.All(g => g.interactionLayers == InteractionLayerMask.GetMask("Default")));

            // C. Переміщення
            int teleportMask = InteractionLayerMask.GetMask("Teleport");
            var teleports = Object.FindObjectsByType<BaseTeleportationInteractable>(FindObjectsSortMode.None);
            Check("Interaction Layer 'Teleport' існує", teleportMask != 0);
            Check("Мінімум 5 зон телепортації на шарі Teleport",
                teleports.Count(t => t.interactionLayers == teleportMask) >= 5, $"({teleports.Length})");
            Check("Віньєтка", Object.FindObjectsByType<TunnelingVignetteController>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length > 0);
            Check("Character Controller на ризі", origin != null && origin.GetComponent<CharacterController>() != null);

            // D. Освітлення
            var lights = Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Check("Directional Light у режимі Mixed",
                lights.Any(l => l.type == LightType.Directional && l.lightmapBakeType == LightmapBakeType.Mixed));
            Check("Мінімум 3 Point Lights", lights.Count(l => l.type == LightType.Point) >= 3, $"({lights.Count(l => l.type == LightType.Point)})");
            Check("Мінімум 2 Spot Lights", lights.Count(l => l.type == LightType.Spot) >= 2, $"({lights.Count(l => l.type == LightType.Spot)})");
            Check("Lightmaps запечені", LightmapSettings.lightmaps.Length > 0, $"({LightmapSettings.lightmaps.Length})");
            Check("Light Probe Group у кожному приміщенні (3)", Object.FindObjectsByType<LightProbeGroup>(FindObjectsSortMode.None).Length >= 3);

            // E. Звук
            var listeners = Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Check("Один Audio Listener на камері ригу", listeners.Length == 1 && listeners[0].GetComponent<Camera>() != null, $"({listeners.Length})");
            var sources = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
            Check("Фоновий звук (2D, loop)", sources.Any(s => s.loop && s.spatialBlend == 0f && s.playOnAwake));
            Check("Мінімум 2 3D-джерела (Spatial 1, Logarithmic)",
                sources.Count(s => s.loop && s.spatialBlend == 1f && s.rolloffMode == AudioRolloffMode.Logarithmic) >= 2);
            bool importOk = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio" })
                .Select(g => (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(g)))
                .All(i => i.forceToMono && i.defaultSampleSettings.compressionFormat == AudioCompressionFormat.Vorbis);
            Check("Імпорт аудіо: Force To Mono + Vorbis", importOk);

            // F. Інтерфейс
            var eventSystem = Object.FindFirstObjectByType<EventSystem>();
            Check("EventSystem з XR UI Input Module", eventSystem != null && eventSystem.GetComponent<XRUIInputModule>() != null);
            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var interactiveCanvases = canvases.Where(c => c.GetComponentInChildren<UnityEngine.UI.Button>(true) != null).ToList();
            Check("Canvas з кнопками: World Space + Tracked Device Graphic Raycaster",
                interactiveCanvases.All(c => c.renderMode == RenderMode.WorldSpace && c.GetComponent<TrackedDeviceGraphicRaycaster>() != null));
            Check("Головне меню", Object.FindFirstObjectByType<MainMenuController>() != null);
            Check("Інформаційні стенди (3 приміщення + довідка)", Object.FindObjectsByType<InfoPanel>(FindObjectsSortMode.None).Length >= 4);

            // Збірка
            Check("Package Name com.chnu.vrtour.*",
                PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android).StartsWith("com.chnu.vrtour."));
            Check("IL2CPP", PlayerSettings.GetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android) == ScriptingImplementation.IL2CPP);
            Check("ARM64", PlayerSettings.Android.targetArchitectures == AndroidArchitecture.ARM64);
            Check("Development Build вимкнений", !EditorUserBuildSettings.development);

            // Project Validation (OpenXR)
            var issues = new List<UnityEngine.XR.OpenXR.Features.OpenXRFeature.ValidationRule>();
            UnityEditor.XR.OpenXR.OpenXRProjectValidation.GetCurrentValidationIssues(issues, BuildTargetGroup.Android);
            var errors = issues.Where(i => i.error).ToList();
            Check("Project Validation (OpenXR, Android) без червоних помилок", errors.Count == 0, $"({errors.Count})");
            foreach (var issue in issues)
            {
                report.AppendLine($"       {(issue.error ? "ERROR" : "warn ")}: {issue.message}");
            }

            report.Insert(0, $"Перевірка вимог: {(failures == 0 ? "УСЕ ВИКОНАНО" : $"НЕ ВИКОНАНО: {failures}")}\n");
            System.IO.File.WriteAllText("Logs/HeliosRequirements.txt", report.ToString());
            Debug.Log("[Helios] " + report);
        }
    }
}
