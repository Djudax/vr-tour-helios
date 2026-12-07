using UnityEngine;

namespace Helios.UI
{
    /// <summary>
    /// Головне меню туру: до натискання «Почати» провайдери руху вимкнені,
    /// «Вихід» закриває застосунок.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject menuPanel;
        [Tooltip("Об'єкти з провайдерами руху (Move, Turn, Teleport), які блокуються до старту туру")]
        [SerializeField] private GameObject[] locomotionObjects;
        [Tooltip("Камера ригу: меню ставиться перед нею на рівні очей")]
        [SerializeField] private Transform headTransform;
        [SerializeField] private float menuDistance = 1.7f;

        private void Start()
        {
            SetLocomotionEnabled(false);
            menuPanel.SetActive(true);
            Invoke(nameof(PlaceMenuInFrontOfUser), 0.5f);
        }

        public void StartTour()
        {
            menuPanel.SetActive(false);
            SetLocomotionEnabled(true);
        }

        public void ShowMenu()
        {
            PlaceMenuInFrontOfUser();
            menuPanel.SetActive(true);
            SetLocomotionEnabled(false);
        }

        public void ExitApplication()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void PlaceMenuInFrontOfUser()
        {
            if (headTransform == null) return;
            Vector3 forward = Vector3.ProjectOnPlane(headTransform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
            Vector3 position = headTransform.position + forward * menuDistance;
            position.y = Mathf.Max(headTransform.position.y, 1.5f);
            // Рухаємо корінь меню разом із дочірньою панеллю довідки
            transform.SetPositionAndRotation(position, Quaternion.LookRotation(forward));
        }

        private void SetLocomotionEnabled(bool isEnabled)
        {
            foreach (GameObject locomotion in locomotionObjects)
            {
                if (locomotion != null) locomotion.SetActive(isEnabled);
            }
        }
    }
}
