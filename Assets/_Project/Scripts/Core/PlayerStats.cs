using System;
using UnityEngine;

namespace DuckOrDie.Core
{
    /// <summary>
    /// Estadísticas del jugador. Guarda los valores base y acumula
    /// modificadores planos y porcentuales de los objetos pasivos.
    ///
    /// Fórmula: (base + sumaFlat) * (1 + sumaPercent / 100).
    /// Disparos, tamaño y perforación usan valores enteros redondeados.
    /// </summary>
    public class PlayerStats : Singleton<PlayerStats>
    {
        private const int StatCount = 8;

        [Header("Estadísticas base")]
        [SerializeField, Min(0.1f)] private float baseDamage = 3.5f;
        [SerializeField, Min(0.1f)] private float baseMoveSpeed = 6f;
        [SerializeField, Min(0.1f)] private float baseAttackSpeed = 2.5f; // disparos/segundo
        [SerializeField, Min(0.1f)] private float baseTearRange = 12f;
        [SerializeField, Min(0.1f)] private float baseTearSpeed = 14f;
        [SerializeField, Min(1)] private int baseShotCount = 1;
        [SerializeField, Min(0.3f)] private float baseTearSize = 1f;

        private readonly float[] _flat = new float[StatCount];
        private readonly float[] _percent = new float[StatCount];

        public event Action OnStatsChanged;

        public float Damage => Compute(baseDamage, StatType.Damage, 0.1f);
        public float MoveSpeed => Compute(baseMoveSpeed, StatType.MoveSpeed, 1f);
        public float AttackSpeed => Compute(baseAttackSpeed, StatType.AttackSpeed, 0.2f);
        public float TearRange => Compute(baseTearRange, StatType.TearRange, 1f);
        public float TearSpeed => Compute(baseTearSpeed, StatType.TearSpeed, 1f);
        public float TearSize => Compute(baseTearSize, StatType.TearSize, 0.35f);

        /// <summary>Número de lágrimas disparadas a la vez.</summary>
        public int ShotCount =>
            Mathf.Clamp(Mathf.RoundToInt(baseShotCount + _flat[(int)StatType.ShotCount]), 1, 16);

        /// <summary>Enemigos extra que puede atravesar una lágrima.</summary>
        public int Pierce => Mathf.Clamp(Mathf.RoundToInt(_flat[(int)StatType.Pierce]), 0, 8);

        /// <summary>
        /// Aplica una lista de modificadores (por ejemplo, un objeto pasivo)
        /// y notifica a la UI una sola vez.
        /// </summary>
        public void ApplyModifiers(StatModifier[] modifiers)
        {
            if (modifiers == null || modifiers.Length == 0)
                return;

            foreach (var modifier in modifiers)
                AddModifierInternal(modifier);

            OnStatsChanged?.Invoke();
        }

        public void AddModifier(StatModifier modifier)
        {
            AddModifierInternal(modifier);
            OnStatsChanged?.Invoke();
        }

        private void AddModifierInternal(StatModifier modifier)
        {
            int index = (int)modifier.Stat;
            if (index < 0 || index >= StatCount)
                return;

            _flat[index] += modifier.FlatBonus;
            _percent[index] += modifier.PercentBonus;
        }

        public void ResetModifiers()
        {
            Array.Clear(_flat, 0, _flat.Length);
            Array.Clear(_percent, 0, _percent.Length);
            OnStatsChanged?.Invoke();
        }

        public float GetStat(StatType stat)
        {
            switch (stat)
            {
                case StatType.Damage: return Damage;
                case StatType.MoveSpeed: return MoveSpeed;
                case StatType.AttackSpeed: return AttackSpeed;
                case StatType.TearRange: return TearRange;
                case StatType.TearSpeed: return TearSpeed;
                case StatType.ShotCount: return ShotCount;
                case StatType.TearSize: return TearSize;
                case StatType.Pierce: return Pierce;
                default: return 0f;
            }
        }

        private float Compute(float baseValue, StatType stat, float minValue)
        {
            int index = (int)stat;
            float value = (baseValue + _flat[index]) * (1f + _percent[index] * 0.01f);
            return Mathf.Max(minValue, value);
        }
    }
}
