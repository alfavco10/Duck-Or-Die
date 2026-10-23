using System;
using UnityEngine;

namespace DuckOrDie.Core
{
    public enum StatType
    {
        Damage = 0,
        MoveSpeed = 1,
        AttackSpeed = 2,
        TearRange = 3,
        TearSpeed = 4,
        ShotCount = 5,
        TearSize = 6,
        Pierce = 7
    }

    /// <summary>
    /// Modificador de estadística. Fórmula final:
    /// (base + suma de FlatBonus) * (1 + suma de PercentBonus / 100).
    /// </summary>
    [Serializable]
    public struct StatModifier
    {
        public StatType Stat;

        [Tooltip("Bonus plano. Ej: +1.5 de daño.")]
        public float FlatBonus;

        [Tooltip("Bonus porcentual. 20 = +20%. 0 = sin cambio.")]
        public float PercentBonus;

        public StatModifier(StatType stat, float flatBonus = 0f, float percentBonus = 0f)
        {
            Stat = stat;
            FlatBonus = flatBonus;
            PercentBonus = percentBonus;
        }
    }
}
