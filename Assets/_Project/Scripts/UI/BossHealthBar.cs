using System.Collections;
using DuckOrDie.Enemies;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DuckOrDie.UI
{
    /// <summary>
    /// Barra de vida del jefe. Aparece al entrar a la sala de jefe y muestra
    /// el nombre, la vida y una estela de daño retardada.
    /// </summary>
    public class BossHealthBar : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private TMP_Text healthLabel;
        [SerializeField] private Image fillImage;
        [SerializeField] private Image delayedFillImage;
        [SerializeField] private RectTransform barRoot;
        [SerializeField] private Image flashOverlay;

        [Header("Animación")]
        [SerializeField, Min(0.05f)] private float showDuration = 0.28f;
        [SerializeField, Min(0.05f)] private float hideDuration = 0.35f;
        [SerializeField, Min(0.1f)] private float delayedSpeed = 1.6f;

        private EnemyHealth _boss;
        private Coroutine _visibilityRoutine;
        private float _targetFill = 1f;
        private float _delayedFill = 1f;
        private float _flash;

        private void Awake()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;

            if (flashOverlay != null)
                flashOverlay.color = new Color(1f, 1f, 1f, 0f);
        }

        private void OnEnable()
        {
            EnemyHealth.BossSpawned += HandleBossSpawned;
            EnemyHealth.BossDefeated += HandleBossDefeated;
        }

        private void OnDisable()
        {
            EnemyHealth.BossSpawned -= HandleBossSpawned;
            EnemyHealth.BossDefeated -= HandleBossDefeated;

            if (_boss != null)
                _boss.OnHealthChanged -= HandleHealthChanged;
        }

        private void HandleBossSpawned(EnemyHealth boss)
        {
            if (boss == null)
                return;

            if (_boss != null)
                _boss.OnHealthChanged -= HandleHealthChanged;

            _boss = boss;
            _boss.OnHealthChanged += HandleHealthChanged;

            if (nameLabel != null)
                nameLabel.text = string.IsNullOrEmpty(boss.DisplayName) ? "JEFE" : boss.DisplayName.ToUpperInvariant();

            _targetFill = boss.MaxHealth > 0 ? (float)boss.CurrentHealth / boss.MaxHealth : 1f;
            _delayedFill = _targetFill;

            if (fillImage != null)
                fillImage.fillAmount = _targetFill;

            if (delayedFillImage != null)
                delayedFillImage.fillAmount = _delayedFill;

            UpdateHealthLabel(boss.CurrentHealth, boss.MaxHealth);
            SetVisible(true);
        }

        private void HandleHealthChanged(int current, int max)
        {
            if (_boss == null || max <= 0)
                return;

            _targetFill = Mathf.Clamp01((float)current / max);

            if (fillImage != null)
                fillImage.fillAmount = _targetFill;

            UpdateHealthLabel(current, max);
            _flash = 1f;
        }

        private void UpdateHealthLabel(int current, int max)
        {
            if (healthLabel != null)
                healthLabel.text = $"{Mathf.Max(0, current)} / {max}";
        }

        private void HandleBossDefeated(EnemyHealth boss)
        {
            if (boss != _boss)
                return;

            if (_boss != null)
                _boss.OnHealthChanged -= HandleHealthChanged;

            _boss = null;
            _targetFill = 0f;

            if (fillImage != null)
                fillImage.fillAmount = 0f;

            SetVisible(false);
        }

        private void Update()
        {
            if (delayedFillImage != null)
            {
                _delayedFill = Mathf.MoveTowards(
                    _delayedFill, _targetFill, delayedSpeed * Time.unscaledDeltaTime);
                delayedFillImage.fillAmount = _delayedFill;
            }

            if (flashOverlay != null)
            {
                _flash = Mathf.MoveTowards(_flash, 0f, Time.unscaledDeltaTime * 6f);
                flashOverlay.color = new Color(1f, 1f, 1f, _flash * 0.22f);
            }

            if (barRoot != null)
            {
                float pulse = 1f + Mathf.Sin(Time.unscaledTime * 2.6f) * 0.006f;
                barRoot.localScale = new Vector3(pulse, pulse, 1f);
            }
        }

        private void SetVisible(bool visible)
        {
            if (_visibilityRoutine != null)
                StopCoroutine(_visibilityRoutine);

            _visibilityRoutine = StartCoroutine(VisibilityRoutine(visible));
        }

        private IEnumerator VisibilityRoutine(bool visible)
        {
            float from = canvasGroup.alpha;
            float to = visible ? 1f : 0f;
            float duration = visible ? showDuration : hideDuration;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                canvasGroup.alpha = Mathf.Lerp(from, to, t * t * (3f - 2f * t));
                yield return null;
            }

            canvasGroup.alpha = to;
            _visibilityRoutine = null;
        }
    }
}
