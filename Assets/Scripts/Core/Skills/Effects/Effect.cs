// Autobattler2D/Core/Skills/EffectSO.cs
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Autobattler2D.Core
{
    public abstract class Effect : ScriptableObject
    {
        public abstract void Apply(UnitState caster, List<UnitState> targets, System.Random _rng = null);

        public float returnSkillStat(UnitState caster, StatType stat, List<StatValuePair> AditionalStats = null, MultiplierType type = MultiplierType.Current)
        {
            if (type == MultiplierType.Max)
            {
                float baseValue = caster.Stats.GetMax(stat);
                if (AditionalStats != null)
                {
                    if (AditionalStats.Exists(s => s.Type == stat))
                    {
                        baseValue += AditionalStats.Find(s => s.Type == stat).Value;
                    }
                }
                return baseValue;
            }
            else
            {
                float baseValue = caster.Stats.GetCurrent(stat);
                if (AditionalStats != null)
                {
                    if (AditionalStats.Exists(s => s.Type == stat))
                    {
                        baseValue += AditionalStats.Find(s => s.Type == stat).Value;
                    }
                }
                return baseValue;
            }
        }
    }
}
