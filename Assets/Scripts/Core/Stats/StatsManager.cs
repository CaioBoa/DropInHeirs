using System;
using System.Collections.Generic;
using UnityEngine;

namespace Autobattler2D.Core
{
    /// <summary>
    /// Gerencia todos os stats de uma unidade, incluindo base, max, modifiers e cálculo do current/hypothetical.
    /// </summary>
    [Serializable]
    public sealed class StatsManager
    {
        private readonly Dictionary<StatType, StatEntry> _stats = new();

        public void ApplyDefinition(StatsDefinition def)
        {
            _stats.Clear();

            foreach (StatType type in Enum.GetValues(typeof(StatType)))
            {
                var range = def?.GetRange(type) ?? StatRangeDefinition.CreateDefault(type);
                float minValue = range.Min;
                float baseValue;
                float maxValue;

                float normalizedRangeMax = range.Max < 0f ? float.PositiveInfinity : range.Max;
                float overrideValue = 0f;
                bool hasOverride = def != null && def.TryGetOverride(type, out overrideValue);
                if (hasOverride && overrideValue < 0f)
                    overrideValue = float.PositiveInfinity;

                switch (type)
                {
                    case StatType.HP:
                        if (!hasOverride)
                            throw new InvalidOperationException("StatsDefinition missing required override for HP (base/max).");

                        baseValue = Mathf.Max(overrideValue, minValue);
                        maxValue = baseValue;
                        break;

                    case StatType.Energy:
                        baseValue = Mathf.Max(range.Base, minValue);

                        if (!hasOverride)
                            throw new InvalidOperationException("StatsDefinition missing required override for Energy max.");

                        maxValue = float.IsPositiveInfinity(overrideValue) ? overrideValue : Mathf.Max(overrideValue, baseValue);
                        break;

                    default:
                        baseValue = hasOverride ? overrideValue : range.Base;
                        baseValue = Mathf.Max(baseValue, minValue);

                        maxValue = normalizedRangeMax;
                        if (!float.IsPositiveInfinity(maxValue))
                        {
                            if (maxValue < minValue)
                                maxValue = minValue;
                            baseValue = Mathf.Min(baseValue, maxValue);
                        }
                        break;
                }

                var entry = new StatEntry
                {
                    Min = minValue,
                    Base = baseValue,
                    Max = maxValue
                };
                entry.ResetToBase();
                _stats[type] = entry;
            }

            if (def?.InitialModifiers != null)
            {
                foreach (var item in def.InitialModifiers)
                    AddModifier(item.type, item.modifier);
            }
        }

        public float GetBase(StatType t) => _stats.TryGetValue(t, out var e) ? e.Base : 0f;
        public float GetMax(StatType t) => _stats.TryGetValue(t, out var e) ? e.Max : 0f;
        public float GetMin(StatType t) => _stats.TryGetValue(t, out var e) ? e.Min : 0f;
        public float GetCurrent(StatType t) => _stats.TryGetValue(t, out var e) ? e.Current : 0f;
        public float GetHypothetical(StatType t) => _stats.TryGetValue(t, out var e) ? e.Hypothetical : 0f;

        public void SetBase(StatType t, float value)
        {
            var e = GetOrCreate(t);
            e.Base = Mathf.Max(value, e.Min);
            Recalculate(t);
        }

        public void SetMax(StatType t, float value)
        {
            var e = GetOrCreate(t);
            if (value < 0f)
                value = float.PositiveInfinity;
            e.Max = Mathf.Max(value, e.Min);
            Recalculate(t);
        }

        public void AddModifier(StatType t, StatModifier mod)
        {
            var e = GetOrCreate(t);
            e.Modifiers.Add(mod);
            Recalculate(t);
        }

        public void RemoveModifiersByTag(string sourceTag)
        {
            if (string.IsNullOrEmpty(sourceTag))
                return;

            foreach (var kv in _stats)
            {
                var modifiers = kv.Value.Modifiers;
                if (modifiers == null || modifiers.Count == 0)
                    continue;

                if (modifiers.RemoveAll(m => m.SourceTag == sourceTag) > 0)
                    Recalculate(kv.Key);
            }
        }

        public void RecalculateAll()
        {
            foreach (var t in _stats.Keys)
                Recalculate(t);
        }

        public void Recalculate(StatType t)
        {
            if (!_stats.TryGetValue(t, out var e))
                return;

            float baseVal = Mathf.Max(e.Base, e.Min);
            float flat = 0f, pAdd = 0f, pMult = 0f;

            foreach (var m in e.Modifiers)
            {
                switch (m.Kind)
                {
                    case ModifierKind.Flat:
                        flat += m.Value;
                        break;
                    case ModifierKind.PercentAdd:
                        pAdd += m.Value;
                        break;
                    case ModifierKind.PercentMult:
                        pMult += m.Value;
                        break;
                }
            }

            float afterAdd = (baseVal + flat) * (1f + pAdd);
            float hypothetical = afterAdd * (1f + pMult);

            e.Hypothetical = hypothetical;
            e.Current = float.IsPositiveInfinity(e.Max)
                ? Mathf.Max(hypothetical, e.Min)
                : Mathf.Clamp(hypothetical, e.Min, e.Max);
        }

        private StatEntry GetOrCreate(StatType t)
        {
            if (!_stats.TryGetValue(t, out var e))
            {
                e = new StatEntry { Min = 0f, Base = 0f, Max = float.PositiveInfinity };
                e.ResetToBase();
                _stats[t] = e;
            }
            return e;
        }

        public void IncrementCurrent(StatType t, float delta)
        {
            if (!_stats.TryGetValue(t, out var e))
                return;

            e.Hypothetical += delta;
            float target = e.Current + delta;
            e.Current = float.IsPositiveInfinity(e.Max)
                ? Mathf.Max(target, e.Min)
                : Mathf.Clamp(target, e.Min, e.Max);
        }

        public void EmptyStat(StatType t)
        {
            if (!_stats.TryGetValue(t, out var e))
                return;

            e.Current = e.Min;
            e.Hypothetical = e.Min;
        }

        public void SetFromNetwork(StatType t, float current, float max = float.PositiveInfinity, float min = 0f)
        {
            var e = GetOrCreate(t);
            e.Min = min;
            if (max < 0f)
                max = float.PositiveInfinity;
            e.Max = Mathf.Max(max, min);
            e.Base = Mathf.Clamp(current, e.Min, float.IsPositiveInfinity(e.Max) ? current : e.Max);
            e.Hypothetical = current;
            e.Current = float.IsPositiveInfinity(e.Max)
                ? Mathf.Max(current, e.Min)
                : Mathf.Clamp(current, e.Min, e.Max);
        }

        public void SetManyFromNetwork((StatType type, float current, float max)[] items)
        {
            foreach (var it in items)
            {
                float normalizedMax = it.max < 0f ? float.PositiveInfinity : it.max;
                SetFromNetwork(it.type, it.current, normalizedMax);
            }
        }
    }
}




