using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

namespace Helios.EditorTools
{
    /// <summary>
    /// Налаштування Player Settings під Meta Quest (за інструкцією зі збірки)
    /// та запікання освітлення.
    /// </summary>
    public static class HeliosProjectSetup
    {
        // Прізвище: латиницею для Package Name, українською для назви застосунку.
        public const string SurnameLatin = "chupak";
        public const string SurnameDisplay = "Чупак";
        public const int BundleVersionCode = 1;

        private const string LightingSettingsPath = "Assets/Scenes/HeliosLighting.lighting";

        [MenuItem("Helios/3. Налаштувати Player Settings (Quest)", priority = 3)]
        public static void ConfigurePlayer()
        {
            PlayerSettings.productName = $"VR Tour {SurnameDisplay}";
            PlayerSettings.companyName = "CHNU";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, $"com.chnu.vrtour.{SurnameLatin.ToLowerInvariant()}");
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.Android.bundleVersionCode = BundleVersionCode;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.colorSpace = ColorSpace.Linear;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            EditorUserBuildSettings.development = false;
            Debug.Log($"[Helios] Player Settings: {PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android)}");
        }

        [MenuItem("Helios/Оптимізувати рендер під Quest (72 FPS)", priority = 31)]
        public static void OptimizeRenderingForQuest()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:UniversalRendererData"))
            {
                var renderer = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRendererData>(AssetDatabase.GUIDToAssetPath(guid));
                // SSAO дуже дорогий на мобільному GPU Quest — прибираємо
                foreach (var feature in renderer.rendererFeatures.Where(f => f is UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion).ToList())
                {
                    renderer.rendererFeatures.Remove(feature);
                    AssetDatabase.RemoveObjectFromAsset(feature);
                }
                renderer.SetDirty();
                EditorUtility.SetDirty(renderer);
            }

            foreach (string guid in AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset"))
            {
                var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>(AssetDatabase.GUIDToAssetPath(guid));
                asset.supportsHDR = false;
                asset.msaaSampleCount = 4;
                asset.renderScale = 1f;
                asset.shadowDistance = 15f;
                EditorUtility.SetDirty(asset);
            }

            QualitySettings.vSyncCount = 0;
            AssetDatabase.SaveAssets();
            Debug.Log("[Helios] Рендер оптимізовано: без SSAO, без HDR, MSAA 4x.");
        }

        [MenuItem("Helios/4. Запекти освітлення", priority = 4)]
        public static void BakeLighting()
        {
            Lightmapping.lightingSettings = GetOrCreateLightingSettings();
            Lightmapping.Bake();
            Debug.Log("[Helios] Освітлення запечено.");
        }

        [MenuItem("Helios/Зробити все (1→4)", priority = 20)]
        public static void DoEverything()
        {
            HeliosSceneBuilder.CreateAssets();
            HeliosSceneBuilder.BuildScene();
            ConfigurePlayer();
            OptimizeRenderingForQuest();
            BakeLighting();
            UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        }

        [MenuItem("Helios/5. Зібрати APK", priority = 5)]
        public static void BuildApk()
        {
            ConfigurePlayer();
            System.IO.Directory.CreateDirectory("Builds");
            string latin = char.ToUpperInvariant(SurnameLatin[0]) + SurnameLatin.Substring(1);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { HeliosSceneBuilder.ScenePath },
                locationPathName = $"Builds/VRTour_{latin}_v{BundleVersionCode}.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[Helios] Збірка: {report.summary.result}, {report.summary.totalSize / (1024 * 1024)} МБ, {options.locationPathName}");
            if (Application.isBatchMode && report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }

        public static void RebuildAndBuildApk()
        {
            DoEverything();
            BuildApk();
        }

        public static LightingSettings GetOrCreateLightingSettings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<LightingSettings>(LightingSettingsPath);
            if (settings != null) return settings;

            settings = new LightingSettings
            {
                name = "HeliosLighting",
                bakedGI = true,
                realtimeGI = false,
                mixedBakeMode = MixedLightingMode.Subtractive,
                lightmapper = LightingSettings.Lightmapper.ProgressiveGPU,
                lightmapResolution = 12f,
                lightmapPadding = 2,
                lightmapMaxSize = 1024,
                directSampleCount = 16,
                indirectSampleCount = 128,
                maxBounces = 2,
                filteringMode = LightingSettings.FilterMode.Auto,
                ao = true
            };
            AssetDatabase.CreateAsset(settings, LightingSettingsPath);
            return settings;
        }
    }
}
