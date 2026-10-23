using UnityEngine;

namespace DuckOrDie.Core
{
    /// <summary>
    /// Información empaquetada de un golpe. Permite añadir efectos
    /// (knockback, fuente, tipo de daño...) sin cambiar la interfaz.
    /// </summary>
    public struct DamageInfo
    {
        public int Amount;
        public Vector2 Direction;
        public float Knockback;
        public GameObject Source;

        public DamageInfo(int amount, Vector2 direction, float knockback = 0f, GameObject source = null)
        {
            Amount = Mathf.Max(0, amount);
            Direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.zero;
            Knockback = Mathf.Max(0f, knockback);
            Source = source;
        }
    }

    /// <summary>
    /// Todo lo que puede recibir daño: jugador, enemigos, destructibles...
    /// </summary>
    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(DamageInfo damage);
    }
}
