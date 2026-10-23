using System;
using System.Collections;
using UnityEngine;

namespace DuckOrDie.UI
{
    /// <summary>
    /// Fundido a negro reutilizable. Se coloca en cada escena como un Canvas
    /// con una imagen negra a pantalla completa.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class ScreenFade : MonoBehaviour
    {
        public static ScreenFade Instance { get; private set; }

        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField, Min(0.01f)] private float startFadeDuration = 0.6f;

        private Coroutine _fadeRoutine;

        private void Awake()
        {
            Instance = this;

            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        private void Start()
        {
            StartCoroutine(FadeInRoutine(startFadeDuration));
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public Coroutine FadeOut(Action onComplete = null, float duration = 0.4f)
        {
            if (_fadeRoutine != null)
                StopCoroutine(_fadeRoutine);

            _fadeRoutine = StartCoroutine(FadeRoutine(1f, duration, onComplete));
            return _fadeRoutine;
        }

        public IEnumerator FadeOutRoutine(float duration = 0.4f)
        {
            yield return FadeRoutine(1f, duration, null);
        }

        public IEnumerator FadeInRoutine(float duration = 0.5f)
        {
            yield return FadeRoutine(0f, duration, null);
        }

        private IEnumerator FadeRoutine(float target, float duration, Action onComplete)
        {
            if (canvasGroup == null)
                yield break;

            canvasGroup.blocksRaycasts = target >= 0.99f;
            float start = canvasGroup.alpha;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                canvasGroup.alpha = Mathf.Lerp(start, target, t * t * (3f - 2f * t));
                yield return null;
            }

            canvasGroup.alpha = target;
            canvasGroup.blocksRaycasts = target >= 0.99f;
            _fadeRoutine = null;
            onComplete?.Invoke();
        }
    }
}
