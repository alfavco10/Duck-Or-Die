using UnityEngine;

namespace DuckOrDie.Items
{
    public enum ActiveItemEffect
    {
        Heal,
        Nuke,
        Invincibility,
        DamageUp,
        BombBag
    }

    /// <summary>
    /// Objeto activo (se usa con Q). Se recarga al limpiar salas, como los
    /// objetos de The Binding of Isaac.
    /// </summary>
    [CreateAssetMenu(menuName = "Duck Or Die/Active Item", fileName = "NewActiveItem")]
    public class ActiveItemData : ScriptableObject
    {
        [Header("Identidad")]
        public string itemName = "Nuevo objeto activo";
        [TextArea(2, 4)] public string description;
        public Sprite icon;

        [Header("Efecto")]
        public ActiveItemEffect effect = ActiveItemEffect.Heal;
        [Tooltip("Corazones medios curados, daño del golpe, segundos de invulnerabilidad, etc.")]
        [Min(1)] public int power = 4;
        [Min(1)] public int maxCharges = 6;

        [Header("Feedback")]
        public string pickupMessage = "¡Objeto activo!";
        public Color pickupTextColor = new Color(1f, 0.85f, 0.4f);
    }
}
