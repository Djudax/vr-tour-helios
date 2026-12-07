using UnityEngine;

namespace Helios.Interaction
{
    /// <summary>Генератор кисню: промінь перемикає режим, змінюючи колір індикатора.</summary>
    public class ColorCycleActivatable : RayActivatable
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer indicatorRenderer;
        [SerializeField] private Color[] colors =
        {
            new Color(0.9f, 0.15f, 0.1f),
            new Color(0.95f, 0.75f, 0.1f),
            new Color(0.15f, 0.9f, 0.35f)
        };

        private int colorIndex;
        private MaterialPropertyBlock propertyBlock;

        protected override void Awake()
        {
            base.Awake();
            propertyBlock = new MaterialPropertyBlock();
            ApplyColor();
        }

        protected override void Activate()
        {
            colorIndex = (colorIndex + 1) % colors.Length;
            ApplyColor();
        }

        private void ApplyColor()
        {
            indicatorRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(BaseColorId, colors[colorIndex]);
            indicatorRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}
