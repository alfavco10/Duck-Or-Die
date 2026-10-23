using System.Collections;
using DuckOrDie.CameraSystem;
using DuckOrDie.Core;
using UnityEngine;

namespace DuckOrDie.Player
{
    /// <summary>
    /// Movimiento top-down con Rigidbody2D (sin gravedad), aceleración/desaceleración
    /// suaves, knockback modular e i-frames visuales con parpadeo alfa.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerController : MonoBehaviour, IDamageable
    {
        [Header("Movimiento")]
        [SerializeField, Min(0f)] private float acceleration = 60f;
        [SerializeField, Min(0f)] private float deceleration = 80f;

        [Header("Knockback")]
        [SerializeField, Min(0f)] private float knockbackDecay = 18f;
        [SerializeField, Range(0f, 1f)] private float inputDuringKnockback = 0.35f;
        [SerializeField, Min(0f)] private float knockbackControlLock = 0.12f;
        [SerializeField, Min(0f)] private float defaultKnockbackForce = 8f;

        [Header("Invulnerabilidad (i-frames)")]
        [SerializeField, Min(0.01f)] private float invulnerabilityDuration = 1f;
        [SerializeField, Min(0.01f)] private float flashInterval = 0.08f;
        [SerializeField, Range(0f, 1f)] private float flashAlpha = 0.25f;

        [Header("Referencias")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        private Rigidbody2D _rb;
        private PlayerInputHandler _input;
        private Vector2 _moveVelocity;
        private Vector2 _knockbackVelocity;
        private float _knockbackLockTimer;
        private bool _isInvulnerable;
        private bool _isDead;
        private Coroutine _flashRoutine;
        private Color _baseColor = Color.white;

        public bool IsAlive => !_isDead && (!GameManager.HasInstance || !GameManager.Instance.IsDead);
        public bool IsInvulnerable => _isInvulnerable;
        public Vector2 LastMoveDirection { get; private set; } = Vector2.down;
        public Vector2 MoveVelocity => _moveVelocity;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _input = GetComponent<PlayerInputHandler>();

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            if (spriteRenderer != null)
                _baseColor = spriteRenderer.color;

            // Configuración defensiva: el prefab debería tener esto igualmente.
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
        }

        private void Start()
        {
            if (GameManager.HasInstance)
                GameManager.Instance.OnPlayerDied += HandleDeath;
        }

        private void OnDestroy()
        {
            if (GameManager.HasInstance)
                GameManager.Instance.OnPlayerDied -= HandleDeath;
        }

        private void FixedUpdate()
        {
            if (_isDead)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            float speed = PlayerStats.HasInstance ? PlayerStats.Instance.MoveSpeed : 6f;
            Vector2 desired = _input.Move * speed;

            if (_knockbackLockTimer > 0f)
            {
                desired *= inputDuringKnockback;
                _knockbackLockTimer -= Time.fixedDeltaTime;
            }

            if (desired.sqrMagnitude > 0.001f)
                LastMoveDirection = desired.normalized;

            float rate = desired.sqrMagnitude > 0.001f ? acceleration : deceleration;
            _moveVelocity = Vector2.MoveTowards(_moveVelocity, desired, rate * Time.fixedDeltaTime);
            _knockbackVelocity = Vector2.MoveTowards(_knockbackVelocity, Vector2.zero, knockbackDecay * Time.fixedDeltaTime);

            _rb.linearVelocity = _moveVelocity + _knockbackVelocity;
        }

        // ---------------- DAÑO ----------------

        public void TakeDamage(DamageInfo damage)
        {
            if (!IsAlive || _isInvulnerable || damage.Amount <= 0)
                return;

            bool applied = !GameManager.HasInstance || GameManager.Instance.TakeDamage(damage.Amount);

            if (!applied)
                return;

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.PlayerHurt, 0.9f);

            CameraController.Shake(0.22f, 0.16f);

            float force = damage.Knockback > 0f ? damage.Knockback : defaultKnockbackForce;
            ApplyKnockback(damage.Direction, force);

            if (!GameManager.HasInstance || !GameManager.Instance.IsDead)
                StartInvulnerability(invulnerabilityDuration);
        }

        /// <summary>
        /// Añade una fuerza de empuje que se disipa suavemente.
        /// </summary>
        public void ApplyKnockback(Vector2 direction, float force)
        {
            if (force <= 0f || direction.sqrMagnitude < 0.0001f)
                return;

            _knockbackVelocity += direction.normalized * force;
            _knockbackLockTimer = knockbackControlLock;
        }

        private void StartInvulnerability(float duration)
        {
            if (_flashRoutine != null)
                StopCoroutine(_flashRoutine);

            _flashRoutine = StartCoroutine(InvulnerabilityRoutine(Mathf.Max(0.1f, duration)));
        }

        /// <summary>Invulnerabilidad temporal usada por objetos activos (La Biblia).</summary>
        public void GrantInvincibility(float duration)
        {
            if (!IsAlive)
                return;

            StartInvulnerability(duration);
        }

        private IEnumerator InvulnerabilityRoutine(float duration)
        {
            _isInvulnerable = true;

            float elapsed = 0f;
            bool visible = false;

            while (elapsed < duration)
            {
                visible = !visible;
                SetSpriteAlpha(visible ? _baseColor.a : flashAlpha);
                yield return new WaitForSeconds(flashInterval);
                elapsed += flashInterval;
            }

            SetSpriteAlpha(_baseColor.a);
            _isInvulnerable = false;
            _flashRoutine = null;
        }

        private void SetSpriteAlpha(float alpha)
        {
            if (spriteRenderer == null)
                return;

            Color color = _baseColor;
            color.a = alpha;
            spriteRenderer.color = color;
        }

        private void HandleDeath()
        {
            if (_isDead)
                return;

            _isDead = true;

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.PlayerDie, 1f);

            CameraController.Shake(0.45f, 0.28f);

            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
                _flashRoutine = null;
            }

            _isInvulnerable = false;
            SetSpriteAlpha(_baseColor.a);
            _rb.linearVelocity = Vector2.zero;
        }

        /// <summary>
        /// Usado por las puertas para teletransportar al jugador sin arrastrar velocidad.
        /// </summary>
        public void TeleportTo(Vector2 position)
        {
            _moveVelocity = Vector2.zero;
            _knockbackVelocity = Vector2.zero;
            _knockbackLockTimer = 0f;

            _rb.position = position;
            _rb.linearVelocity = Vector2.zero;
            transform.position = position;
        }
    }
}
