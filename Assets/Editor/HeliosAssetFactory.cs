using System.IO;
using UnityEditor;
using UnityEngine;

namespace Helios.EditorTools
{
    /// <summary>
    /// Створює ресурси проєкту: матеріали (матовий, глянцевий, металевий, з Normal Map,
    /// емісійний, прозорий), процедурну Normal Map і звуки (WAV) з правильними налаштуваннями імпорту.
    /// </summary>
    public static class HeliosAssetFactory
    {
        private const string MaterialsPath = "Assets/Materials";
        private const string TexturesPath = "Assets/Textures";
        private const string AudioPath = "Assets/Audio";

        public static Material Mat(string name) =>
            AssetDatabase.LoadAssetAtPath<Material>($"{MaterialsPath}/{name}.mat");

        public static AudioClip Clip(string name) =>
            AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioPath}/{name}.wav");

        public static void CreateAll()
        {
            Directory.CreateDirectory(MaterialsPath);
            Directory.CreateDirectory(TexturesPath);
            Directory.CreateDirectory(AudioPath);
            CreateNormalMap();
            CreateMaterials();
            CreateAudio();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        // ---------- Матеріали ----------

        private static void CreateMaterials()
        {
            Texture2D normal = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesPath}/HullPanel_Normal.png");

            Lit("Hull_Matte", new Color(0.62f, 0.64f, 0.68f), 0f, 0.15f);
            Lit("Floor_Glossy", new Color(0.18f, 0.19f, 0.22f), 0f, 0.85f);
            Lit("Metal_Brushed", new Color(0.75f, 0.76f, 0.78f), 1f, 0.65f);
            Lit("Metal_Dark", new Color(0.22f, 0.23f, 0.26f), 0.9f, 0.5f);
            Lit("Paint_Yellow", new Color(0.92f, 0.68f, 0.12f), 0.2f, 0.55f);
            Lit("Paint_White", new Color(0.9f, 0.9f, 0.9f), 0f, 0.6f);
            Lit("Paint_Red", new Color(0.75f, 0.08f, 0.08f), 0f, 0.5f);
            Lit("Fabric_Seat", new Color(0.55f, 0.42f, 0.25f), 0f, 0.1f);

            Material panel = Lit("Hull_NormalMap", new Color(0.55f, 0.57f, 0.6f), 0.3f, 0.45f);
            panel.SetTexture("_BumpMap", normal);
            panel.SetFloat("_BumpScale", 1f);
            panel.EnableKeyword("_NORMALMAP");
            panel.SetTextureScale("_BaseMap", new Vector2(2f, 1f));

            Emissive("Emissive_Cyan", new Color(0.1f, 0.85f, 1f), 2.2f);
            Emissive("Emissive_Orange", new Color(1f, 0.6f, 0.1f), 2f);
            Emissive("Emissive_Green", new Color(0.2f, 1f, 0.45f), 1.5f);
            Emissive("Lamp_RedOn", new Color(1f, 0.1f, 0.05f), 3f);
            Lit("Lamp_RedOff", new Color(0.3f, 0.05f, 0.05f), 0f, 0.7f);
            Emissive("Screen_Blue", new Color(0.1f, 0.35f, 0.7f), 1.2f);

            Transparent("Glass_Window", new Color(0.55f, 0.75f, 1f, 0.18f));
            Transparent("Hologram_Glass", new Color(0.2f, 0.6f, 1f, 0.45f));
            Material teleport = Transparent("Teleport_Zone", new Color(0.1f, 0.85f, 1f, 0.25f));
            teleport.EnableKeyword("_EMISSION");
            teleport.SetColor("_EmissionColor", new Color(0.05f, 0.5f, 0.6f));

            Material planet = Lit("Planet_Kepler", new Color(0.25f, 0.45f, 0.75f), 0f, 0.3f);
            planet.EnableKeyword("_EMISSION");
            planet.SetColor("_EmissionColor", new Color(0.05f, 0.12f, 0.25f));
            Lit("Skybox_Space", Color.black, 0f, 0f);
        }

        private static Material Lit(string name, Color color, float metallic, float smoothness)
        {
            Material material = GetOrCreate(name);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void Emissive(string name, Color color, float intensity)
        {
            Material material = Lit(name, color * 0.5f, 0f, 0.6f);
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * intensity);
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
        }

        private static Material Transparent(string name, Color color)
        {
            Material material = Lit(name, color, 0f, 0.95f);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            material.SetOverrideTag("RenderType", "Transparent");
            return material;
        }

        private static Material GetOrCreate(string name)
        {
            string path = $"{MaterialsPath}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        // ---------- Normal Map ----------

        private static void CreateNormalMap()
        {
            string path = $"{TexturesPath}/HullPanel_Normal.png";
            if (File.Exists(path)) return;

            const int size = 512;
            const int panel = 128;
            var height = new float[size, size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int px = x % panel;
                int py = y % panel;
                float seam = (px < 4 || py < 4) ? 0f : 1f;
                float rivet = 0f;
                foreach (Vector2 r in new[] { new Vector2(14, 14), new Vector2(114, 14), new Vector2(14, 114), new Vector2(114, 114) })
                {
                    float d = Vector2.Distance(new Vector2(px, py), r);
                    if (d < 5f) rivet = Mathf.Max(rivet, 1f - d / 5f);
                }
                height[x, y] = seam * 0.6f + rivet * 0.6f;
            }

            var texture = new Texture2D(size, size, TextureFormat.RGB24, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = height[(x + 1) % size, y] - height[(x - 1 + size) % size, y];
                float dy = height[x, (y + 1) % size] - height[x, (y - 1 + size) % size];
                Vector3 n = new Vector3(-dx * 2f, -dy * 2f, 1f).normalized;
                texture.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f));
            }

            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.NormalMap;
            importer.maxTextureSize = 512;
            importer.SaveAndReimport();
        }

        // ---------- Звук ----------

        private static void CreateAudio()
        {
            WriteClip("Ambient_StationHum", 12f, true, t =>
                0.25f * Mathf.Sin(2 * Mathf.PI * 55f * t) +
                0.12f * Mathf.Sin(2 * Mathf.PI * 110.5f * t) +
                0.05f * Mathf.Sin(2 * Mathf.PI * 0.25f * t) * Mathf.Sin(2 * Mathf.PI * 220f * t) +
                0.04f * Noise(t));
            WriteClip("Generator_Hum", 4f, true, t =>
                0.35f * Mathf.Sin(2 * Mathf.PI * 120f * t) * (0.8f + 0.2f * Mathf.Sin(2 * Mathf.PI * 3f * t)) +
                0.15f * Mathf.Sin(2 * Mathf.PI * 240f * t));
            WriteClip("Ventilation_Loop", 6f, true, t => 0.3f * Noise(t) * (0.7f + 0.3f * Mathf.Sin(2 * Mathf.PI * 0.5f * t)));
            WriteClip("Beacon_Alarm", 1.2f, false, t =>
                0.5f * Mathf.Sin(2 * Mathf.PI * (t % 0.4f < 0.2f ? 880f : 660f) * t) * Envelope(t, 1.2f));
            WriteClip("Activate_Beep", 0.25f, false, t => 0.5f * Mathf.Sin(2 * Mathf.PI * (600f + 1600f * t) * t) * Envelope(t, 0.25f));
            WriteClip("Grab_Click", 0.12f, false, t => 0.6f * Mathf.Sin(2 * Mathf.PI * 1400f * t) * Mathf.Exp(-t * 40f));
            WriteClip("Impact_Thud", 0.3f, false, t => 0.8f * (Mathf.Sin(2 * Mathf.PI * 90f * t) + 0.3f * Noise(t)) * Mathf.Exp(-t * 18f));
            WriteClip("UI_Hover", 0.08f, false, t => 0.3f * Mathf.Sin(2 * Mathf.PI * 1800f * t) * Mathf.Exp(-t * 50f));
            WriteClip("UI_Click", 0.15f, false, t => 0.5f * Mathf.Sin(2 * Mathf.PI * 1000f * t) * Mathf.Exp(-t * 30f));
            WriteClip("Socket_Charge", 0.8f, false, t => 0.45f * Mathf.Sin(2 * Mathf.PI * (300f + 500f * t) * t) * Envelope(t, 0.8f));
        }

        private static float Noise(float t)
        {
            float v = Mathf.Sin(t * 12.9898f * 43758.5453f) * 43758.5453f;
            return (v - Mathf.Floor(v)) * 2f - 1f;
        }

        private static float Envelope(float t, float length) =>
            Mathf.Clamp01(t / 0.01f) * Mathf.Clamp01((length - t) / 0.05f);

        private static void WriteClip(string name, float seconds, bool isLoop, System.Func<float, float> sample)
        {
            string path = $"{AudioPath}/{name}.wav";
            if (!File.Exists(path))
            {
                const int rate = 22050;
                int count = Mathf.RoundToInt(seconds * rate);
                using (var stream = new FileStream(path, FileMode.Create))
                using (var writer = new BinaryWriter(stream))
                {
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                    writer.Write(36 + count * 2);
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                    writer.Write(16);
                    writer.Write((short)1);
                    writer.Write((short)1);
                    writer.Write(rate);
                    writer.Write(rate * 2);
                    writer.Write((short)2);
                    writer.Write((short)16);
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                    writer.Write(count * 2);
                    for (int i = 0; i < count; i++)
                    {
                        float value = Mathf.Clamp(sample(i / (float)rate), -1f, 1f);
                        if (isLoop)
                        {
                            float fade = Mathf.Min(1f, Mathf.Min(i, count - i) / (rate * 0.05f));
                            value *= fade;
                        }
                        writer.Write((short)(value * short.MaxValue * 0.9f));
                    }
                }
                AssetDatabase.ImportAsset(path);
            }

            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            importer.forceToMono = true;
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.6f;
            // Довгі лупи — Compressed In Memory, короткі ефекти — Decompress On Load.
            settings.loadType = seconds > 3f ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }
    }
}
