using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEngine.XR.OpenXR.Features.Interactions;
using UnityEngine.XR.OpenXR.Features.MetaQuestSupport;

namespace Helios.EditorTools
{
    /// <summary>
    /// Налаштування XR під Meta Quest: OpenXR на вкладці Android, Meta Quest Support,
    /// Oculus Touch Controller Profile, імпорт Starter Assets з XR Interaction Toolkit.
    /// </summary>
    public static class HeliosXRSetup
    {
        private const string XRSettingsFolder = "Assets/XR";

        [MenuItem("Helios/0. Налаштувати XR (OpenXR + Meta Quest)", priority = 0)]
        public static void ConfigureXR()
        {
            ImportStarterAssets();
            EnableOpenXR(BuildTargetGroup.Android);
            EnableOpenXR(BuildTargetGroup.Standalone);
            ConfigureOpenXRFeatures(BuildTargetGroup.Android, true);
            ConfigureOpenXRFeatures(BuildTargetGroup.Standalone, false);
            AssetDatabase.SaveAssets();
            Debug.Log("[Helios] XR налаштовано: OpenXR + Meta Quest Support + Oculus Touch.");
        }

        private static void ImportStarterAssets()
        {
            if (AssetDatabase.FindAssets("XR Origin (XR Rig) t:Prefab").Length > 0) return;

            var sample = UnityEditor.PackageManager.UI.Sample
                .FindByPackage("com.unity.xr.interaction.toolkit", null)
                .FirstOrDefault(s => s.displayName == "Starter Assets");
            if (string.IsNullOrEmpty(sample.displayName))
            {
                Debug.LogError("[Helios] Sample 'Starter Assets' не знайдено.");
                return;
            }
            sample.Import(UnityEditor.PackageManager.UI.Sample.ImportOptions.OverridePreviousImports);
            Debug.Log("[Helios] Starter Assets імпортовано: " + sample.importPath);
        }

        private static void EnableOpenXR(BuildTargetGroup group)
        {
            Directory.CreateDirectory(XRSettingsFolder);
            EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget perTarget);
            if (perTarget == null)
            {
                perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(perTarget, $"{XRSettingsFolder}/XRGeneralSettingsPerBuildTarget.asset");
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
            }

            if (!perTarget.HasSettingsForBuildTarget(group))
            {
                perTarget.CreateDefaultSettingsForBuildTarget(group);
            }
            if (!perTarget.HasManagerSettingsForBuildTarget(group))
            {
                perTarget.CreateDefaultManagerSettingsForBuildTarget(group);
            }

            XRGeneralSettings settings = perTarget.SettingsForBuildTarget(group);
            settings.InitManagerOnStart = true;
            XRPackageMetadataStore.AssignLoader(settings.Manager, typeof(OpenXRLoader).FullName, group);
            EditorUtility.SetDirty(settings);
            EditorUtility.SetDirty(perTarget);
        }

        private static void ConfigureOpenXRFeatures(BuildTargetGroup group, bool isQuest)
        {
            UnityEditor.XR.OpenXR.Features.FeatureHelpers.RefreshFeatures(group);
            OpenXRSettings openXR = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
            if (openXR == null)
            {
                Debug.LogWarning($"[Helios] OpenXRSettings для {group} ще не створені.");
                return;
            }

            foreach (OpenXRFeature feature in openXR.GetFeatures())
            {
                if (feature is OculusTouchControllerProfile) feature.enabled = true;
                if (isQuest && feature is MetaQuestFeature) feature.enabled = true;
            }
            openXR.renderMode = OpenXRSettings.RenderMode.SinglePassInstanced;
            EditorUtility.SetDirty(openXR);
        }
    }
}
