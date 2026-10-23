using DuckOrDie.Core;
using UnityEngine;

namespace DuckOrDie.Items
{
    /// <summary>
    /// Definición de un objeto pasivo. Se crea como asset:
    /// clic derecho > Create > Duck Or Die > Passive Item.
    /// </summary>
    [CreateAssetMenu(menuName = "Duck Or Die/Passive Item", fileName = "NewPassiveItem")]
    public class PassiveItemData : ScriptableObject
    {
        [Header("Identidad")]
        public string itemName = "Nuevo objeto";
        [TextArea(2, 4)] public string description;
        public Sprite icon;

        [Header("Estadísticas")]
        public StatModifier[] modifiers;

        [Header("Vida")]
        [Tooltip("Medios corazones extra. 2 = un corazón completo.")]
        public int maxHealthBonusHalfHearts;
        public bool healOnPickup = true;

        [Header("Feedback")]
        public string pickupMessage = "¡Objeto recogido!";
        public Color pickupTextColor = Color.white;
    }
}
