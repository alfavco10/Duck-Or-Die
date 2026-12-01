using UnityEngine;

namespace DuckOrDie.Player
{
    /// <summary>
    /// Conduce el Animator del pato: la velocidad del Rigidbody2D alimenta el
    /// parámetro "Speed" y el disparo/daño se envían como triggers. Convive con
    /// <see cref="PlayerVisualAnimator"/>, que sigue haciendo el bob, la
    /// inclinación y el squash sobre el transform.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class DuckAnimatorDriver : MonoBehaviour
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int ShootId = Animator.StringToHash("Shoot");
        private static readonly int HurtId = Animator.StringToHash("Hurt");

        [Header("Referencias")]
        [SerializeField] private Animator animator;
        [SerializeField] private Rigidbody2D body;

        [Header("Ajustes")]
        [SerializeField, Min(0f)] private float moveThreshold = 0.15f;

        private bool _dead;

        private void Awake()
        {
            if (animator == null)
                animator = GetComponent<Animator>();

            if (body == null)
                body = GetComponentInParent<Rigidbody2D>();
        }

        private void Update()
        {
            if (animator == null)
                return;

            float speed = body != null ? body.linearVelocity.magnitude : 0f;
            animator.SetFloat(SpeedId, speed > moveThreshold ? speed : 0f);
        }

        /// <summary>Reproduce la animación de disparo/ataque.</summary>
        public void PlayShoot()
        {
            if (!_dead && animator != null)
                animator.SetTrigger(ShootId);
        }

        /// <summary>Reproduce la animación de daño.</summary>
        public void PlayHurt()
        {
            if (!_dead && animator != null)
                animator.SetTrigger(HurtId);
        }

        /// <summary>Marca la muerte para que no se disparen más animaciones.</summary>
        public void PlayDeath()
        {
            if (_dead)
                return;

            _dead = true;
            if (animator != null)
                animator.SetTrigger(HurtId);
        }
    }
}
