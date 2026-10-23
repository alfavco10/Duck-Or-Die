using System.Collections;
using TMPro;
using UnityEngine;

namespace DuckOrDie.UI
{
    /// <summary>
    /// Cartel de entrada de piso: aparece con un fundido y se retira solo.
    /// </summary>
    public class FloorTitleCard : MonoBehaviour
    {
        public static FloorTitleCard Instance { get; private set; }

        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text floorLabel;
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private TMP_Text subtitleLabel;
        [SerializeField] private RectTransform line;

        [SerializeField, Min(0.1f)] private float holdTime = 1.9f;

        private Coroutine _routine;

        private void Awake()
        {
            Instance = this;

            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;

            if (line != null)
                line.localScale = new Vector3(0f, 1f, 1f);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void Show(int floor, string floorName)
        {
            if (_routine != null)
                StopCoroutine(_routine);

            _routine = StartCoroutine(ShowRoutine(floor, floorName));
        }

        private IEnumerator ShowRoutine(int floor, string floorName)
        {
            if (floorLabel != null)
                floorLabel.text = $"PISO {floor}";

            if (nameLabel != null)
                nameLabel.text = floorName;

            if (subtitleLabel != null)
                subtitleLabel.text = floor >= 5 ? "NO HAY VUELTA ATRÁS" : "DESCIENDE";

            float t = 0f;
            const float fadeIn = 0.45f;

            while (t < fadeIn)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / fadeIn);
                canvasGroup.alpha = k;

                if (line != null)
                    line.localScale = new Vector3(Mathf.SmoothStep(0f, 1f, k), 1f, 1f);

                yield return null;
            }

            yield return new WaitForSecondsRealtime(holdTime);

            t = 0f;
            const float fadeOut = 0.45f;

            while (t < fadeOut)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / fadeOut);
                canvasGroup.alpha = 1f - k;
                yield return null;
            }

            canvasGroup.alpha = 0f;
            _routine = null;
        }
    }
}
