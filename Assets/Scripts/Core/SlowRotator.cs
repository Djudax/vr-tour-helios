using UnityEngine;

namespace Helios.Core
{
    /// <summary>Повільне обертання декоративних об'єктів (планета Кеплер за ілюмінатором).</summary>
    public class SlowRotator : MonoBehaviour
    {
        [SerializeField] private Vector3 axis = Vector3.up;
        [SerializeField] private float degreesPerSecond = 2f;

        private void Update()
        {
            transform.Rotate(axis, degreesPerSecond * Time.deltaTime, Space.Self);
        }
    }
}
