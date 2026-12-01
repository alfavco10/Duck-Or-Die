using System.Collections;
using DuckOrDie.CameraSystem;
using DuckOrDie.Combat;
using DuckOrDie.Core;
using DuckOrDie.Dungeon;
using DuckOrDie.Player;
using UnityEngine;

namespace DuckOrDie.Enemies
{
    public enum BossKind
    {
        Monstro,
        Duke,
        Larry,
        Gemini
    }

    /// <summary>
    /// Cerebro de jefe con cuatro arquetipos y habilidades propias:
    /// Monstro salta y lanza abanicos, el Duque se teletransporta y llama
    /// moscas, Larry embiste y Géminis se enfurece al 50% de vida.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(EnemyHealth))]
    public class BossBrain : MonoBehaviour
    {
        [Header("Identidad")]
        [SerializeField] private BossKind kind = BossKind.Monstro;
        [SerializeField, Min(0f)] private float moveSpeed = 1.7f;
        [SerializeField, Min(0f)] private float preferredRange = 4f;

        [Header("Ataques")]
        [SerializeField, Min(0.5f)] private float attackInterval = 3.2f;
        [SerializeField, Min(0.5f)] private float secondaryInterval = 2.2f;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField, Min(1f)] private float projectileSpeed = 5.5f;
        [SerializeField, Min(1)] private int projectileDamage = 1;
        [SerializeField, Min(1)] private int radialCount = 10;
        [SerializeField, Min(1)] private int spreadCount = 5;
        [SerializeField, Min(0f)] private float spreadAngle = 16f;

        [Header("Invocación")]
        [SerializeField] private GameObject minionPrefab;
        [SerializeField, Min(1)] private int minionCount = 2;

        [Header("Visual")]
        [SerializeField] private Transform visualPivot;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private GameObject slamEffectPrefab;

        /// <summary>Avisa al Animator cuando el jefe empieza una acción ofensiva.</summary>
        public event System.Action Attacked;

        private Rigidbody2D _rb;
        private EnemyHealth _health;
        private Transform _player;
        private Vector3 _baseVisualScale;
        private Vector3 _baseVisualPosition;
        private Color _baseColor = Color.white;

        private float _attackTimer;
        private float _secondaryTimer;
        private bool _attacking;
        private bool _enraged;
        private bool _dead;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _health = GetComponent<EnemyHealth>();

            if (visualPivot == null)
                visualPivot = transform;

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            _baseVisualScale = visualPivot.localScale;
            _baseVisualPosition = visualPivot.localPosition;

            if (spriteRenderer != null)
                _baseColor = spriteRenderer.color;

            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
        }

        private void Start()
        {
            FindPlayer();
            _attackTimer = 1.8f;
            _secondaryTimer = 2.4f;

            if (_health != null)
            {
                _health.OnHealthChanged += HandleHealthChanged;
                _health.OnDied += HandleDied;
            }
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.OnHealthChanged -= HandleHealthChanged;
                _health.OnDied -= HandleDied;
            }
        }

        private void FindPlayer()
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player != null)
                _player = player.transform;
        }

        private void Update()
        {
            if (Time.timeScale <= 0f || _dead)
                return;

            if (_health == null || !_health.IsAlive)
                return;

            if (_player == null)
            {
                FindPlayer();
                if (_player == null)
                    return;
            }

            Vector2 toPlayer = (Vector2)_player.position - (Vector2)transform.position;
            float distance = toPlayer.magnitude;
            Vector2 direction = distance > 0.01f ? toPlayer / distance : Vector2.down;

            UpdateFacing(direction);
            BobVisual();

            if (!_attacking)
                Move(direction, distance);

            _attackTimer -= Time.deltaTime;
            _secondaryTimer -= Time.deltaTime;

            if (_attackTimer <= 0f && !_attacking)
                StartCoroutine(MainAttack(direction, distance));

            if (_secondaryTimer <= 0f && !_attacking)
            {
                _secondaryTimer = secondaryInterval + Random.Range(-0.2f, 0.3f);
                FireSpread(direction, kind == BossKind.Monstro ? 3 : 4, spreadAngle);
            }
        }

        private void FixedUpdate()
        {
            if (_rb == null)
                return;

            if (_health == null || !_health.IsAlive || Time.timeScale <= 0f)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            _rb.linearVelocity = Vector2.zero + _health.ExternalVelocity;

            if (_attacking && kind == BossKind.Larry)
                _rb.linearVelocity = GetLarryDashVelocity() + _health.ExternalVelocity;
            else if (!_attacking)
                _rb.linearVelocity = GetMoveVelocity() + _health.ExternalVelocity;
        }

        private Vector2 _moveVelocity;

        private void Move(Vector2 direction, float distance)
        {
            float speed = _enraged ? moveSpeed * 1.45f : moveSpeed;

            switch (kind)
            {
                case BossKind.Duke:
                    // Flota alrededor del jugador sin acercarse demasiado.
                    _moveVelocity = distance > preferredRange
                        ? direction * speed
                        : new Vector2(-direction.y, direction.x) * speed * 0.65f;
                    break;

                case BossKind.Gemini:
                    _moveVelocity = distance > 2.2f ? direction * speed : Vector2.zero;
                    break;

                default:
                    _moveVelocity = distance > preferredRange * 0.8f ? direction * speed : Vector2.zero;
                    break;
            }
        }

        private Vector2 GetMoveVelocity() => _moveVelocity;

        private Vector2 _larryDashVelocity;

        private Vector2 GetLarryDashVelocity() => _larryDashVelocity;

        private IEnumerator MainAttack(Vector2 direction, float distance)
        {
            _attacking = true;
            _attackTimer = attackInterval + Random.Range(-0.25f, 0.4f);
            Attacked?.Invoke();

            switch (kind)
            {
                case BossKind.Monstro:
                    yield return MonstroJump(direction);
                    break;
                case BossKind.Duke:
                    yield return DukeTeleport(direction);
                    break;
                case BossKind.Larry:
                    yield return LarryCharge(direction);
                    break;
                case BossKind.Gemini:
                    yield return GeminiBurst(direction);
                    break;
            }

            _attacking = false;
            ResetVisual();
        }

        // ---------------- MONSTRO ----------------

        private IEnumerator MonstroJump(Vector2 direction)
        {
            // Anticipación: se aplasta y se detiene.
            float windup = 0.45f;
            float t = 0f;
            while (t < windup)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / windup);
                if (visualPivot != null)
                {
                    visualPivot.localScale = new Vector3(
                        _baseVisualScale.x * (1f + k * 0.18f),
                        _baseVisualScale.y * (1f - k * 0.22f),
                        _baseVisualScale.z);
                }
                yield return null;
            }

            Vector2 start = _rb.position;
            Vector2 target = _player != null ? (Vector2)_player.position : start + direction * 2f;
            target = ClampToRoom(target, start);
            float jumpTime = 0.42f;
            t = 0f;

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.EnemyShoot, 0.5f, 0.65f);

            while (t < jumpTime)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / jumpTime);
                _rb.MovePosition(Vector2.Lerp(start, target, k));

                if (visualPivot != null)
                {
                    float arc = Mathf.Sin(k * Mathf.PI) * 0.85f;
                    visualPivot.localPosition = _baseVisualPosition + Vector3.up * arc;
                    visualPivot.localScale = new Vector3(
                        _baseVisualScale.x * (1f - Mathf.Sin(k * Mathf.PI) * 0.12f),
                        _baseVisualScale.y * (1f + Mathf.Sin(k * Mathf.PI) * 0.18f),
                        _baseVisualScale.z);
                }

                yield return null;
            }

            _rb.MovePosition(target);
            if (slamEffectPrefab != null)
                Instantiate(slamEffectPrefab, target, Quaternion.identity);

            CameraController.Shake(0.38f, 0.3f);
            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.BossSlam, 1f);

            FireRadial(radialCount, Random.Range(0f, 360f));
            yield return new WaitForSeconds(0.55f);
        }

        // ---------------- DUQUE ----------------

        private IEnumerator DukeTeleport(Vector2 direction)
        {
            // Desaparece.
            float t = 0f;
            while (t < 0.22f)
            {
                t += Time.deltaTime;
                SetAlpha(Mathf.Lerp(1f, 0f, t / 0.22f));
                yield return null;
            }

            Vector2 playerPosition = _player != null ? (Vector2)_player.position : _rb.position;
            Vector2 offset = Random.insideUnitCircle.normalized * Random.Range(2.5f, 3.6f);
            Vector2 target = ClampToRoom(playerPosition + offset, _rb.position);

            _rb.position = target;
            transform.position = target;

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.BossSlam, 0.45f, 1.4f);

            Vector2 aim = _player != null ? ((Vector2)_player.position - target).normalized : direction;
            FireSpread(aim, spreadCount, spreadAngle);
            SpawnMinions();

            // Reaparece.
            t = 0f;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                SetAlpha(Mathf.Lerp(0f, 1f, t / 0.3f));
                yield return null;
            }

            SetAlpha(1f);
            yield return new WaitForSeconds(0.55f);
        }

        // ---------------- LARRY ----------------

        private IEnumerator LarryCharge(Vector2 direction)
        {
            float t = 0f;
            while (t < 0.45f)
            {
                t += Time.deltaTime;
                float pulse = 1f + Mathf.PingPong(t * 18f, 0.15f);
                if (visualPivot != null)
                {
                    visualPivot.localScale = new Vector3(
                        _baseVisualScale.x * pulse,
                        _baseVisualScale.y * pulse,
                        _baseVisualScale.z);
                }
                yield return null;
            }

            Vector2 chargeDirection = direction;
            _larryDashVelocity = chargeDirection * (moveSpeed * 8f);

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.BossSlam, 0.6f, 0.9f);

            float dashTime = 0.7f;
            t = 0f;
            float shotTimer = 0f;

            while (t < dashTime)
            {
                t += Time.deltaTime;
                shotTimer += Time.deltaTime;

                if (shotTimer >= 0.16f)
                {
                    shotTimer = 0f;
                    SpawnProjectile(chargeDirection);
                }

                yield return null;
            }

            _larryDashVelocity = Vector2.zero;
            yield return new WaitForSeconds(0.7f);
        }

        // ---------------- GÉMINIS ----------------

        private IEnumerator GeminiBurst(Vector2 direction)
        {
            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                if (visualPivot != null)
                {
                    float scale = 1f + Mathf.Sin(t * 30f) * 0.08f;
                    visualPivot.localScale = _baseVisualScale * scale;
                }
                yield return null;
            }

            int count = _enraged ? radialCount + 4 : radialCount;
            FireRadial(count, Random.Range(0f, 360f));
            FireSpread(direction, spreadCount, spreadAngle);
            yield return new WaitForSeconds(0.5f);
        }

        private void HandleHealthChanged(int current, int max)
        {
            if (kind != BossKind.Gemini || _enraged || max <= 0)
                return;

            if (current <= max * 0.5f)
            {
                _enraged = true;
                _attackTimer = Mathf.Min(_attackTimer, 0.6f);

                if (visualPivot != null)
                    visualPivot.localScale = _baseVisualScale * 1.14f;

                SpawnMinions();

                if (AudioManager.HasInstance)
                    AudioManager.Instance.PlaySfx(Sfx.BossSlam, 0.8f, 0.8f);
            }
        }

        private void HandleDied(EnemyHealth health)
        {
            _dead = true;
            _attacking = false;
            _moveVelocity = Vector2.zero;
            _larryDashVelocity = Vector2.zero;
        }

        // ---------------- UTILIDADES ----------------

        private void FireSpread(Vector2 direction, int count, float angleStep)
        {
            if (projectilePrefab == null)
                return;

            Attacked?.Invoke();
            float total = angleStep * (count - 1);
            float start = -total * 0.5f;

            for (int i = 0; i < count; i++)
                SpawnProjectile(Rotate(direction, start + angleStep * i));

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.EnemyShoot, 0.55f, 0.8f);
        }

        private void FireRadial(int count, float offset)
        {
            if (projectilePrefab == null)
                return;

            for (int i = 0; i < count; i++)
            {
                float angle = offset + i * 360f / Mathf.Max(1, count);
                Vector2 direction = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad),
                    Mathf.Sin(angle * Mathf.Deg2Rad));
                SpawnProjectile(direction);
            }

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.EnemyShoot, 0.65f, 0.75f);
        }

        private void SpawnProjectile(Vector2 direction)
        {
            Vector3 spawn = transform.position + (Vector3)(direction * 0.9f);
            GameObject instance = Instantiate(
                projectilePrefab,
                spawn,
                Quaternion.identity,
                transform.parent);

            Projectile projectile = instance.GetComponent<Projectile>();
            if (projectile == null)
            {
                Destroy(instance);
                return;
            }

            projectile.Launch(direction, projectileSpeed, 16f, projectileDamage, gameObject);
        }

        private void SpawnMinions()
        {
            if (minionPrefab == null)
                return;

            Room room = GetComponentInParent<Room>();

            for (int i = 0; i < minionCount; i++)
            {
                float angle = i * Mathf.PI * 2f / Mathf.Max(1, minionCount);
                Vector3 position = transform.position + new Vector3(
                    Mathf.Cos(angle), Mathf.Sin(angle), 0f) * 1.1f;

                if (room != null)
                    room.SpawnMinion(minionPrefab, position);
                else
                    Instantiate(minionPrefab, position, Quaternion.identity, transform.parent);
            }
        }

        private Vector2 ClampToRoom(Vector2 position, Vector2 fallback)
        {
            Room room = GetComponentInParent<Room>();
            if (room == null)
                return position;

            Rect bounds = room.WorldBounds;
            return new Vector2(
                Mathf.Clamp(position.x, bounds.xMin + 1.2f, bounds.xMax - 1.2f),
                Mathf.Clamp(position.y, bounds.yMin + 1.2f, bounds.yMax - 1.2f));
        }

        private void UpdateFacing(Vector2 direction)
        {
            if (visualPivot == null || Mathf.Abs(direction.x) < 0.05f)
                return;

            float sign = Mathf.Sign(direction.x);
            visualPivot.localScale = new Vector3(
                Mathf.Abs(_baseVisualScale.x) * sign,
                Mathf.Abs(visualPivot.localScale.y),
                _baseVisualScale.z);
        }

        private void BobVisual()
        {
            if (visualPivot == null || _attacking)
                return;

            float bob = Mathf.Sin(Time.time * 2.2f + GetHashCode()) * 0.06f;
            visualPivot.localPosition = _baseVisualPosition + Vector3.up * bob;
        }

        private void ResetVisual()
        {
            if (visualPivot == null)
                return;

            visualPivot.localPosition = _baseVisualPosition;
            visualPivot.localScale = new Vector3(
                Mathf.Abs(_baseVisualScale.x) * Mathf.Sign(visualPivot.localScale.x),
                _baseVisualScale.y,
                _baseVisualScale.z);
        }

        private void SetAlpha(float alpha)
        {
            if (spriteRenderer == null)
                return;

            Color color = _baseColor;
            color.a = alpha;
            spriteRenderer.color = color;
        }

        private Vector2 Rotate(Vector2 direction, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            return new Vector2(
                direction.x * cos - direction.y * sin,
                direction.x * sin + direction.y * cos).normalized;
        }
    }
}
