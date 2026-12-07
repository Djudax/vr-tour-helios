using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Helios.Interaction
{
    /// <summary>
    /// Базовий клас для об'єктів, що реагують на промінь:
    /// наведення підсвічує об'єкт, натискання (grip) викликає Activate().
    /// </summary>
    [RequireComponent(typeof(XRSimpleInteractable))]
    public abstract class RayActivatable : MonoBehaviour
    {
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Renderer highlightRenderer;
        [SerializeField] private Color hoverEmission = new Color(0.1f, 0.45f, 0.6f);
        [SerializeField] private AudioSource activationAudio;

        private XRSimpleInteractable interactable;
        private MaterialPropertyBlock propertyBlock;

        protected virtual void Awake()
        {
            interactable = GetComponent<XRSimpleInteractable>();
            propertyBlock = new MaterialPropertyBlock();
        }

        protected virtual void OnEnable()
        {
            interactable.hoverEntered.AddListener(OnHoverEntered);
            interactable.hoverExited.AddListener(OnHoverExited);
            interactable.selectEntered.AddListener(OnSelectEntered);
        }

        protected virtual void OnDisable()
        {
            interactable.hoverEntered.RemoveListener(OnHoverEntered);
            interactable.hoverExited.RemoveListener(OnHoverExited);
            interactable.selectEntered.RemoveListener(OnSelectEntered);
        }

        private void OnHoverEntered(HoverEnterEventArgs args) => SetHighlight(hoverEmission);

        private void OnHoverExited(HoverExitEventArgs args) => SetHighlight(Color.black);

        private void OnSelectEntered(SelectEnterEventArgs args)
        {
            if (activationAudio != null) activationAudio.Play();
            Activate();
        }

        protected abstract void Activate();

        private void SetHighlight(Color emission)
        {
            if (highlightRenderer == null) return;
            highlightRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(EmissionColorId, emission);
            highlightRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}
