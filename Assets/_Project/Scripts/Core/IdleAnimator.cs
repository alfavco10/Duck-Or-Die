using UnityEngine;

namespace DuckOrDie.Core
{
    /// <summary>
    /// Animación idle procedural sencilla (respiración, balanceo) para
    /// sprites de enemigos, objetos y decoración.
    /// </summary>
    public class IdleAnimator : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float bobHeight = 0.04f;
        [SerializeField, Min(0f)] private float bobSpeed = 2.2f;
        [SerializeField, Min(0f)] private float rotationAmount = 2.5f;
        [SerializeField, Min(0f)] private float pulseAmount = 0.025f;

        private Vector3 _basePosition;
        private Vector3 _baseScale;
        private float _phase;

        private void Awake()
        {
            _basePosition = transform.localPosition;
            _baseScale = transform.localScale;
            _phase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            float t = Time.time * bobSpeed + _phase;
            transform.localPosition = _basePosition + Vector3.up * (Mathf.Sin(t) * bobHeight);
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.7f) * rotationAmount);

            float pulse = 1f + Mathf.Sin(t * 1.2f) * pulseAmount;
            transform.localScale = new Vector3(
                _baseScale.x * pulse,
                _baseScale.y / pulse,
                _baseScale.z);
        }
    }
}
