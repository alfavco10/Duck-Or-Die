using System.Collections;
using DuckOrDie.Core;
using UnityEngine;

namespace DuckOrDie.Player
{
    /// <summary>
    /// Animación procedural del jugador: balanceo al caminar, inclinación,
    /// squash al disparar/recibir daño y muerte con giro. No usa Animator ni
    /// spritesheets, así que funciona con el arte generado por código.
    /// </summary>
    public class PlayerVisualAnimator : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private Transform visual;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private DuckAnimatorDriver duckAnimator;

        [Header("Caminar")]
        [SerializeField, Min(0f)] private float bobHeight = 0.055f;
        [SerializeField, Min(0f)] private float bobSpeed = 11f;
        [SerializeField, Min(0f)] private float walkTilt = 7f;
        [SerializeField, Min(0.01f)] private float tiltLerp = 12f;

        [Header("Apuntado")]
        [Tooltip("Giro máximo del cuerpo hacia arriba/abajo al apuntar.")]
        [SerializeField, Range(0f, 90f)] private float aimTilt = 50f;
        [SerializeField, Min(0.01f)] private float aimTiltLerp = 14f;

        [Header("Squash")]
        [SerializeField, Min(0f)] private float kickScale = 0.14f;
        [SerializeField, Min(0.01f)] private float kickRecovery = 12f;
        [SerializeField, Min(0f)] private float damageSquash = 0.25f;

        [Header("Muerte")]
        [SerializeField, Min(0.1f)] private float deathDuration = 1.1f;

        private Vector3 _baseLocalPosition;
        private Vector3 _baseScale;
        private float _facing = 1f;
        private float _bobPhase;
        private float _tilt;
        private float _aimTilt;
        private float _aimTiltTarget;
        private float _kick;
        private float _squash;
        private Vector2 _kickDirection;
        private bool _dead;
        private Coroutine _deathRoutine;
        private Color _baseColor = Color.white;

        private void Awake()
        {
            if (visual == null)
                visual = transform;

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            if (body == null)
                body = GetComponentInParent<Rigidbody2D>();

            if (duckAnimator == null)
                duckAnimator = GetComponent<DuckAnimatorDriver>();

            _baseLocalPosition = visual.localPosition;
            _baseScale = visual.localScale;

            if (spriteRenderer != null)
                _baseColor = spriteRenderer.color;
        }

        private void Start()
        {
            if (GameManager.HasInstance)
            {
                GameManager.Instance.OnDamageTaken += HandleDamage;
                GameManager.Instance.OnPlayerDied += HandleDeath;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.HasInstance)
            {
                GameManager.Instance.OnDamageTaken -= HandleDamage;
                GameManager.Instance.OnPlayerDied -= HandleDeath;
            }
        }

        public void SetFacing(float horizontal)
        {
            if (Mathf.Abs(horizontal) > 0.05f)
                _facing = Mathf.Sign(horizontal);
        }

        /// <summary>
        /// Orienta el pato hacia la dirección de apuntado: voltea a izquierda/derecha
        /// y ladea el cuerpo hacia arriba/abajo para que nunca quede estático.
        /// </summary>
        public void SetAimDirection(Vector2 aim)
        {
            if (aim.sqrMagnitude < 0.0001f)
                return;

            if (Mathf.Abs(aim.x) > 0.05f)
                _facing = Mathf.Sign(aim.x);

            // El sprite mira a la derecha por defecto. Al voltearlo, el signo del
            // giro se invierte para que el pico apunte hacia el objetivo.
            _aimTiltTarget = aim.normalized.y * aimTilt * _facing;
        }

        /// <summary>Empujón visual al disparar o golpear (dirección del retroceso).</summary>
        public void Kick(Vector2 direction)
        {
            if (_dead)
                return;

            _kick = 1f;
            _kickDirection = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.down;

            if (duckAnimator != null)
                duckAnimator.PlayShoot();
        }

        private void HandleDamage(int amount)
        {
            if (_dead)
                return;

            _squash = damageSquash;
            _kick = 1f;
            _kickDirection = Vector2.down;

            if (duckAnimator != null)
                duckAnimator.PlayHurt();
        }

        private void HandleDeath()
        {
            if (_dead)
                return;

            _dead = true;

            if (duckAnimator != null)
                duckAnimator.PlayDeath();

            if (_deathRoutine != null)
                StopCoroutine(_deathRoutine);
            _deathRoutine = StartCoroutine(DeathRoutine());
        }

        private void LateUpdate()
        {
            if (visual == null)
                return;

            if (_dead)
                return;

            float speed = body != null ? body.linearVelocity.magnitude : 0f;
            bool moving = speed > 0.15f;

            if (moving)
                _bobPhase += Time.deltaTime * bobSpeed * Mathf.Clamp(speed / 6f, 0.4f, 1.4f);

            float bob = moving ? Mathf.Abs(Mathf.Sin(_bobPhase)) * bobHeight : Mathf.Sin(Time.time * 2.4f) * bobHeight * 0.35f;
            float targetTilt = moving ? Mathf.Sin(_bobPhase) * walkTilt : 0f;

            _tilt = Mathf.Lerp(_tilt, targetTilt, 1f - Mathf.Exp(-tiltLerp * Time.deltaTime));
            _aimTilt = Mathf.Lerp(_aimTilt, _aimTiltTarget, 1f - Mathf.Exp(-aimTiltLerp * Time.deltaTime));

            _kick = Mathf.MoveTowards(_kick, 0f, kickRecovery * Time.deltaTime);
            _squash = Mathf.MoveTowards(_squash, 0f, 5f * Time.deltaTime);

            Vector2 recoil = _kickDirection * (_kick * kickScale);
            visual.localPosition = _baseLocalPosition + new Vector3(recoil.x, bob + recoil.y, 0f);
            visual.localRotation = Quaternion.Euler(0f, 0f, _aimTilt + _tilt);

            float stretch = 1f + _kick * 0.08f;
            float width = 1f + _squash;
            float height = 1f - _squash * 0.7f;

            visual.localScale = new Vector3(
                _baseScale.x * _facing * width * stretch,
                _baseScale.y * height / stretch,
                _baseScale.z);
        }

        private IEnumerator DeathRoutine()
        {
            float elapsed = 0f;
            Color color = spriteRenderer != null ? spriteRenderer.color : _baseColor;
            Vector3 startScale = visual.localScale;

            while (elapsed < deathDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / deathDuration);

                visual.localRotation = Quaternion.Euler(0f, 0f, t * 360f);
                visual.localScale = Vector3.Lerp(startScale, startScale * 0.25f, t);
                visual.localPosition = _baseLocalPosition + Vector3.up * (t * 0.5f);

                if (spriteRenderer != null)
                {
                    color.a = 1f - t;
                    spriteRenderer.color = color;
                }

                yield return null;
            }

            visual.gameObject.SetActive(false);
        }
    }
}
