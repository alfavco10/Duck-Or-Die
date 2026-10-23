using System;
using System.Collections;
using DuckOrDie.CameraSystem;
using DuckOrDie.Core;
using UnityEngine;

namespace DuckOrDie.Enemies
{
    /// <summary>
    /// Vida de enemigo. Implementa IDamageable, avisa a la sala al morir,
    /// reproduce feedback y expone eventos para la barra de vida del jefe.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyHealth : MonoBehaviour, IDamageable
    {
        [Header("Vida")]
        [SerializeField, Min(1)] private int maxHealth = 6;

        [Header("Jefe")]
        [SerializeField] private bool isBoss;
        [SerializeField] private string displayName = "JEFE";

        [Header("Feedback")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color hitFlashColor = Color.white;
        [SerializeField, Min(0.01f)] private float hitFlashDuration = 0.08f;
        [SerializeField] private GameObject deathEffectPrefab;

        [Header("Muerte")]
        [SerializeField] private bool destroyOnDeath = true;
        [SerializeField, Min(0f)] private float deathAnimationTime = 0.28f;

        [Header("Knockback")]
        [SerializeField, Min(0f)] private float knockbackDecay = 20f;

        private int _currentHealth;
        private Rigidbody2D _rb;
        private Vector2 _externalVelocity;
        private Color _baseColor = Color.white;
        private Coroutine _flashRoutine;
        private bool _dead;

        public event Action<EnemyHealth> OnDied;
        public event Action<int, int> OnHealthChanged;

        public static event Action<EnemyHealth> BossSpawned;
        public static event Action<EnemyHealth> BossDefeated;

        public bool IsAlive => !_dead && _currentHealth > 0;
        public bool IsBoss => isBoss;
        public string DisplayName => displayName;
        public int CurrentHealth => _currentHealth;
        public int MaxHealth => maxHealth;
        public Vector2 ExternalVelocity => _externalVelocity;

        private void Awake()
        {
            _currentHealth = maxHealth;
            _rb = GetComponent<Rigidbody2D>();

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            if (spriteRenderer != null)
                _baseColor = spriteRenderer.color;

            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
        }

        private void Start()
        {
            if (isBoss)
                BossSpawned?.Invoke(this);
        }

        private void FixedUpdate()
        {
            if (_externalVelocity.sqrMagnitude > 0.0001f)
            {
                _externalVelocity = Vector2.MoveTowards(
                    _externalVelocity,
                    Vector2.zero,
                    knockbackDecay * Time.fixedDeltaTime);
            }
        }

        /// <summary>Multiplica la vida al entrar a un piso más profundo.</summary>
        public void ApplyFloorScaling(float multiplier)
        {
            if (_dead || multiplier <= 0f)
                return;

            int newMax = Mathf.Max(1, Mathf.RoundToInt(maxHealth * multiplier));
            if (newMax == maxHealth)
                return;

            maxHealth = newMax;
            _currentHealth = maxHealth;
            OnHealthChanged?.Invoke(_currentHealth, maxHealth);
        }

        public void TakeDamage(DamageInfo damage)
        {
            if (!IsAlive || damage.Amount <= 0)
                return;

            _currentHealth = Mathf.Max(0, _currentHealth - damage.Amount);
            _externalVelocity = damage.Direction * damage.Knockback;

            if (spriteRenderer != null && hitFlashDuration > 0f)
            {
                if (_flashRoutine != null)
                    StopCoroutine(_flashRoutine);

                _flashRoutine = StartCoroutine(FlashRoutine());
            }

            OnHealthChanged?.Invoke(_currentHealth, maxHealth);

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(
                    isBoss ? Sfx.BossHurt : Sfx.EnemyHit,
                    isBoss ? 0.55f : 0.45f,
                    UnityEngine.Random.Range(0.94f, 1.06f));

            if (isBoss)
                CameraController.Shake(0.08f, 0.05f);

            if (_currentHealth <= 0)
                Die();
        }

        private IEnumerator FlashRoutine()
        {
            spriteRenderer.color = hitFlashColor;
            yield return new WaitForSeconds(hitFlashDuration);

            if (spriteRenderer != null)
                spriteRenderer.color = _baseColor;

            _flashRoutine = null;
        }

        private void Die()
        {
            if (_dead)
                return;

            _dead = true;
            _currentHealth = 0;

            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
                _flashRoutine = null;
            }

            if (spriteRenderer != null)
                spriteRenderer.color = _baseColor;

            if (GameManager.HasInstance)
                GameManager.Instance.RegisterKill();

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(isBoss ? Sfx.BossDie : Sfx.EnemyDie, isBoss ? 1f : 0.55f);

            if (isBoss)
            {
                CameraController.Shake(0.6f, 0.35f);
                BossDefeated?.Invoke(this);
            }

            if (deathEffectPrefab != null)
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);

            Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
            foreach (Collider2D col in colliders)
                col.enabled = false;

            OnDied?.Invoke(this);

            if (destroyOnDeath)
                StartCoroutine(DeathRoutine());
            else
                gameObject.SetActive(false);
        }

        private IEnumerator DeathRoutine()
        {
            float elapsed = 0f;
            Vector3 startScale = transform.localScale;
            Color color = spriteRenderer != null ? spriteRenderer.color : _baseColor;

            while (elapsed < deathAnimationTime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / deathAnimationTime);

                transform.localScale = startScale * (1f + 0.25f * t);
                transform.localRotation = Quaternion.Euler(0f, 0f, t * 30f);

                if (spriteRenderer != null)
                {
                    color.a = _baseColor.a * (1f - t);
                    spriteRenderer.color = color;
                }

                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
