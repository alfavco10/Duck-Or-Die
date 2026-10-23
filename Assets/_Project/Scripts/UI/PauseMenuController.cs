using System.Collections;
using DuckOrDie.Core;
using DuckOrDie.Dungeon;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace DuckOrDie.UI
{
    /// <summary>
    /// Menú de pausa (ESC). Congela el tiempo, atenúa la música y permite
    /// reanudar, reiniciar la partida, volver al menú o salir.
    /// </summary>
    public class PauseMenuController : MonoBehaviour
    {
        public static bool IsPaused { get; private set; }

        [Header("UI")]
        [SerializeField] private CanvasGroup panelCanvas;
        [SerializeField] private RectTransform panelRoot;
        [SerializeField] private TMP_Text statsLabel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;
        [SerializeField] private Button quitButton;

        private Coroutine _fadeRoutine;
        private bool _visible;

        private void Awake()
        {
            IsPaused = false;

            if (resumeButton != null)
                resumeButton.onClick.AddListener(Resume);

            if (restartButton != null)
                restartButton.onClick.AddListener(Restart);

            if (menuButton != null)
                menuButton.onClick.AddListener(GoToMenu);

            if (quitButton != null)
                quitButton.onClick.AddListener(Quit);

            if (panelCanvas != null)
            {
                panelCanvas.alpha = 0f;
                panelCanvas.blocksRaycasts = false;
                panelCanvas.interactable = false;
            }

            if (panelRoot != null)
                panelRoot.localScale = Vector3.one;
        }

        private void OnDestroy()
        {
            if (resumeButton != null) resumeButton.onClick.RemoveListener(Resume);
            if (restartButton != null) restartButton.onClick.RemoveListener(Restart);
            if (menuButton != null) menuButton.onClick.RemoveListener(GoToMenu);
            if (quitButton != null) quitButton.onClick.RemoveListener(Quit);

            if (IsPaused)
            {
                IsPaused = false;
                Time.timeScale = 1f;
            }
        }

        private void Update()
        {
            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
                return;

            if (GameManager.HasInstance &&
                (GameManager.Instance.IsDead || GameManager.Instance.RunWon))
                return;

            if (_visible)
                Resume();
            else
                Pause();
        }

        public void Pause()
        {
            if (_visible)
                return;

            _visible = true;
            IsPaused = true;
            Time.timeScale = 0f;

            if (AudioManager.HasInstance)
            {
                AudioManager.Instance.SetPaused(true);
                AudioManager.Instance.PlaySfx(Sfx.Pause, 0.7f, 0.9f);
            }

            UpdateStats();
            SetVisible(true);

            if (EventSystem.current != null && resumeButton != null)
                EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
        }

        public void Resume()
        {
            if (!_visible)
                return;

            _visible = false;
            IsPaused = false;
            Time.timeScale = 1f;

            if (AudioManager.HasInstance)
            {
                AudioManager.Instance.SetPaused(false);
                AudioManager.Instance.PlaySfx(Sfx.Unpause, 0.7f, 1.05f);
            }

            SetVisible(false);

            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }

        private void Restart()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            SceneLoader.RestartRun();
        }

        private void GoToMenu()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            SceneLoader.LoadMenu();
        }

        private void Quit()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            SceneLoader.QuitGame();
        }

        private void UpdateStats()
        {
            if (statsLabel == null || !GameManager.HasInstance)
                return;

            GameManager manager = GameManager.Instance;
            int minutes = Mathf.FloorToInt(manager.RunTime / 60f);
            int seconds = Mathf.FloorToInt(manager.RunTime % 60f);

            statsLabel.text =
                $"PISO {manager.Floor}  ·  {DungeonGenerator.GetFloorName(manager.Floor)}\n" +
                $"VIDA {manager.CurrentHealth}/{manager.MaxHealth}   " +
                $"MONEDAS {manager.Coins}   BOMBAS {manager.Bombs}   LLAVES {manager.Keys}\n" +
                $"MUERTES {manager.Kills}   SALAS {manager.RoomsCleared}   TIEMPO {minutes:00}:{seconds:00}";
        }

        private void SetVisible(bool visible)
        {
            if (_fadeRoutine != null)
                StopCoroutine(_fadeRoutine);

            _fadeRoutine = StartCoroutine(FadeRoutine(visible));
        }

        private IEnumerator FadeRoutine(bool visible)
        {
            if (panelCanvas == null)
                yield break;

            panelCanvas.blocksRaycasts = visible;
            panelCanvas.interactable = visible;

            float from = panelCanvas.alpha;
            float to = visible ? 1f : 0f;
            float elapsed = 0f;
            const float duration = 0.18f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                panelCanvas.alpha = Mathf.Lerp(from, to, t);

                if (panelRoot != null)
                {
                    float scale = visible
                        ? Mathf.Lerp(0.94f, 1f, t)
                        : Mathf.Lerp(1f, 0.97f, t);
                    panelRoot.localScale = Vector3.one * scale;
                }

                yield return null;
            }

            panelCanvas.alpha = to;
            _fadeRoutine = null;
        }
    }
}
