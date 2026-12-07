using UnityEngine;

namespace Helios.UI
{
    /// <summary>
    /// Інформаційна панель приміщення. Закріплена біля свого стенду,
    /// тому ніколи не з'являється за спиною або в стіні.
    /// </summary>
    public class InfoPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private GameObject openButton;

        private void Awake()
        {
            Close();
        }

        public void Open()
        {
            panelRoot.SetActive(true);
            if (openButton != null) openButton.SetActive(false);
        }

        public void Close()
        {
            panelRoot.SetActive(false);
            if (openButton != null) openButton.SetActive(true);
        }
    }
}
