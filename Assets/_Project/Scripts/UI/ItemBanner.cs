using System.Collections;
using DuckOrDie.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DuckOrDie.UI
{
    /// <summary>
    /// Banda central que anuncia el objeto recogido con icono, nombre y
    /// descripción. Se suscribe al evento global de ItemUse.
    /// </summary>
    public class ItemBanner : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text descriptionLabel;
        [SerializeField] private RectTransform bannerRoot;
        [SerializeField] private Image accentLine;

        [SerializeField, Min(0.1f)] private float holdTime = 2.2f;

        private Coroutine _routine;

        private void Awake()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        private void OnEnable()
        {
            ItemUse.ItemCollected += Show;
        }

        private void OnDisable()
        {
            ItemUse.ItemCollected -= Show;
        }

        public void Show(string title, string description, Sprite icon, Color color)
        {
            if (_routine != null)
                StopCoroutine(_routine);

            _routine = StartCoroutine(ShowRoutine(title, description, icon, color));
        }

        private IEnumerator ShowRoutine(string title, string description, Sprite icon, Color color)
        {
            if (titleLabel != null)
            {
                titleLabel.text = title;
                titleLabel.color = color;
            }

            if (descriptionLabel != null)
                descriptionLabel.text = description;

            if (iconImage != null)
            {
                iconImage.sprite = icon;
                iconImage.enabled = icon != null;
            }

            if (accentLine != null)
                accentLine.color = new Color(color.r, color.g, color.b, 0.65f);

            float t = 0f;
            const float fadeIn = 0.25f;

            while (t < fadeIn)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / fadeIn);
                canvasGroup.alpha = k;

                if (bannerRoot != null)
                    bannerRoot.localScale = Vector3.one * Mathf.Lerp(0.92f, 1f, k);

                yield return null;
            }

            canvasGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(holdTime);

            t = 0f;
            const float fadeOut = 0.35f;

            while (t < fadeOut)
            {
                t += Time.unscaledDeltaTime;
                canvasGroup.alpha = 1f - Mathf.Clamp01(t / fadeOut);
                yield return null;
            }

            canvasGroup.alpha = 0f;
            _routine = null;
        }
    }
}
