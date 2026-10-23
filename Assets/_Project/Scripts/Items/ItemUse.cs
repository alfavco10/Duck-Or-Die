using System;
using DuckOrDie.Core;
using DuckOrDie.Player;
using UnityEngine;

namespace DuckOrDie.Items
{
    /// <summary>
    /// Punto único para aplicar objetos pasivos/activos y avisar a la UI.
    /// Así la sala de tesoro, la tienda y cualquier futura fuente comparten
    /// exactamente las mismas reglas.
    /// </summary>
    public static class ItemUse
    {
        public static event Action<string, string, Sprite, Color> ItemCollected;

        public static void ApplyPassive(PassiveItemData item)
        {
            if (item == null)
                return;

            if (PlayerStats.HasInstance)
                PlayerStats.Instance.ApplyModifiers(item.modifiers);

            if (GameManager.HasInstance)
            {
                if (item.maxHealthBonusHalfHearts != 0)
                    GameManager.Instance.AddMaxHealth(item.maxHealthBonusHalfHearts, true);

                if (item.healOnPickup)
                    GameManager.Instance.Heal(2);
            }

            PlayPickupSound();
            Notify(item.itemName, item.description, item.icon, item.pickupTextColor);
        }

        public static void ApplyActive(ActiveItemData item)
        {
            if (item == null)
                return;

            PlayerActiveItem active = UnityEngine.Object.FindAnyObjectByType<PlayerActiveItem>();
            if (active != null)
                active.Equip(item);

            PlayPickupSound();
            Notify(item.itemName, item.description, item.icon, item.pickupTextColor);
        }

        public static void Notify(string title, string description, Sprite icon, Color color)
        {
            ItemCollected?.Invoke(title, description, icon, color);
        }

        private static void PlayPickupSound()
        {
            if (AudioManager.HasInstance)
                AudioManager.Instance.PlaySfx(Sfx.ItemPickup, 0.9f);
        }
    }
}
