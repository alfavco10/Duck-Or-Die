using DuckOrDie.CameraSystem;
using DuckOrDie.Core;
using UnityEngine;

namespace DuckOrDie.Combat
{
    /// <summary>
    /// Roca o excremento destructible. Se rompe con lágrimas, bate o bombas
    /// y puede soltar monedas, corazones o bombas.
    /// </summary>
    public class Breakable : MonoBehaviour, IDamageable
    {
        [Header("Vida")]
        [SerializeField, Min(1)] private int maxHealth = 2;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private GameObject breakEffectPrefab;
        [SerializeField] private Color hitColor = new Color(1f, 0.8f, 0.55f);

        [Header("Botín")]
        [SerializeField] private GameObject[] dropPrefabs;
        [SerializeField, Range(0f, 1f)] private float dropChance = 0.55f;

        private int _health;
        private bool _dead;
        private Color _baseColor = Color.white;

        public bool IsAlive => !_dead && _health > 0;

        private void Awake()
        {
            _health = maxHealth;

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            if (spriteRenderer != null)
                _baseColor = spriteRenderer.color;
        }

        public void TakeDamage(DamageInfo damage)
        {
            if (!IsAlive || damage.Amount <= 0)
                return;

            _health -= damage.Amount;

            if (_health > 0)
            {
                StartCoroutine(HitRoutine());
                return;
            }

            Die();
        }

        private System.Collections.IEnumerator HitRoutine()
        {
            if (spriteRenderer == null)
                yield break;

            spriteRenderer.color = hitColor;
            Vector3 baseScale = transform.localScale;
            transform.localScale = baseScale * 1.08f;
            yield return new WaitForSeconds(0.07f);

            if (spriteRenderer != null)
                spriteRenderer.color = _baseColor;

            transform.localScale = baseScale;
        }

        private void Die()
        {
            _dead = true;

            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.EnemyDie, 0.45f, 1.4f);

            CameraController.Shake(0.12f, 0.06f);

            if (breakEffectPrefab != null)
                Instantiate(breakEffectPrefab, transform.position, Quaternion.identity);

            if (dropPrefabs != null && dropPrefabs.Length > 0 &&
                Random.value <= dropChance)
            {
                GameObject prefab = dropPrefabs[Random.Range(0, dropPrefabs.Length)];
                if (prefab != null)
                    Instantiate(prefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}
