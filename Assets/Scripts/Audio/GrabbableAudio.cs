using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Helios.Audio
{
    /// <summary>Звуки предмета: захоплення рукою та удар об поверхню після кидка.</summary>
    [RequireComponent(typeof(XRGrabInteractable), typeof(AudioSource))]
    public class GrabbableAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip grabClip;
        [SerializeField] private AudioClip impactClip;
        [SerializeField] private float minImpactSpeed = 0.6f;

        private XRGrabInteractable grabInteractable;
        private AudioSource audioSource;

        private void Awake()
        {
            grabInteractable = GetComponent<XRGrabInteractable>();
            audioSource = GetComponent<AudioSource>();
        }

        private void OnEnable() => grabInteractable.selectEntered.AddListener(OnGrabbed);

        private void OnDisable() => grabInteractable.selectEntered.RemoveListener(OnGrabbed);

        private void OnGrabbed(SelectEnterEventArgs args) => audioSource.PlayOneShot(grabClip);

        private void OnCollisionEnter(Collision collision)
        {
            float speed = collision.relativeVelocity.magnitude;
            if (speed < minImpactSpeed || impactClip == null) return;
            audioSource.PlayOneShot(impactClip, Mathf.Clamp01(speed / 4f));
        }
    }
}
