using System.Collections;
using DuckOrDie.Core;
using DuckOrDie.Dungeon;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DuckOrDie.UI
{
    /// <summary>
    /// Pantalla de fin de partida: muerte o victoria, con estadísticas y
    /// botones para reintentar o volver al menú.
    /// </summary>
    public class RunEndScreen : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform panelRoot;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text subtitleLabel;
        [SerializeField] private TMP_Text statsLabel;
        [SerializeField] private Image accent;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button menuButton;

        private bool _showing;
        private Coroutine _routine;

        private void Awake()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;

            if (retryButton != null)
                retryButton.onClick.AddListener(Retry);

            if (menuButton != null)
                menuButton.onClick.AddListener(GoToMenu);
        }

        private void Start()
        {
            if (GameManager.HasInstance)
            {
                GameManager.Instance.OnPlayerDied += HandleDeath;
                GameManager.Instance.OnRunWon += HandleVictory;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.HasInstance)
            {
                GameManager.Instance.OnPlayerDied -= HandleDeath;
                GameManager.Instance.OnRunWon -= HandleVictory;
            }

            if (retryButton != null) retryButton.onClick.RemoveListener(Retry);
            if (menuButton != null) menuButton.onClick.RemoveListener(GoToMenu);
        }

        private void HandleDeath()
        {
            if (_showing)
                return;

            _showing = true;
            _routine = StartCoroutine(ShowRoutine(false, 1.5f));
        }

        private void HandleVictory()
        {
            if (_showing)
                return;

            _showing = true;
            _routine = StartCoroutine(ShowRoutine(true, 0.9f));
        }

        private IEnumerator ShowRoutine(bool victory, float delay)
        {
            yield return new WaitForSecondsRealtime(delay);

            Time.timeScale = 0f;

            if (AudioManager.HasInstance)
                AudioManager.Instance.SetPaused(true);

            if (titleLabel != null)
            {
                titleLabel.text = victory ? "HAS ESCAPADO" : "HAS MUERTO";
                titleLabel.color = victory
                    ? new Color(1f, 0.86f, 0.4f)
                    : new Color(0.95f, 0.25f, 0.25f);
            }

            if (subtitleLabel != null)
            {
                subtitleLabel.text = victory
                    ? "El pato vive para graznar otro día."
                    : "La mazmorra reclama otra pluma.";
            }

            if (accent != null)
                accent.color = victory
                    ? new Color(1f, 0.78f, 0.25f, 0.8f)
                    : new Color(0.7f, 0.08f, 0.1f, 0.8f);

            UpdateStats(victory);

            if (canvasGroup != null)
            {
                canvasGroup.blocksRaycasts = true;
                canvasGroup.interactable = true;
            }

            float t = 0f;
            const float duration = 0.5f;

            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / duration);
                canvasGroup.alpha = k;

                if (panelRoot != null)
                    panelRoot.localScale = Vector3.one * Mathf.Lerp(0.9f, 1f, k);

                yield return null;
            }

            canvasGroup.alpha = 1f;

            if (EventSystem.current != null && retryButton != null)
                EventSystem.current.SetSelectedGameObject(retryButton.gameObject);
        }

        private void UpdateStats(bool victory)
        {
            if (statsLabel == null || !GameManager.HasInstance)
                return;

            GameManager manager = GameManager.Instance;
            int minutes = Mathf.FloorToInt(manager.RunTime / 60f);
            int seconds = Mathf.FloorToInt(manager.RunTime % 60f);

            statsLabel.text =
                $"PISO ALCANZADO   {manager.Floor} / {manager.MaxFloors}\n" +
                $"ENEMIGOS   {manager.Kills}\n" +
                $"SALAS LIMPIADAS   {manager.RoomsCleared}\n" +
                $"TIEMPO   {minutes:00}:{seconds:00}";
        }

        private void Retry()
        {
            Time.timeScale = 1f;
            if (AudioManager.HasInstance)
                AudioManager.Instance.SetPaused(false);

            SceneLoader.RestartRun();
        }

        private void GoToMenu()
        {
            Time.timeScale = 1f;
            if (AudioManager.HasInstance)
                AudioManager.Instance.SetPaused(false);

            SceneLoader.LoadMenu();
        }
    }
}
