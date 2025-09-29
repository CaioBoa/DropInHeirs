using System;
using System.Collections.Generic;
using UnityEngine;

namespace Autobattler2D.Core
{
    public struct DamageRequest
    {
        public UnitState Caster;
        public List<UnitState> Targets;

        public List<Multipliers> Multipliers;
        public List<StatValuePair> AdditionalStats;

        public DamageCritCondition CritCondition;   // Default, AlwaysCrit, CannotCrit
        public bool TrueDamage;
        public int  FlatDamage;

        public System.Random Rng;
    }

    public static class DamageResolver
    {
        public static void Apply(in DamageRequest req)
        {
            if (req.Targets == null || req.Targets.Count == 0 || req.Caster == null) return;

            float damage = 0f;

            // Multiplicadores
            if (req.Multipliers != null)
            {
                foreach (var mult in req.Multipliers)
                {
                    // Pega o valor do stat do caster (com adicionais) e aplica o % do multiplicador
                    float statVal = SkillStatUtil.ReturnSkillStat(req.Caster, mult.Stat, req.AdditionalStats);
                    damage += statVal * (mult.value / 100f);
                }
            }

            // Flat + bônus de dano
            damage += req.FlatDamage;
            damage *= 1 + SkillStatUtil.ReturnSkillStat(req.Caster, StatType.DamageBonus, req.AdditionalStats) / 100f;
            damage *= 20f;

            foreach (var target in req.Targets)
            {
                if (target == null) continue;
                float d = damage;

                // Crítico
                switch (req.CritCondition)
                {
                    case DamageCritCondition.AlwaysCrit:
                        d *= 1 + SkillStatUtil.ReturnSkillStat(req.Caster, StatType.CriticalDamage, req.AdditionalStats) / 100f;
                        break;

                    case DamageCritCondition.Default:
                        {
                            float critChance = SkillStatUtil.ReturnSkillStat(req.Caster, StatType.CriticalChance, req.AdditionalStats);
                            if (req.Rng != null && req.Rng.Next(0, 100) < critChance)
                                d *= 1 + SkillStatUtil.ReturnSkillStat(req.Caster, StatType.CriticalDamage, req.AdditionalStats) / 100f;
                            break;
                        }

                    case DamageCritCondition.CannotCrit:
                        break;
                }

                // Redução / Defesa
                if (!req.TrueDamage)
                {
                    float damageReduction = target.Stats.GetCurrent(StatType.DamageReduction);
                    d *= 1 - damageReduction / 100f;

                    float penetration = SkillStatUtil.ReturnSkillStat(req.Caster, StatType.Penetration, req.AdditionalStats);
                    penetration = Mathf.Min(100, penetration);
                    float enemyDefense = target.Stats.GetCurrent(StatType.Defense) * (1 - penetration / 100f);

                    d *= 100f / (100f + enemyDefense);
                }

                d = Mathf.Max(1f, d);
                target.Stats.IncrementCurrent(StatType.HP, -d);
            }
        }

        public static void ApplyFlat(UnitState caster, UnitState target, int flat,
                                     bool trueDamage = false,
                                     DamageCritCondition crit = DamageCritCondition.CannotCrit,
                                     System.Random rng = null)
        {
            var req = new DamageRequest {
                Caster          = caster,
                Targets         = new List<UnitState> { target },
                Multipliers     = null,
                AdditionalStats = null,
                CritCondition   = crit,
                TrueDamage      = trueDamage,
                FlatDamage      = flat,
                Rng             = rng
            };
            Apply(req);
        }
    }
}
