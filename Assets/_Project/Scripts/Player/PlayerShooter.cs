using DuckOrDie.Combat;
using DuckOrDie.Core;
using UnityEngine;

namespace DuckOrDie.Player
{
    /// <summary>
    /// Disparo direccional (flechas o ratón) y ataque melee con bate.
    /// La cadencia, daño, rango, velocidad, número de lágrimas, tamaño y
    /// perforación salen de PlayerStats.
    /// </summary>
    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerShooter : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private PlayerInputHandler input;
        [SerializeField] private Transform firePoint;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private MeleeWeapon meleeWeapon;
        [SerializeField] private Transform visualRoot;

        [Header("Ajustes")]
        [SerializeField] private float projectileSpawnOffset = 0.45f;
        [SerializeField, Min(1f)] private float meleeDamageMultiplier = 1.5f;
        [Tooltip("Separación angular entre lágrimas cuando hay más de una.")]
        [SerializeField, Min(0f)] private float shotSpreadAngle = 12f;

        private float _nextFireTime;
        private Vector2 _aimDirection = Vector2.down;
        private float _baseVisualScaleX = 1f;
        private PlayerVisualAnimator _visualAnimator;

        public Vector2 AimDirection => _aimDirection;

        private void Awake()
        {
            if (input == null)
                input = GetComponent<PlayerInputHandler>();

            if (visualRoot != null)
                _baseVisualScaleX = Mathf.Abs(visualRoot.localScale.x);

            _visualAnimator = GetComponentInChildren<PlayerVisualAnimator>(true);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f)
                return;

            if (GameManager.HasInstance && (GameManager.Instance.IsDead || GameManager.Instance.RunWon))
                return;

            UpdateAim();

            bool wantsFire = input.ArrowFireHeld || input.MouseFireHeld;
            if (wantsFire)
                TryFire();

            if (input.MeleePressed)
                TryMelee();
        }

        private void UpdateAim()
        {
            bool useArrows = input.ArrowFireHeld && input.ArrowAim.sqrMagnitude > 0.001f;

            Vector2 mouseDirection = input.MouseWorldPosition - (Vector2)transform.position;
            Vector2 direction = useArrows ? input.ArrowAim : mouseDirection;

            if (direction.sqrMagnitude < 0.0001f)
                return;

            _aimDirection = direction.normalized;
            UpdateVisualFacing();
        }

        private void UpdateVisualFacing()
        {
            if (visualRoot == null)
                return;

            // Si el jugador tiene el animador visual, él controla el volteo para
            // no pelearse con la inclinación/bob. Si no, lo hacemos aquí.
            if (_visualAnimator != null)
            {
                _visualAnimator.SetAimDirection(_aimDirection);
                return;
            }

            if (Mathf.Abs(_aimDirection.x) < 0.05f)
                return;

            Vector3 scale = visualRoot.localScale;
            scale.x = _baseVisualScaleX * Mathf.Sign(_aimDirection.x);
            visualRoot.localScale = scale;
        }

        private void TryFire()
        {
            if (projectilePrefab == null)
                return;

            float attackSpeed = PlayerStats.HasInstance ? PlayerStats.Instance.AttackSpeed : 2.5f;
            if (Time.time < _nextFireTime)
                return;

            _nextFireTime = Time.time + 1f / Mathf.Max(0.01f, attackSpeed);

            float spawnDistance = projectileSpawnOffset;
            if (firePoint != null)
            {
                float configuredDistance = firePoint.localPosition.magnitude;
                if (configuredDistance > 0.01f)
                    spawnDistance = configuredDistance;
            }

            int shotCount = PlayerStats.HasInstance ? PlayerStats.Instance.ShotCount : 1;
            float statsDamage = PlayerStats.HasInstance ? PlayerStats.Instance.Damage : 3.5f;
            float range = PlayerStats.HasInstance ? PlayerStats.Instance.TearRange : 12f;
            float speed = PlayerStats.HasInstance ? PlayerStats.Instance.TearSpeed : 14f;
            float size = PlayerStats.HasInstance ? PlayerStats.Instance.TearSize : 1f;
            int pierce = PlayerStats.HasInstance ? PlayerStats.Instance.Pierce : 0;

            int damage = Mathf.Max(1, Mathf.RoundToInt(statsDamage));

            // Reparte las lágrimas en abanico alrededor de la dirección apuntada.
            float totalSpread = shotSpreadAngle * (shotCount - 1);
            float startAngle = -totalSpread * 0.5f;

            for (int i = 0; i < shotCount; i++)
            {
                float angle = startAngle + shotSpreadAngle * i;
                Vector2 direction = Rotate(_aimDirection, angle);
                Vector3 spawnPosition = transform.position + (Vector3)(direction * spawnDistance);

                GameObject instance = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
                Projectile projectile = instance.GetComponent<Projectile>();
                if (projectile == null)
                {
                    Debug.LogError("[PlayerShooter] El prefab de proyectil no tiene el componente Projectile.", this);
                    Destroy(instance);
                    continue;
                }

                projectile.Launch(direction, speed, range, damage, gameObject, pierce, size);
            }

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.Shoot, 0.55f, Random.Range(0.94f, 1.08f));

            if (_visualAnimator != null)
                _visualAnimator.Kick(-_aimDirection);
        }

        private void TryMelee()
        {
            if (meleeWeapon == null)
                return;

            float statsDamage = PlayerStats.HasInstance ? PlayerStats.Instance.Damage : 3.5f;
            int damage = Mathf.Max(1, Mathf.RoundToInt(statsDamage * meleeDamageMultiplier));

            if (meleeWeapon.TryAttack(_aimDirection, damage))
            {
                if (AudioManager.HasInstance)
                    AudioManager.Instance.PlaySfx(Sfx.MeleeSwing, 0.7f, Random.Range(0.95f, 1.08f));

                if (_visualAnimator != null)
                    _visualAnimator.Kick(_aimDirection);
            }
        }

        private static Vector2 Rotate(Vector2 direction, float degrees)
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
