using System;
using UnityEngine;

namespace DuckOrDie.Enemies
{
    /// <summary>
    /// Conduce el Animator de un enemigo o jefe: la velocidad del Rigidbody2D
    /// alimenta "Speed", y los ataques, el daño y la muerte se envían como
    /// triggers. Así todos los personajes comparten el mismo controlador
    /// genérico y solo cambia el AnimatorController asignado.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class EnemyAnimatorDriver : MonoBehaviour
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int AttackId = Animator.StringToHash("Attack");
        private static readonly int HurtId = Animator.StringToHash("Hurt");

        [Header("Referencias")]
        [SerializeField] private Animator animator;
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private EnemyHealth health;

        [Header("Ajustes")]
        [SerializeField, Min(0f)] private float moveThreshold = 0.2f;

        private EnemyBrain _brain;
        private BossBrain _boss;
        private int _lastHealth;
        private bool _dead;

        private void Awake()
        {
            if (animator == null)
                animator = GetComponent<Animator>();

            if (body == null)
                body = GetComponentInParent<Rigidbody2D>();

            if (health == null)
                health = GetComponentInParent<EnemyHealth>();

            _brain = GetComponentInParent<EnemyBrain>();
            _boss = GetComponentInParent<BossBrain>();
        }

        private void Start()
        {
            if (health != null)
            {
                _lastHealth = health.CurrentHealth;
                health.OnHealthChanged += HandleHealthChanged;
                health.OnDied += HandleDied;
            }

            if (_brain != null)
                _brain.Attacked += PlayAttack;

            if (_boss != null)
                _boss.Attacked += PlayAttack;
        }

        private void OnDestroy()
        {
            if (health != null)
            {
                health.OnHealthChanged -= HandleHealthChanged;
                health.OnDied -= HandleDied;
            }

            if (_brain != null)
                _brain.Attacked -= PlayAttack;

            if (_boss != null)
                _boss.Attacked -= PlayAttack;
        }

        private void Update()
        {
            if (animator == null || _dead)
                return;

            float speed = body != null ? body.linearVelocity.magnitude : 0f;
            animator.SetFloat(SpeedId, speed > moveThreshold ? speed : 0f);
        }

        /// <summary>Reproduce la animación de ataque/disparo.</summary>
        public void PlayAttack()
        {
            if (!_dead && animator != null)
                animator.SetTrigger(AttackId);
        }

        private void HandleHealthChanged(int current, int max)
        {
            if (_dead)
                return;

            if (current < _lastHealth && animator != null)
                animator.SetTrigger(HurtId);

            _lastHealth = current;
        }

        private void HandleDied(EnemyHealth enemy)
        {
            if (_dead)
                return;

            _dead = true;

            if (animator == null)
                return;

            animator.SetFloat(SpeedId, 0f);

            // El clip de daño sirve como reacción final antes de que
            // EnemyHealth desvanezca y destruya el objeto.
            animator.SetTrigger(HurtId);
        }
    }
}
