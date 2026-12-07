using UnityEngine;

namespace Helios.Interaction
{
    /// <summary>Голограма планети: промінь запускає/зупиняє анімацію обертання.</summary>
    public class SpinAnimationActivatable : RayActivatable
    {
        [SerializeField] private Transform rotatingPart;
        [SerializeField] private float degreesPerSecond = 40f;
        [SerializeField] private float bobAmplitude = 0.05f;

        private bool isPlaying;
        private Vector3 startLocalPosition;

        protected override void Awake()
        {
            base.Awake();
            startLocalPosition = rotatingPart.localPosition;
        }

        protected override void Activate()
        {
            isPlaying = !isPlaying;
        }

        private void Update()
        {
            if (!isPlaying) return;
            rotatingPart.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime, Space.World);
            rotatingPart.localPosition = startLocalPosition + Vector3.up * (Mathf.Sin(Time.time * 1.5f) * bobAmplitude);
        }
    }
}
