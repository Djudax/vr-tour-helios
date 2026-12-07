using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Helios.UI
{
    /// <summary>
    /// Реакція кнопки на промінь: зміна кольору при наведенні/натисканні + звук.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class VRButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip hoverClip;
        [SerializeField] private AudioClip clickClip;
        [SerializeField] private Color normalColor = new Color(0.12f, 0.32f, 0.45f, 1f);
        [SerializeField] private Color highlightedColor = new Color(0.15f, 0.65f, 0.85f, 1f);
        [SerializeField] private Color pressedColor = new Color(0.2f, 0.85f, 0.55f, 1f);

        private void Awake()
        {
            Button button = GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = normalColor;
            colors.highlightedColor = highlightedColor;
            colors.selectedColor = normalColor;
            colors.pressedColor = pressedColor;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            Play(hoverClip);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Play(clickClip);
        }

        private void Play(AudioClip clip)
        {
            if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
        }
    }
}
