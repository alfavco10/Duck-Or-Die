using System.Collections;
using DuckOrDie.CameraSystem;
using DuckOrDie.Combat;
using DuckOrDie.Core;
using DuckOrDie.Dungeon;
using DuckOrDie.Player;
using UnityEngine;

namespace DuckOrDie.Enemies
{
    public enum EnemyPattern
    {
        Chaser,
        Erratic,
        Shooter,
        Radial,
        Hopper,
        Charger,
        Orbiter,
        Exploder,
        Splitter,
        Ghost,
        Turret,
        Peek
    }

    /// <summary>
    /// IA modular de enemigos inspirada en los patrones de The Binding of Isaac.
    /// Un solo componente cubre varios comportamientos; cada prefab elige su
    /// patrón y ajusta velocidad, cadencia y proyectiles.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(EnemyHealth))]
    public class EnemyBrain : MonoBehaviour
    {
        [Header("Identidad")]
        [SerializeField] private EnemyPattern pattern = EnemyPattern.Chaser;
        [SerializeField, Min(1)] private int minFloor = 1;

        [Header("Movimiento")]
        [SerializeField, Min(0f)] private float moveSpeed = 2.5f;
        [SerializeField, Min(0f)] private float stopDistance = 0.8f;
        [SerializeField, Min(0f)] private float preferredRange = 4.5f;
        [SerializeField, Min(0f)] private float erraticChangeInterval = 0.55f;

        [Header("Disparo")]
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField, Min(1f)] private float projectileSpeed = 6f;
        [SerializeField, Min(1)] private int projectileDamage = 1;
        [SerializeField, Min(0.1f)] private float fireInterval = 2.2f;
        [SerializeField, Min(0f)] private float firstShotDelay = 1f;
        [SerializeField, Min(1)] private int volleyCount = 1;
        [SerializeField, Min(0f)] private float spreadAngle = 0f;
        [SerializeField, Min(1)] private int burstCount = 1;
        [SerializeField, Min(0f)] private float burstDelay = 0.12f;
        [SerializeField, Min(1)] private int radialCount = 8;
        [SerializeField, Min(0.05f)] private float windupTime = 0.16f;

        [Header("Especiales")]
        [SerializeField] private GameObject minionPrefab;
        [SerializeField, Min(1)] private int minionCount = 2;
        [SerializeField, Min(0.5f)] private float explodeRadius = 2.1f;
        [SerializeField, Min(1)] private int explodeDamage = 2;
        [SerializeField, Min(0.1f)] private float fuseTime = 0.75f;
        [SerializeField] private GameObject explosionEffectPrefab;
        [SerializeField] private LayerMask playerMask;

        [Header("Visual")]
        [SerializeField] private Transform visualPivot;
        [SerializeField] private SpriteRenderer spriteRenderer;

        private Rigidbody2D _rb;
        private EnemyHealth _health;
        private Transform _player;
        private Vector2 _desiredVelocity;
        private Vector2 _lockedDirection = Vector2.down;
        private Vector3 _baseVisualScale;
        private Color _baseColor = Color.white;
        private float _facingSign = 1f;

        private float _shootTimer;
        private float _wanderTimer;
        private float _stateTimer;
        private float _stateDuration;
        private Vector2 _wanderDirection = Vector2.down;

        private enum State
        {
            Idle,
            Windup,
            Dash,
            Recover,
            Fuse
        }

        private State _state = State.Idle;
        private bool _attacking;
        private bool _exploded;
        private bool _deathHandled;

        public int MinFloor => minFloor;

        /// <summary>Avisa al Animator cuando el enemigo empieza una acción ofensiva.</summary>
        public event System.Action Attacked;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _health = GetComponent<EnemyHealth>();

            if (visualPivot == null)
                visualPivot = transform;

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            _baseVisualScale = visualPivot.localScale;

            if (spriteRenderer != null)
                _baseColor = spriteRenderer.color;

            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
        }

        private void Start()
        {
            FindPlayer();
            _shootTimer = firstShotDelay;
            _wanderTimer = Random.Range(0.1f, erraticChangeInterval);
            _wanderDirection = Random.insideUnitCircle.normalized;

            if (_health != null)
                _health.OnDied += HandleDied;
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.OnDied -= HandleDied;
        }

        private void FindPlayer()
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player != null)
                _player = player.transform;
        }

        private void Update()
        {
            if (Time.timeScale <= 0f)
                return;

            if (_health == null || !_health.IsAlive)
            {
                _desiredVelocity = Vector2.zero;
                return;
            }

            if (_player == null)
            {
                FindPlayer();
                if (_player == null)
                    return;
            }

            Vector2 toPlayer = (Vector2)_player.position - (Vector2)transform.position;
            float distance = toPlayer.magnitude;
            Vector2 direction = distance > 0.01f ? toPlayer / distance : Vector2.down;

            _shootTimer -= Time.deltaTime;
            UpdateFacing(direction);

            switch (pattern)
            {
                case EnemyPattern.Chaser:
                    Chase(direction, distance);
                    break;

                case EnemyPattern.Erratic:
                    Erratic(direction, distance);
                    break;

                case EnemyPattern.Shooter:
                    Shooter(direction, distance);
                    break;

                case EnemyPattern.Radial:
                    Radial(direction, distance);
                    break;

                case EnemyPattern.Hopper:
                    Hopper(direction, distance);
                    break;

                case EnemyPattern.Charger:
                    Charger(direction, distance);
                    break;

                case EnemyPattern.Orbiter:
                    Orbiter(direction, distance);
                    break;

                case EnemyPattern.Exploder:
                    Exploder(direction, distance);
                    break;

                case EnemyPattern.Splitter:
                    Chase(direction, distance);
                    break;

                case EnemyPattern.Ghost:
                    Ghost(direction, distance);
                    break;

                case EnemyPattern.Turret:
                    Turret(direction);
                    break;

                case EnemyPattern.Peek:
                    Peek(direction, distance);
                    break;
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

            _rb.linearVelocity = _desiredVelocity + _health.ExternalVelocity;
        }

        // ---------------- PATRONES ----------------

        private void Chase(Vector2 direction, float distance)
        {
            _desiredVelocity = distance > stopDistance ? direction * moveSpeed : Vector2.zero;
        }

        private void Erratic(Vector2 direction, float distance)
        {
            _wanderTimer -= Time.deltaTime;
            if (_wanderTimer <= 0f)
            {
                _wanderTimer = Random.Range(erraticChangeInterval * 0.6f, erraticChangeInterval * 1.4f);
                Vector2 random = Random.insideUnitCircle.normalized;
                _wanderDirection = (random + direction * 0.65f).normalized;
            }

            _desiredVelocity = _wanderDirection * moveSpeed;
        }

        private void Shooter(Vector2 direction, float distance)
        {
            Vector2 tangent = new Vector2(-direction.y, direction.x) * Mathf.Sin(Time.time * 1.8f + GetHashCode());

            if (distance > preferredRange + 0.8f)
                _desiredVelocity = direction * moveSpeed;
            else if (distance < preferredRange - 0.8f)
                _desiredVelocity = -direction * moveSpeed;
            else
                _desiredVelocity = tangent * moveSpeed * 0.7f;

            if (_shootTimer <= 0f && !_attacking)
                StartCoroutine(ShootRoutine(direction, false));
        }

        private void Radial(Vector2 direction, float distance)
        {
            _desiredVelocity = distance > preferredRange
                ? direction * moveSpeed * 0.5f
                : Vector2.zero;

            if (_shootTimer <= 0f && !_attacking)
                StartCoroutine(ShootRoutine(direction, true));
        }

        private void Hopper(Vector2 direction, float distance)
        {
            UpdateStateTimer();

            switch (_state)
            {
                case State.Idle:
                    _desiredVelocity = Vector2.zero;
                    if (_stateTimer >= _stateDuration)
                    {
                        _lockedDirection = direction;
                        SetState(State.Dash, 0.32f);
                        Attacked?.Invoke();
                    }
                    break;

                case State.Dash:
                    _desiredVelocity = _lockedDirection * moveSpeed * 3.8f;
                    if (_stateTimer >= _stateDuration)
                        SetState(State.Idle, Random.Range(0.65f, 1.05f));
                    break;
            }
        }

        private void Charger(Vector2 direction, float distance)
        {
            UpdateStateTimer();

            switch (_state)
            {
                case State.Idle:
                    _desiredVelocity = distance > stopDistance ? direction * moveSpeed : Vector2.zero;
                    if (_stateTimer >= _stateDuration)
                    {
                        _lockedDirection = direction;
                        SetState(State.Windup, 0.42f);
                    }
                    break;

                case State.Windup:
                    _desiredVelocity = Vector2.zero;
                    PulseVisual(1f + Mathf.PingPong(Time.time * 14f, 0.14f));
                    if (_stateTimer >= _stateDuration)
                    {
                        SetState(State.Dash, 0.48f);
                        Attacked?.Invoke();
                        if (AudioManager.HasInstance)
                            AudioManager.Instance.PlaySfx(Sfx.EnemyShoot, 0.35f, 0.7f);
                    }
                    break;

                case State.Dash:
                    _desiredVelocity = _lockedDirection * moveSpeed * 6.5f;
                    if (_stateTimer >= _stateDuration)
                        SetState(State.Recover, 0.7f);
                    break;

                case State.Recover:
                    _desiredVelocity = Vector2.zero;
                    if (_stateTimer >= _stateDuration)
                        SetState(State.Idle, Random.Range(0.6f, 1.0f));
                    break;
            }
        }

        private void Orbiter(Vector2 direction, float distance)
        {
            Vector2 tangent = new Vector2(-direction.y, direction.x);
            float radial = distance > preferredRange + 0.5f ? 1f : (distance < preferredRange - 0.5f ? -1f : 0f);
            _desiredVelocity = (tangent + direction * radial).normalized * moveSpeed;

            if (_shootTimer <= 0f && !_attacking)
                StartCoroutine(ShootRoutine(direction, false));
        }

        private void Exploder(Vector2 direction, float distance)
        {
            if (_state == State.Fuse)
            {
                _stateTimer += Time.deltaTime;
                _desiredVelocity = Vector2.zero;
                PulseVisual(1f + Mathf.PingPong(Time.time * 18f, 0.18f));

                if (_stateTimer >= _stateDuration)
                    Explode();
                return;
            }

            _desiredVelocity = distance > stopDistance ? direction * moveSpeed : Vector2.zero;

            if (distance <= 1.35f)
                BeginFuse();
        }

        private void Ghost(Vector2 direction, float distance)
        {
            _desiredVelocity = distance > stopDistance ? direction * moveSpeed : Vector2.zero;

            if (spriteRenderer != null)
            {
                Color color = _baseColor;
                color.a = _baseColor.a * (0.55f + Mathf.Sin(Time.time * 3f + GetHashCode()) * 0.25f);
                spriteRenderer.color = color;
            }
        }

        private void Turret(Vector2 direction)
        {
            _desiredVelocity = Vector2.zero;

            if (visualPivot != null)
                visualPivot.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 0.8f) * 8f);

            if (_shootTimer <= 0f && !_attacking)
                StartCoroutine(ShootRoutine(direction, true));
        }

        private void Peek(Vector2 direction, float distance)
        {
            UpdateStateTimer();
            _desiredVelocity = Vector2.zero;

            switch (_state)
            {
                case State.Idle:
                    SetAlpha(0.22f);
                    if (_stateTimer >= _stateDuration)
                    {
                        SetState(State.Windup, 0.28f);
                        if (AudioManager.HasInstance)
                            AudioManager.Instance.PlaySfx(Sfx.EnemyShoot, 0.2f, 0.8f);
                    }
                    break;

                case State.Windup:
                    SetAlpha(1f);
                    if (_stateTimer >= _stateDuration)
                    {
                        FireVolley(direction, volleyCount, spreadAngle, 1, 0f, false);
                        SetState(State.Recover, 0.9f);
                    }
                    break;

                case State.Recover:
                    SetAlpha(1f);
                    if (_stateTimer >= _stateDuration)
                        SetState(State.Idle, Random.Range(1.0f, 1.5f));
                    break;
            }
        }

        // ---------------- DISPARO ----------------

        private IEnumerator ShootRoutine(Vector2 aimDirection, bool radial)
        {
            _attacking = true;
            _shootTimer = fireInterval + Random.Range(-0.2f, 0.35f);

            if (windupTime > 0f)
            {
                PulseVisual(1.12f);
                yield return new WaitForSeconds(windupTime);
            }

            if (_health != null && _health.IsAlive)
            {
                if (radial)
                    FireRadial(radialCount, Random.Range(0f, 360f));
                else
                    FireVolley(aimDirection, volleyCount, spreadAngle, burstCount, burstDelay, true);
            }

            _attacking = false;
        }

        private void FireVolley(
            Vector2 direction,
            int count,
            float spread,
            int bursts,
            float delay,
            bool playSound)
        {
            if (projectilePrefab == null)
                return;

            Attacked?.Invoke();
            StartCoroutine(VolleyRoutine(direction, count, spread, bursts, delay));

            if (playSound && AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.EnemyShoot, 0.32f, Random.Range(0.9f, 1.1f));
        }

        private IEnumerator VolleyRoutine(Vector2 direction, int count, float spread, int bursts, float delay)
        {
            for (int burst = 0; burst < bursts; burst++)
            {
                float totalSpread = spread * (count - 1);
                float start = -totalSpread * 0.5f;

                for (int i = 0; i < count; i++)
                {
                    float angle = start + spread * i;
                    Vector2 shotDirection = Rotate(direction, angle);
                    SpawnProjectile(shotDirection);
                }

                if (burst < bursts - 1 && delay > 0f)
                    yield return new WaitForSeconds(delay);
            }
        }

        private void FireRadial(int count, float angleOffset)
        {
            if (projectilePrefab == null)
                return;

            Attacked?.Invoke();

            for (int i = 0; i < count; i++)
            {
                float angle = angleOffset + i * 360f / Mathf.Max(1, count);
                Vector2 direction = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad),
                    Mathf.Sin(angle * Mathf.Deg2Rad));
                SpawnProjectile(direction);
            }

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.EnemyShoot, 0.4f, 0.85f);
        }

        private void SpawnProjectile(Vector2 direction)
        {
            Vector3 spawn = transform.position + (Vector3)(direction * 0.55f);
            Transform parent = transform.parent;

            GameObject instance = Instantiate(
                projectilePrefab,
                spawn,
                Quaternion.identity,
                parent != null ? parent : null);

            Projectile projectile = instance.GetComponent<Projectile>();
            if (projectile == null)
            {
                Destroy(instance);
                return;
            }

            projectile.Launch(direction, projectileSpeed, 14f, projectileDamage, gameObject);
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

        // ---------------- ESTADOS Y MUERTE ----------------

        private void SetState(State state, float duration)
        {
            _state = state;
            _stateDuration = Mathf.Max(0.05f, duration);
            _stateTimer = 0f;

            if (state != State.Windup)
                ResetVisualScale();
        }

        private void UpdateStateTimer()
        {
            _stateTimer += Time.deltaTime;
        }

        private void PulseVisual(float multiplier)
        {
            if (visualPivot != null)
            {
                visualPivot.localScale = new Vector3(
                    Mathf.Abs(_baseVisualScale.x) * _facingSign * multiplier,
                    _baseVisualScale.y * multiplier,
                    _baseVisualScale.z);
            }
        }

        private void ResetVisualScale()
        {
            if (visualPivot != null)
            {
                visualPivot.localScale = new Vector3(
                    Mathf.Abs(_baseVisualScale.x) * _facingSign,
                    _baseVisualScale.y,
                    _baseVisualScale.z);
            }
        }

        private void SetAlpha(float alpha)
        {
            if (spriteRenderer == null)
                return;

            Color color = _baseColor;
            color.a = alpha;
            spriteRenderer.color = color;
        }

        private void BeginFuse()
        {
            if (_state == State.Fuse)
                return;

            _state = State.Fuse;
            _stateDuration = fuseTime;
            _stateTimer = 0f;
            Attacked?.Invoke();
        }

        private void Explode()
        {
            if (_exploded)
                return;

            _exploded = true;
            _desiredVelocity = Vector2.zero;

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.Explosion, 0.8f);

            CameraController.Shake(0.25f, 0.18f);

            if (explosionEffectPrefab != null)
                Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explodeRadius, playerMask);
            foreach (Collider2D hit in hits)
            {
                PlayerController player = hit.GetComponentInParent<PlayerController>();
                if (player == null)
                    continue;

                Vector2 direction = (Vector2)player.transform.position - (Vector2)transform.position;
                player.TakeDamage(new DamageInfo(explodeDamage, direction, 7f, gameObject));
                break;
            }

            if (_health != null)
                _health.TakeDamage(new DamageInfo(999, Vector2.zero, 0f, gameObject));
        }

        private void HandleDied(EnemyHealth health)
        {
            if (_deathHandled)
                return;

            _deathHandled = true;

            if (pattern == EnemyPattern.Exploder && !_exploded)
                Explode();

            if (pattern == EnemyPattern.Splitter && minionPrefab != null)
                SpawnMinions();
        }

        private void SpawnMinions()
        {
            Room room = GetComponentInParent<Room>();
            Vector3 position = transform.position;

            for (int i = 0; i < minionCount; i++)
            {
                float angle = i * Mathf.PI * 2f / Mathf.Max(1, minionCount);
                Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * 0.45f;

                if (room != null)
                    room.SpawnMinion(minionPrefab, position + offset);
                else
                    Instantiate(minionPrefab, position + offset, Quaternion.identity, transform.parent);
            }
        }

        private void UpdateFacing(Vector2 direction)
        {
            if (visualPivot == null || Mathf.Abs(direction.x) < 0.05f)
                return;

            LockFacing(Mathf.Sign(direction.x));
        }

        public void LockFacing(float sign)
        {
            if (visualPivot == null)
                return;

            _facingSign = Mathf.Sign(sign);
            visualPivot.localScale = new Vector3(
                Mathf.Abs(_baseVisualScale.x) * _facingSign,
                _baseVisualScale.y,
                _baseVisualScale.z);
        }
    }
}
