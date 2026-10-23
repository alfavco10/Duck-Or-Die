using DuckOrDie.Core;
using DuckOrDie.Player;
using UnityEngine;

namespace DuckOrDie.Enemies
{
    /// <summary>
    /// Daño por contacto del enemigo con el jugador, con cooldown.
    /// </summary>
    public class EnemyContactDamage : MonoBehaviour
    {
        [SerializeField, Min(1)] private int damage = 1; // medios corazones
        [SerializeField, Min(0f)] private float knockbackForce = 6f;
        [SerializeField, Min(0.1f)] private float cooldown = 0.8f;

        private float _nextHitTime;

        private void OnCollisionEnter2D(Collision2D collision) => TryHit(collision.collider);
        private void OnCollisionStay2D(Collision2D collision) => TryHit(collision.collider);
        private void OnTriggerEnter2D(Collider2D other) => TryHit(other);
        private void OnTriggerStay2D(Collider2D other) => TryHit(other);

        private void TryHit(Collider2D other)
        {
            if (Time.time < _nextHitTime)
                return;

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null || !player.IsAlive || player.IsInvulnerable)
                return;

            Vector2 direction = (Vector2)player.transform.position - (Vector2)transform.position;
            player.TakeDamage(new DamageInfo(damage, direction, knockbackForce, gameObject));
            _nextHitTime = Time.time + cooldown;
        }
    }
}
