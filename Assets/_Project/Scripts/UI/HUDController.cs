using System.Collections;
using System.Collections.Generic;
using DuckOrDie.Core;
using DuckOrDie.Dungeon;
using DuckOrDie.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace DuckOrDie.UI
{
    /// <summary>
    /// HUD principal: corazones, recursos, piso, minimapa (aparte), objeto
    /// activo, viñeta de daño y panel de estadísticas con Tab.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Corazones")]
        [SerializeField] private Transform heartContainer;
        [SerializeField] private Image heartPrefab;
        [SerializeField] private Sprite fullHeartSprite;
        [SerializeField] private Sprite halfHeartSprite;
        [SerializeField] private Sprite emptyHeartSprite;

        [Header("Recursos")]
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text bombsText;
        [SerializeField] private TMP_Text keysText;

        [Header("Piso")]
        [SerializeField] private TMP_Text floorText;

        [Header("Objeto activo")]
        [SerializeField] private GameObject activeItemPanel;
        [SerializeField] private Image activeItemIcon;
        [SerializeField] private TMP_Text activeItemName;
        [SerializeField] private TMP_Text activeChargesText;
        [SerializeField] private Image activeChargeFill;
        [SerializeField] private Image activeReadyGlow;

        [Header("Efectos")]
        [SerializeField] private Image damageFlash;
        [SerializeField] private Image lowHealthOverlay;
        [SerializeField] private CanvasGroup hudCanvas;

        [Header("Estadísticas (Tab)")]
        [SerializeField] private GameObject statsPanel;
        [SerializeField] private TMP_Text damageText;
        [SerializeField] private TMP_Text moveSpeedText;
        [SerializeField] private TMP_Text attackSpeedText;
        [SerializeField] private TMP_Text tearRangeText;
        [SerializeField] private TMP_Text tearSpeedText;
        [SerializeField] private TMP_Text shotCountText;
        [SerializeField] private TMP_Text tearSizeText;
        [SerializeField] private TMP_Text pierceText;
        [SerializeField] private TMP_Text statsHintText;

        private readonly List<Image> _hearts = new List<Image>();
        private PlayerActiveItem _activeItem;
        private Coroutine _flashRoutine;
        private Coroutine _heartPulseRoutine;
        private Vector3 _heartBaseScale = Vector3.one;
        private Color _flashBaseColor = new Color(0.7f, 0.05f, 0.08f, 0f);
        private bool _statsVisible;

        private void Awake()
        {
            if (heartContainer != null)
                _heartBaseScale = heartContainer.localScale;

            if (damageFlash != null)
            {
                _flashBaseColor = damageFlash.color;
                damageFlash.color = new Color(_flashBaseColor.r, _flashBaseColor.g, _flashBaseColor.b, 0f);
            }

            if (statsPanel != null)
                statsPanel.SetActive(false);

            if (lowHealthOverlay != null)
                lowHealthOverlay.color = new Color(0.55f, 0f, 0f, 0f);

            SetActivePanelVisible(false);
        }

        private void Start()
        {
            if (GameManager.HasInstance)
            {
                GameManager manager = GameManager.Instance;
                manager.OnHealthChanged += UpdateHealth;
                manager.OnCoinsChanged += UpdateCoins;
                manager.OnBombsChanged += UpdateBombs;
                manager.OnKeysChanged += UpdateKeys;
                manager.OnDamageTaken += HandleDamageTaken;
                manager.OnFloorChanged += UpdateFloor;
                manager.OnRunStatsChanged += UpdateStats;

                UpdateHealth(manager.CurrentHealth, manager.MaxHealth);
                UpdateCoins(manager.Coins);
                UpdateBombs(manager.Bombs);
                UpdateKeys(manager.Keys);
                UpdateFloor(manager.Floor);
            }

            if (PlayerStats.HasInstance)
            {
                PlayerStats.Instance.OnStatsChanged += UpdateStats;
                UpdateStats();
            }

            _activeItem = FindAnyObjectByType<PlayerActiveItem>();
            if (_activeItem != null)
            {
                _activeItem.Changed += UpdateActiveItem;
                UpdateActiveItem(_activeItem.Data, _activeItem.Charges, _activeItem.MaxCharges);
            }

            if (DungeonGenerator.Instance != null)
                UpdateFloor(DungeonGenerator.Instance.Floor);
        }

        private void OnDestroy()
        {
            if (GameManager.HasInstance)
            {
                GameManager manager = GameManager.Instance;
                manager.OnHealthChanged -= UpdateHealth;
                manager.OnCoinsChanged -= UpdateCoins;
                manager.OnBombsChanged -= UpdateBombs;
                manager.OnKeysChanged -= UpdateKeys;
                manager.OnDamageTaken -= HandleDamageTaken;
                manager.OnFloorChanged -= UpdateFloor;
                manager.OnRunStatsChanged -= UpdateStats;
            }

            if (PlayerStats.HasInstance)
                PlayerStats.Instance.OnStatsChanged -= UpdateStats;

            if (_activeItem != null)
                _activeItem.Changed -= UpdateActiveItem;
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                _statsVisible = !_statsVisible;
                if (statsPanel != null)
                    statsPanel.SetActive(_statsVisible);
            }

            if (lowHealthOverlay != null && GameManager.HasInstance)
            {
                float ratio = GameManager.Instance.MaxHealth > 0
                    ? (float)GameManager.Instance.CurrentHealth / GameManager.Instance.MaxHealth
                    : 0f;

                bool low = ratio <= 0.34f && ratio > 0f;
                float target = low
                    ? 0.12f + Mathf.Sin(Time.unscaledTime * 4f) * 0.05f
                    : 0f;

                Color color = lowHealthOverlay.color;
                color.a = Mathf.MoveTowards(color.a, target, Time.unscaledDeltaTime * 0.8f);
                lowHealthOverlay.color = color;
            }

            if (activeReadyGlow != null)
            {
                bool ready = _activeItem != null && _activeItem.IsReady;
                Color color = activeReadyGlow.color;
                color.a = ready ? 0.18f + Mathf.Sin(Time.unscaledTime * 3f) * 0.12f : 0f;
                activeReadyGlow.color = color;
            }
        }

        // ---------------- VIDA ----------------

        private void UpdateHealth(int currentHealth, int maxHealth)
        {
            int heartCount = Mathf.CeilToInt(maxHealth / 2f);
            EnsureHeartCount(heartCount);

            for (int i = 0; i < _hearts.Count; i++)
            {
                int healthInHeart = Mathf.Clamp(currentHealth - i * 2, 0, 2);
                Sprite sprite = healthInHeart >= 2
                    ? fullHeartSprite
                    : (healthInHeart == 1 ? halfHeartSprite : emptyHeartSprite);

                if (sprite != null)
                    _hearts[i].sprite = sprite;
            }

            if (_heartPulseRoutine != null)
                StopCoroutine(_heartPulseRoutine);
            _heartPulseRoutine = StartCoroutine(PulseHeartContainer());
        }

        private void EnsureHeartCount(int count)
        {
            if (heartContainer == null || heartPrefab == null)
                return;

            while (_hearts.Count < count)
            {
                Image heart = Instantiate(heartPrefab, heartContainer);
                _hearts.Add(heart);
            }

            while (_hearts.Count > count)
            {
                int last = _hearts.Count - 1;
                Destroy(_hearts[last].gameObject);
                _hearts.RemoveAt(last);
            }
        }

        private IEnumerator PulseHeartContainer()
        {
            if (heartContainer == null)
                yield break;

            float t = 0f;
            while (t < 0.18f)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / 0.18f);
                float scale = 1f + Mathf.Sin(k * Mathf.PI) * 0.08f;
                heartContainer.localScale = _heartBaseScale * scale;
                yield return null;
            }

            heartContainer.localScale = _heartBaseScale;
        }

        private void HandleDamageTaken(int amount)
        {
            if (_flashRoutine != null)
                StopCoroutine(_flashRoutine);
            _flashRoutine = StartCoroutine(DamageFlashRoutine());
        }

        private IEnumerator DamageFlashRoutine()
        {
            if (damageFlash == null)
                yield break;

            float t = 0f;
            const float duration = 0.32f;

            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / duration);
                Color color = _flashBaseColor;
                color.a = Mathf.Lerp(0.45f, 0f, k);
                damageFlash.color = color;
                yield return null;
            }

            damageFlash.color = new Color(_flashBaseColor.r, _flashBaseColor.g, _flashBaseColor.b, 0f);
        }

        // ---------------- RECURSOS ----------------

        private void UpdateCoins(int value)
        {
            if (coinsText != null) coinsText.text = value.ToString();
        }

        private void UpdateBombs(int value)
        {
            if (bombsText != null) bombsText.text = value.ToString();
        }

        private void UpdateKeys(int value)
        {
            if (keysText != null) keysText.text = value.ToString();
        }

        private void UpdateFloor(int floor)
        {
            if (floorText != null)
                floorText.text = $"PISO {floor}  ·  {DungeonGenerator.GetFloorName(floor)}";
        }

        // ---------------- OBJETO ACTIVO ----------------

        private void SetActivePanelVisible(bool visible)
        {
            if (activeItemPanel != null)
                activeItemPanel.SetActive(visible);
        }

        private void UpdateActiveItem(Items.ActiveItemData data, int charges, int maxCharges)
        {
            bool hasItem = data != null;
            SetActivePanelVisible(hasItem);

            if (!hasItem)
                return;

            if (activeItemIcon != null)
                activeItemIcon.sprite = data.icon;

            if (activeItemName != null)
                activeItemName.text = data.itemName;

            if (activeChargesText != null)
                activeChargesText.text = charges >= maxCharges ? "LISTO [Q]" : $"{charges}/{maxCharges}";

            if (activeChargeFill != null)
            {
                activeChargeFill.fillAmount = maxCharges > 0 ? (float)charges / maxCharges : 0f;
            }
        }

        // ---------------- ESTADÍSTICAS ----------------

        private void UpdateStats()
        {
            if (!PlayerStats.HasInstance)
                return;

            PlayerStats stats = PlayerStats.Instance;

            if (damageText != null) damageText.text = $"DAÑO\n{stats.Damage:0.0}";
            if (moveSpeedText != null) moveSpeedText.text = $"VELOCIDAD\n{stats.MoveSpeed:0.0}";
            if (attackSpeedText != null) attackSpeedText.text = $"CADENCIA\n{stats.AttackSpeed:0.00}/s";
            if (tearRangeText != null) tearRangeText.text = $"ALCANCE\n{stats.TearRange:0.0}";
            if (tearSpeedText != null) tearSpeedText.text = $"LÁGRIMA\n{stats.TearSpeed:0.0}";
            if (shotCountText != null) shotCountText.text = $"DISPAROS\n{stats.ShotCount}";
            if (tearSizeText != null) tearSizeText.text = $"TAMAÑO\n{stats.TearSize:0.00}";
            if (pierceText != null) pierceText.text = $"PERFORAR\n{stats.Pierce}";
        }

        public void SetHudVisible(bool visible)
        {
            if (hudCanvas != null)
            {
                hudCanvas.alpha = visible ? 1f : 0f;
                hudCanvas.blocksRaycasts = visible;
                hudCanvas.interactable = visible;
            }
        }
    }
}
