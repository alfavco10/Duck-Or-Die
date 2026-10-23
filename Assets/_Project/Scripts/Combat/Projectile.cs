using System.Collections.Generic;
using DuckOrDie.Core;
using UnityEngine;

namespace DuckOrDie.Combat
{
    /// <summary>
    /// Lágrima/bala con trayectoria recta, rango máximo, daño y perforación.
    /// Se autodestruye al agotar su rango; al impactar, si le quedan
    /// perforaciones, continúa y atraviesa al enemigo.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class Projectile : MonoBehaviour
    {
        [Header("Colisiones")]
        [Tooltip("Capas que reciben daño (Enemy o Player).")]
        [SerializeField] private LayerMask hitMask;
        [Tooltip("Capas que bloquean y destruyen el proyectil (Obstacle, Door).")]
        [SerializeField] private LayerMask obstacleMask;

        [Header("Efectos")]
        [SerializeField] private float knockbackForce = 2f;
        [SerializeField] private GameObject hitEffectPrefab;
        [SerializeField, Min(0f)] private float sizePulse = 0.06f;

        private readonly HashSet<IDamageable> _alreadyHit = new HashSet<IDamageable>();

        private Rigidbody2D _rb;
        private Vector2 _direction;
        private float _speed;
        private float _maxDistance;
        private float _traveled;
        private int _damage;
        private int _pierce;
        private GameObject _owner;
        private Vector3 _baseScale;
        private Vector3 _launchScale;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;

            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;

            _baseScale = transform.localScale;
            _launchScale = _baseScale;
        }

        /// <summary>
        /// Configura y lanza el proyectil. Llamado justo después de Instantiate.
        /// </summary>
        public void Launch(Vector2 direction, float speed, float range, int damage, GameObject owner)
        {
            Launch(direction, speed, range, damage, owner, 0, 1f);
        }

        public void Launch(
            Vector2 direction,
            float speed,
            float range,
            int damage,
            GameObject owner,
            int pierce,
            float size)
        {
            _direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            _speed = Mathf.Max(0.1f, speed);
            _maxDistance = Mathf.Max(0.1f, range);
            _damage = Mathf.Max(0, damage);
            _pierce = Mathf.Max(0, pierce);
            _owner = owner;
            _traveled = 0f;
            _alreadyHit.Clear();

            transform.localScale = _baseScale * Mathf.Max(0.35f, size);
            _launchScale = transform.localScale;

            _rb.linearVelocity = _direction * _speed;

            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void Update()
        {
            if (sizePulse > 0f)
            {
                float pulse = 1f + Mathf.Sin(Time.time * 18f + GetHashCode()) * sizePulse;
                transform.localScale = _launchScale * pulse;
            }
        }

        private void FixedUpdate()
        {
            _traveled += _rb.linearVelocity.magnitude * Time.fixedDeltaTime;

            if (_traveled >= _maxDistance)
                Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsOwner(other.gameObject))
                return;

            int layerBit = 1 << other.gameObject.layer;

            if ((obstacleMask.value & layerBit) != 0)
            {
                // Las rocas y excrementos son destructibles: reciben el golpe
                // y el proyectil se detiene. Las paredes simplemente lo paran.
                IDamageable obstacleDamageable = other.GetComponentInParent<IDamageable>();
                if (obstacleDamageable != null && obstacleDamageable.IsAlive)
                {
                    obstacleDamageable.TakeDamage(
                        new DamageInfo(_damage, _direction, knockbackForce, _owner));
                }

                SpawnHitEffect();
                Destroy(gameObject);
                return;
            }

            if ((hitMask.value & layerBit) == 0)
                return;

            IDamageable damageable = other.GetComponentInParent<IDamageable>();
            if (damageable == null || !damageable.IsAlive)
                return;

            if (!_alreadyHit.Add(damageable))
                return;

            damageable.TakeDamage(new DamageInfo(_damage, _direction, knockbackForce, _owner));
            SpawnHitEffect();

            if (_pierce > 0)
            {
                _pierce--;
                return;
            }

            Destroy(gameObject);
        }

        private bool IsOwner(GameObject other)
        {
            if (_owner == null)
                return false;

            return other == _owner || other.transform.IsChildOf(_owner.transform);
        }

        private void SpawnHitEffect()
        {
            if (hitEffectPrefab != null)
                Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
        }
    }
}
