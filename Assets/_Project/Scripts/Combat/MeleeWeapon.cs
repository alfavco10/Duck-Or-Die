using System.Collections;
using System.Collections.Generic;
using DuckOrDie.Core;
using UnityEngine;

namespace DuckOrDie.Combat
{
    /// <summary>
    /// Ataque cuerpo a cuerpo (bate de béisbol).
    /// Golpea un área circular delante del jugador tras un pequeño retardo.
    /// </summary>
    public class MeleeWeapon : MonoBehaviour
    {
        [Header("Hitbox")]
        [SerializeField, Min(0f)] private float range = 1.2f;
        [SerializeField, Min(0.05f)] private float radius = 0.9f;
        [SerializeField] private LayerMask hitMask;
        [SerializeField] private float knockbackForce = 6f;

        [Header("Temporización")]
        [SerializeField, Min(0.05f)] private float cooldown = 0.45f;
        [SerializeField, Min(0f)] private float hitDelay = 0.05f;
        [SerializeField, Min(0.05f)] private float activeTime = 0.15f;

        [Header("Visual")]
        [Tooltip("Pivote hijo que rota hacia la dirección del golpe.")]
        [SerializeField] private Transform pivot;
        [SerializeField] private GameObject swingVisualPrefab;
        [SerializeField] private Transform swingAnchor;

        private float _nextAttackTime;
        private readonly List<Collider2D> _results = new List<Collider2D>(16);
        private readonly HashSet<IDamageable> _alreadyHit = new HashSet<IDamageable>();
        private ContactFilter2D _filter;

        public bool CanAttack => Time.time >= _nextAttackTime;

        private void Awake()
        {
            _filter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = hitMask,
                useTriggers = true
            };
        }

        /// <summary>
        /// Intenta golpear. Devuelve false si todavía está en cooldown.
        /// </summary>
        public bool TryAttack(Vector2 direction, int damage)
        {
            if (!CanAttack)
                return false;

            if (direction.sqrMagnitude < 0.0001f)
                direction = Vector2.down;

            _nextAttackTime = Time.time + cooldown;
            StartCoroutine(AttackRoutine(direction.normalized, Mathf.Max(0, damage)));
            return true;
        }

        private IEnumerator AttackRoutine(Vector2 direction, int damage)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            if (pivot != null)
                pivot.rotation = Quaternion.Euler(0f, 0f, angle);

            GameObject visual = null;
            if (swingVisualPrefab != null)
            {
                Transform anchor = swingAnchor != null ? swingAnchor : (pivot != null ? pivot : transform);
                visual = Instantiate(swingVisualPrefab, anchor.position, Quaternion.Euler(0f, 0f, angle), anchor);
                Destroy(visual, activeTime + 0.1f);
            }

            if (hitDelay > 0f)
                yield return new WaitForSeconds(hitDelay);

            Vector2 center = (Vector2)transform.position + direction * range;
            int count = Physics2D.OverlapCircle(center, radius, _filter, _results);

            _alreadyHit.Clear();
            bool hitSomething = false;

            for (int i = 0; i < count; i++)
            {
                Collider2D col = _results[i];
                IDamageable damageable = col.GetComponentInParent<IDamageable>();

                if (damageable == null || !damageable.IsAlive || !_alreadyHit.Add(damageable))
                    continue;

                damageable.TakeDamage(new DamageInfo(damage, direction, knockbackForce, gameObject));
                hitSomething = true;
            }

            if (hitSomething && AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.MeleeHit, 0.8f, Random.Range(0.92f, 1.05f));
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.6f, 0f, 0.35f);
            Vector3 center = transform.position + transform.right * range;
            Gizmos.DrawWireSphere(center, radius);
        }
    }
}
