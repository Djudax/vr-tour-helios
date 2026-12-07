using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Helios.Interaction
{
    /// <summary>
    /// Сокет із фільтром: приймає тільки предмети з потрібним типом
    /// (наприклад, енергоелемент у зарядний док). Інші предмети не вставляються.
    /// </summary>
    public class FilteredSocketInteractor : XRSocketInteractor
    {
        [SerializeField] private SocketItemType acceptedType = SocketItemType.EnergyCell;
        [SerializeField] private Light statusLight;
        [SerializeField] private AudioSource insertAudio;

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            SetStatus(true);
        }

        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            SetStatus(false);
        }

        public override bool CanHover(IXRHoverInteractable interactable)
        {
            return base.CanHover(interactable) && IsAccepted(interactable);
        }

        public override bool CanSelect(IXRSelectInteractable interactable)
        {
            return base.CanSelect(interactable) && IsAccepted(interactable);
        }

        private bool IsAccepted(IXRInteractable interactable)
        {
            SocketItem item = interactable.transform.GetComponent<SocketItem>();
            return item != null && item.ItemType == acceptedType;
        }

        private void SetStatus(bool isCharging)
        {
            if (statusLight != null) statusLight.color = isCharging ? Color.green : Color.red;
            if (isCharging && insertAudio != null) insertAudio.Play();
        }
    }
}
