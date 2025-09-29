// Autobattler2D/Core/Skills/DamageEffectSO.cs
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public enum HealCritCondition { CannotCrit, CanCrit };

namespace Autobattler2D.Core
{
    [CreateAssetMenu(fileName = "HealEffect_", menuName = "Autobattler/Effects/Heal", order = 10)]
    public class HealEffect : Effect
    {
        [Header("Configuração")]
        public List<Multipliers> Multipliers = new();
        public List<StatValuePair> AditionalStats = new();
        public HealCritCondition SkillCritModifier = HealCritCondition.CannotCrit;
        public int FlatHeal = 0;

        public override void Apply(UnitState caster, List<UnitState> targets, System.Random _rng = null)
        {
            if (targets == null || targets.Count == 0) return;
            float heal = 0f;

            //Aplica multiplicadores
            foreach (var mult in Multipliers)
            {
                heal += returnSkillStat(caster, mult.Stat, AditionalStats, mult.Type) * mult.value / 100f;
            }

            // Aplica cura fixa e bônus de cura
            heal += FlatHeal;
            heal *= 1 + returnSkillStat(caster, StatType.HealBonus, AditionalStats) / 100f;

            foreach (var target in targets)
            {
                if (target == null) continue;

                // Checa Crítico
                if (SkillCritModifier == HealCritCondition.CanCrit)
                {
                    float critChance = returnSkillStat(caster, StatType.CriticalChance, AditionalStats);
                    if (_rng != null && _rng.Next(0, 100) < critChance)
                    {
                        heal *= 1 + returnSkillStat(caster, StatType.CriticalDamage, AditionalStats) / 100f;
                    }
                }

                target.Stats.IncrementCurrent(StatType.HP, heal);
            }
        }
    }
}
