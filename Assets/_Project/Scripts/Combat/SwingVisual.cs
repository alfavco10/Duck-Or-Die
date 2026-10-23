using UnityEngine;

namespace DuckOrDie.Combat
{
    /// <summary>
    /// Animación del bate: arco rápido, estiramiento y desvanecido.
    /// Se autodestruye al terminar.
    /// </summary>
    public class SwingVisual : MonoBehaviour
    {
        [SerializeField, Min(0.05f)] private float duration = 0.18f;
        [SerializeField] private float startAngle = -55f;
        [SerializeField] private float endAngle = 35f;
        [SerializeField, Min(1f)] private float startScale = 0.55f;
        [SerializeField, Min(1f)] private float endScale = 1.2f;

        private SpriteRenderer _renderer;
        private Color _color;
        private float _elapsed;

        private void Awake()
        {
            _renderer = GetComponentInChildren<SpriteRenderer>();
            if (_renderer != null)
                _color = _renderer.color;
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / duration);

            float angle = Mathf.Lerp(startAngle, endAngle, EaseOut(t));
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);

            float scale = Mathf.Lerp(startScale, endScale, EaseOut(t));
            transform.localScale = new Vector3(scale, scale, 1f);

            if (_renderer != null)
            {
                Color color = _color;
                color.a = _color.a * (1f - t * t);
                _renderer.color = color;
            }

            if (_elapsed >= duration)
                Destroy(gameObject);
        }

        private static float EaseOut(float t) => 1f - (1f - t) * (1f - t);
    }
}
