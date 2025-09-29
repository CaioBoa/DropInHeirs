// Autobattler2D/Core/StatsShared.cs
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Autobattler2D.Core
{
    public enum StatType
    {
        HP,
        Shield,
        Attack,
        Defense,
        Speed,
        Energy,
        EnergyRegeneration,
        Readiness,
        CriticalChance,
        CriticalDamage,
        LifeSteal,
        DamageReduction,
        DamageBonus,
        Penetration,
        HealBonus,
        ShieldBonus,
        Effectiveness,
        EffectResistance,
        Dodge,
        Accuracy
    }

    public enum ModifierKind
    {
        Flat,
        PercentAdd,
        PercentMult
    }

    [Serializable]
    public sealed class StatModifier
    {
        public ModifierKind Kind;
        public float Value;
        public string SourceTag;

        public StatModifier(ModifierKind kind, float value, string sourceTag = null)
        {
            Kind = kind;
            Value = value;
            SourceTag = sourceTag;
        }
    }

    [Serializable]
    public struct StatValuePair
    {
        public StatType Type;
        public float Value;
    }

    [Serializable]
    public struct StatRangeDefinition
    {
        public StatType Type;
        public float Min;
        public float Base;
        public float Max;

        public static StatRangeDefinition CreateDefault(StatType type)
        {
            return new StatRangeDefinition
            {
                Type = type,
                Min = 0f,
                Base = 0f,
                Max = float.PositiveInfinity
            };
        }
    }

    [Serializable]
    public sealed class StatEntry
    {
        public float Min;
        public float Base;
        public float Max;
        public float Current;
        public float Hypothetical;
        public readonly List<StatModifier> Modifiers = new();

        public void ResetToBase()
        {
            Hypothetical = Base;
            Current = Math.Clamp(Base, Min, Max);
        }
    }

    [Serializable]
    public sealed class StatsDefinition
    {
        public Dictionary<StatType, StatRangeDefinition> Ranges = new();
        public Dictionary<StatType, float> Overrides = new();
        public List<(StatType type, StatModifier modifier)> InitialModifiers;

        public StatRangeDefinition GetRange(StatType type)
        {
            if (Ranges != null && Ranges.TryGetValue(type, out var range))
                return range;
            return StatRangeDefinition.CreateDefault(type);
        }

        public bool TryGetOverride(StatType type, out float value)
        {
            if (Overrides != null && Overrides.TryGetValue(type, out value))
                return true;
            value = 0f;
            return false;
        }

        public void SetRange(StatRangeDefinition range)
        {
            if (Ranges == null)
                Ranges = new Dictionary<StatType, StatRangeDefinition>();
            Ranges[range.Type] = range;
        }

        public void SetOverride(StatType type, float value)
        {
            if (Overrides == null)
                Overrides = new Dictionary<StatType, float>();
            Overrides[type] = value;
        }
    }

    public interface IStatsProvider
    {
        StatsDefinition GetDefinition(string unitTypeKey);
    }
}

