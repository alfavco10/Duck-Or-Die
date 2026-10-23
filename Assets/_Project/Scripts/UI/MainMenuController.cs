using DuckOrDie.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace DuckOrDie.UI
{
    /// <summary>
    /// Menú principal: jugar, opciones de volumen y salir. También admite
    /// Enter/Espacio para empezar y Escape para cerrar opciones.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Botones")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button backButton;

        [Header("Opciones")]
        [SerializeField] private GameObject optionsPanel;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private TMP_Text volumeLabel;

        private bool _starting;

        private void Awake()
        {
            if (playButton != null) playButton.onClick.AddListener(Play);
            if (optionsButton != null) optionsButton.onClick.AddListener(OpenOptions);
            if (quitButton != null) quitButton.onClick.AddListener(Quit);
            if (backButton != null) backButton.onClick.AddListener(CloseOptions);

            if (volumeSlider != null)
            {
                volumeSlider.minValue = 0f;
                volumeSlider.maxValue = 1f;
                volumeSlider.value = AudioManager.HasInstance ? AudioManager.Instance.MasterVolume : 0.8f;
                volumeSlider.onValueChanged.AddListener(HandleVolumeChanged);
                HandleVolumeChanged(volumeSlider.value);
            }

            if (optionsPanel != null)
                optionsPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (playButton != null) playButton.onClick.RemoveListener(Play);
            if (optionsButton != null) optionsButton.onClick.RemoveListener(OpenOptions);
            if (quitButton != null) quitButton.onClick.RemoveListener(Quit);
            if (backButton != null) backButton.onClick.RemoveListener(CloseOptions);

            if (volumeSlider != null)
                volumeSlider.onValueChanged.RemoveListener(HandleVolumeChanged);
        }

        private void Start()
        {
            if (EventSystem.current != null && playButton != null)
                EventSystem.current.SetSelectedGameObject(playButton.gameObject);
        }

        private void Update()
        {
            if (Keyboard.current == null)
                return;

            bool optionsOpen = optionsPanel != null && optionsPanel.activeSelf;

            if (optionsOpen && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseOptions();
                return;
            }

            if (!optionsOpen &&
                (Keyboard.current.enterKey.wasPressedThisFrame ||
                 Keyboard.current.spaceKey.wasPressedThisFrame))
            {
                Play();
            }
        }

        private void Play()
        {
            if (_starting)
                return;

            _starting = true;

            if (AudioManager.HasInstance)
                AudioManager.Instance.SetPaused(false);

            SceneLoader.LoadGame();
        }

        private void OpenOptions()
        {
            if (optionsPanel != null)
                optionsPanel.SetActive(true);

            if (EventSystem.current != null && volumeSlider != null)
                EventSystem.current.SetSelectedGameObject(volumeSlider.gameObject);
        }

        private void CloseOptions()
        {
            if (optionsPanel != null)
                optionsPanel.SetActive(false);

            if (EventSystem.current != null && playButton != null)
                EventSystem.current.SetSelectedGameObject(playButton.gameObject);
        }

        private void HandleVolumeChanged(float value)
        {
            if (AudioManager.HasInstance)
                AudioManager.Instance.SetMasterVolume(value);

            if (volumeLabel != null)
                volumeLabel.text = $"{Mathf.RoundToInt(value * 100f)}%";
        }

        private void Quit()
        {
            SceneLoader.QuitGame();
        }
    }
}
