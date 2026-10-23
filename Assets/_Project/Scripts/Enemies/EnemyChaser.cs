using DuckOrDie.Player;
using UnityEngine;

namespace DuckOrDie.Enemies
{
    /// <summary>
    /// Persecución simple hacia el jugador. Placeholder funcional:
    /// sustitúyelo por una IA más compleja sin tocar el resto del sistema.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyChaser : MonoBehaviour
    {
        [Header("Movimiento")]
        [SerializeField, Min(0f)] private float moveSpeed = 2.5f;
        [SerializeField, Min(0f)] private float stopDistance = 0.9f;

        private Rigidbody2D _rb;
        private EnemyHealth _health;
        private Transform _player;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _health = GetComponent<EnemyHealth>();

            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
        }

        private void Start()
        {
            FindPlayer();
        }

        private void FixedUpdate()
        {
            if (_health != null && !_health.IsAlive)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            if (_player == null)
            {
                FindPlayer();
                if (_player == null)
                    return;
            }

            Vector2 toPlayer = (Vector2)_player.position - (Vector2)transform.position;
            Vector2 move = toPlayer.magnitude > stopDistance
                ? toPlayer.normalized * moveSpeed
                : Vector2.zero;

            Vector2 knockback = _health != null ? _health.ExternalVelocity : Vector2.zero;
            _rb.linearVelocity = move + knockback;
        }

        private void FindPlayer()
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player != null)
                _player = player.transform;
        }
    }
}
