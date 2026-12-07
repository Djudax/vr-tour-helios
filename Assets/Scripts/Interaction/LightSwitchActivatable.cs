using UnityEngine;

namespace Helios.Interaction
{
    /// <summary>Аварійний маяк: промінь вмикає/вимикає червоне світло.</summary>
    public class LightSwitchActivatable : RayActivatable
    {
        [SerializeField] private Light targetLight;
        [SerializeField] private Renderer lampRenderer;
        [SerializeField] private Material lampOnMaterial;
        [SerializeField] private Material lampOffMaterial;

        protected override void Activate()
        {
            targetLight.enabled = !targetLight.enabled;
            if (lampRenderer != null)
            {
                lampRenderer.sharedMaterial = targetLight.enabled ? lampOnMaterial : lampOffMaterial;
            }
        }
    }
}
