#if UNITY_EDITOR
using System.Collections.Generic;
using DuckOrDie.Core;
using DuckOrDie.Items;
using UnityEditor;
using UnityEngine;

namespace DuckOrDie.EditorTools
{
    public static partial class DuckOrDieSetup
    {
        private static List<ActiveItemData> _activeTreasureItems;
        private static List<PassiveItemData> _shopPassiveItems;
        private static List<ActiveItemData> _shopActiveItems;

        private static void CreateExpandedItemAssets()
        {
            Color warm = new Color(1f, 0.75f, 0.3f);
            Color cool = new Color(0.55f, 0.85f, 1f);
            Color green = new Color(0.55f, 1f, 0.65f);
            Color pink = new Color(1f, 0.55f, 0.65f);

            CreateItem(
                "Cebolla triste",
                "Disparas más rápido, aunque lloras un poco.",
                new[] { new StatModifier(StatType.AttackSpeed, 0.6f) },
                0, _itemOnion, "¡Cebolla triste! +0.6 cadencia", warm);

            CreateItem(
                "Cabeza de Cricket",
                "El recuerdo de un grillo muy ruidoso.",
                new[] { new StatModifier(StatType.Damage, 2f) },
                0, _itemCricket, "¡Cabeza de Cricket! +2 daño", warm);

            CreateItem(
                "Ojo interior",
                "Una lágrima extra, pero algo más débil.",
                new[]
                {
                    new StatModifier(StatType.ShotCount, 1f),
                    new StatModifier(StatType.Damage, -0.6f)
                },
                0, _itemEye, "¡Ojo interior! +1 lágrima", cool);

            CreateItem(
                "Cuchara torcida",
                "Alcanza lugares que nadie debería tocar.",
                new[]
                {
                    new StatModifier(StatType.TearRange, 2f),
                    new StatModifier(StatType.TearSize, 0.08f)
                },
                0, _itemSpoon, "¡Cuchara torcida! +2 alcance", cool);

            CreateItem(
                "Zapato viejo",
                "Huele fatal, pero corre que da gusto.",
                new[] { new StatModifier(StatType.MoveSpeed, 0f, 25f) },
                0, _itemShoe, "¡Zapato viejo! +25% velocidad", green);

            CreateItem(
                "Biberón",
                "Leche tibia para un pato enfadado.",
                new[]
                {
                    new StatModifier(StatType.Damage, 1f),
                    new StatModifier(StatType.TearSize, 0.12f)
                },
                0, _itemBottle, "¡Biberón! +1 daño y tamaño", pink);

            CreateItem(
                "Corazón de piedra",
                "Late despacio y pesa muchísimo.",
                new[] { new StatModifier(StatType.MoveSpeed, 0f, -8f) },
                2, _itemStone, "¡Corazón de piedra! +1 corazón", new Color(0.7f, 0.75f, 0.8f));

            CreateItem(
                "Bola de cristal",
                "Ves el futuro... y escupes más rápido.",
                new[]
                {
                    new StatModifier(StatType.TearRange, 2.5f),
                    new StatModifier(StatType.AttackSpeed, 0.4f)
                },
                0, _itemCrystal, "¡Bola de cristal! +alcance y cadencia", cool);

            CreateItem(
                "Tijeras oxidadas",
                "Cortan lágrimas y malas ideas.",
                new[]
                {
                    new StatModifier(StatType.Damage, 2f),
                    new StatModifier(StatType.Pierce, 1f)
                },
                0, _itemScissors, "¡Tijeras oxidadas! +2 daño, perfora", new Color(0.8f, 0.85f, 0.9f));

            CreateItem(
                "Babero de bebé",
                "Recoge migajas de valor incalculable.",
                new[] { new StatModifier(StatType.Damage, 0.8f) },
                2, _itemBib, "¡Babero! +1 corazón y daño", new Color(0.95f, 0.92f, 0.8f));

            CreateItem(
                "Pastilla rara",
                "Sabe a metal. Funciona, sorprendentemente.",
                new[]
                {
                    new StatModifier(StatType.Damage, 0f, 15f),
                    new StatModifier(StatType.MoveSpeed, 0f, 10f)
                },
                0, _itemPill, "¡Pastilla rara! +15% daño", green);

            CreateItem(
                "Imán de monedas",
                "Atrae la fortuna y alarga tus lágrimas.",
                new[]
                {
                    new StatModifier(StatType.TearRange, 3f),
                    new StatModifier(StatType.TearSpeed, 0f, 10f)
                },
                0, _itemMagnet, "¡Imán de monedas! +3 alcance", warm);

            CreateItem(
                "Lágrima gigante",
                "Enorme, lenta y absolutamente ridícula.",
                new[]
                {
                    new StatModifier(StatType.TearSize, 0.45f),
                    new StatModifier(StatType.TearSpeed, 0f, -10f)
                },
                0, _itemGiantTear, "¡Lágrima gigante! +tamaño", cool);

            CreateItem(
                "Ala de murciélago",
                "Rápida, afilada y un poco inquietante.",
                new[]
                {
                    new StatModifier(StatType.Pierce, 1f),
                    new StatModifier(StatType.TearSpeed, 0f, 18f)
                },
                0, _itemBatWing, "¡Ala de murciélago! +perforación", new Color(0.75f, 0.65f, 0.9f));

            _shopPassiveItems = new List<PassiveItemData>(_treasureItems);
            _activeTreasureItems = new List<ActiveItemData>();
            _shopActiveItems = new List<ActiveItemData>();

            CreateActiveItem(
                "Corazón sabroso",
                "Cura dos corazones. Sabe a fresa y a victoria.",
                ActiveItemEffect.Heal, 4, 6, _itemYumHeart,
                "¡Corazón sabroso! [Q] cura 2 corazones",
                new Color(1f, 0.5f, 0.62f));

            CreateActiveItem(
                "Necronomicón",
                "Daño masivo a todos los enemigos de la sala.",
                ActiveItemEffect.Nuke, 24, 6, _itemNecronomicon,
                "¡Necronomicón! [Q] arrasa la sala",
                new Color(0.8f, 0.35f, 0.85f));

            CreateActiveItem(
                "La Biblia",
                "Seis segundos de invulnerabilidad divina.",
                ActiveItemEffect.Invincibility, 6, 6, _itemBible,
                "¡La Biblia! [Q] invulnerable 6 s",
                new Color(1f, 0.9f, 0.55f));

            CreateActiveItem(
                "Libro de Belial",
                "Aumenta el daño permanentemente. Poco santo.",
                ActiveItemEffect.DamageUp, 2, 4, _itemBelial,
                "¡Libro de Belial! [Q] +2 daño",
                new Color(1f, 0.55f, 0.4f));

            CreateActiveItem(
                "Bolsa de bombas",
                "Suelta tres bombas alrededor del pato.",
                ActiveItemEffect.BombBag, 3, 6, _itemBombBag,
                "¡Bolsa de bombas! [Q] suelta 3 bombas",
                new Color(0.8f, 0.75f, 0.6f));
        }

        private static ActiveItemData CreateActiveItem(
            string itemName,
            string description,
            ActiveItemEffect effect,
            int power,
            int maxCharges,
            Sprite icon,
            string pickupMessage,
            Color pickupColor)
        {
            string path = $"{ItemDir}/{itemName.Replace(" ", "")}.asset";
            ActiveItemData item = AssetDatabase.LoadAssetAtPath<ActiveItemData>(path);

            if (item == null)
            {
                item = ScriptableObject.CreateInstance<ActiveItemData>();
                AssetDatabase.CreateAsset(item, path);
            }

            item.itemName = itemName;
            item.description = description;
            item.effect = effect;
            item.power = Mathf.Max(1, power);
            item.maxCharges = Mathf.Max(1, maxCharges);
            item.icon = icon;
            item.pickupMessage = pickupMessage;
            item.pickupTextColor = pickupColor;

            EditorUtility.SetDirty(item);
            _activeTreasureItems.Add(item);
            _shopActiveItems.Add(item);
            return item;
        }
    }
}
#endif
