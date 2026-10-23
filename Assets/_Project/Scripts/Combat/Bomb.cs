using System.Collections;
using System.Collections.Generic;
using DuckOrDie.CameraSystem;
using DuckOrDie.Core;
using UnityEngine;

namespace DuckOrDie.Combat
{
    /// <summary>
    /// Bomba con mecha, parpadeo y explosión radial.
    /// Daña a cualquier IDamageable del radio, incluido el jugador.
    /// </summary>
    public class Bomb : MonoBehaviour
    {
        [Header("Explosión")]
        [SerializeField, Min(0.1f)] private float fuseTime = 2f;
        [SerializeField, Min(0.1f)] private float explosionRadius = 2.4f;
        [SerializeField, Min(1)] private int damage = 6;
        [SerializeField, Min(0f)] private float knockbackForce = 10f;

        [Tooltip("Debe incluir Enemy y Player.")]
        [SerializeField] private LayerMask damageMask;

        [Header("Feedback")]
        [SerializeField] private GameObject explosionEffectPrefab;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField, Min(1f)] private float flashSpeed = 8f;

        private readonly List<Collider2D> _results = new List<Collider2D>(32);
        private readonly HashSet<IDamageable> _alreadyHit = new HashSet<IDamageable>();
        private ContactFilter2D _filter;
        private bool _exploded;

        private void Awake()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            _filter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = damageMask,
                useTriggers = true
            };
        }

        private void Start()
        {
            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.BombPlace, 0.6f);

            StartCoroutine(FuseRoutine());
        }

        private IEnumerator FuseRoutine()
        {
            Color baseColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
            float elapsed = 0f;
            Vector3 baseScale = transform.localScale;

            while (elapsed < fuseTime)
            {
                elapsed += Time.deltaTime;

                if (spriteRenderer != null)
                {
                    float pulse = Mathf.PingPong(elapsed * flashSpeed, 1f);
                    spriteRenderer.color = Color.Lerp(baseColor, Color.red, pulse);
                }

                // Late como un corazón justo antes de estallar.
                float urgency = Mathf.Clamp01(elapsed / fuseTime);
                float beat = 1f + Mathf.Abs(Mathf.Sin(elapsed * (5f + urgency * 10f))) * 0.08f * urgency;
                transform.localScale = baseScale * beat;

                yield return null;
            }

            Explode();
        }

        private void Explode()
        {
            if (_exploded)
                return;

            _exploded = true;

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.Explosion, 1f);

            CameraController.Shake(0.4f, 0.3f);

            if (explosionEffectPrefab != null)
                Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);

            int count = Physics2D.OverlapCircle(transform.position, explosionRadius, _filter, _results);
            _alreadyHit.Clear();

            for (int i = 0; i < count; i++)
            {
                Collider2D col = _results[i];
                IDamageable damageable = col.GetComponentInParent<IDamageable>();

                if (damageable == null || !damageable.IsAlive || !_alreadyHit.Add(damageable))
                    continue;

                Vector2 direction = (Vector2)col.transform.position - (Vector2)transform.position;
                damageable.TakeDamage(new DamageInfo(damage, direction, knockbackForce, gameObject));
            }

            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.2f, 0f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
        }
    }
}
