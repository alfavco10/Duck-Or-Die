using System.Collections;
using TMPro;
using UnityEngine;

namespace DuckOrDie.UI
{
    /// <summary>
    /// Texto flotante en world space para feedback de recogida.
    /// Animación por corrutina (sin dependencia de DOTween/LeanTween).
    /// </summary>
    public class FloatingText : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField, Min(0.1f)] private float lifetime = 1f;
        [SerializeField, Min(0f)] private float riseDistance = 1f;
        [SerializeField] private AnimationCurve alphaCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        private void Awake()
        {
            if (label == null)
                label = GetComponentInChildren<TMP_Text>();
        }

        public void Show(string text, Color color)
        {
            if (label != null)
            {
                label.text = text;
                label.color = color;
            }

            StartCoroutine(AnimateRoutine());
        }

        private IEnumerator AnimateRoutine()
        {
            Vector3 startPosition = transform.position;
            float elapsed = 0f;

            while (elapsed < lifetime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / lifetime);

                transform.position = startPosition + Vector3.up * (riseDistance * t);

                if (label != null)
                {
                    Color color = label.color;
                    color.a = alphaCurve.Evaluate(t);
                    label.color = color;
                }

                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
