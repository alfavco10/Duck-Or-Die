using UnityEngine;

namespace DuckOrDie.Combat
{
    /// <summary>
    /// Autodestrucción con fade y crecimiento para efectos de impacto.
    /// Usa un temporizador local (no Time.time como progreso).
    /// </summary>
    public class AutoDestroy : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float lifetime = 0.35f;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private bool scalePulse = true;
        [SerializeField, Min(1f)] private float endScale = 1.6f;

        private SpriteRenderer _spriteRenderer;
        private Color _baseColor = Color.white;
        private Vector3 _startScale = Vector3.one;
        private float _elapsed;

        private void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (_spriteRenderer != null)
                _baseColor = _spriteRenderer.color;

            _startScale = transform.localScale;
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / lifetime);

            if (scalePulse)
                transform.localScale = Vector3.Lerp(_startScale, _startScale * endScale, t);

            if (fadeOut && _spriteRenderer != null)
            {
                Color color = _baseColor;
                color.a = _baseColor.a * (1f - t);
                _spriteRenderer.color = color;
            }

            if (_elapsed >= lifetime)
                Destroy(gameObject);
        }
    }
}
