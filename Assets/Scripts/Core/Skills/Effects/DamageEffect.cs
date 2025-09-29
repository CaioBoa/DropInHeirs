// Autobattler2D/Core/Skills/DamageEffectSO.cs
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public enum DamageCritCondition { Default, AlwaysCrit, CannotCrit };

namespace Autobattler2D.Core
{
    [CreateAssetMenu(fileName = "DamageEffect_", menuName = "Autobattler/Effects/Damage", order = 10)]
    public class DamageEffect : Effect
    {
        [Header("Configuração")]
        public List<Multipliers> Multipliers = new();
        public List<StatValuePair> AditionalStats = new();
        public DamageCritCondition SkillCritModifier = DamageCritCondition.Default;
        public bool TrueDamage = false;
        public int FlatDamage = 0;

        public override void Apply(UnitState caster, List<UnitState> targets, System.Random _rng = null)
        {
            if (targets == null || targets.Count == 0) return;

            var req = new DamageRequest {
                Caster          = caster,
                Targets         = targets,
                Multipliers     = Multipliers,
                AdditionalStats = AditionalStats,
                CritCondition   = SkillCritModifier,
                TrueDamage      = TrueDamage,
                FlatDamage      = FlatDamage,
                Rng             = _rng
            };

            DamageResolver.Apply(req);
        }

        // (Opcional) método util pra aplicar overrides ad-hoc sem criar outro SO:
        public void ApplyWithOverrides(UnitState caster, List<UnitState> targets,
                                       int? flatOverride = null,
                                       bool? trueDamageOverride = null,
                                       DamageCritCondition? critOverride = null,
                                       List<Multipliers> multOverride = null,
                                       List<StatValuePair> addOverride = null,
                                       System.Random rng = null)
        {
            var req = new DamageRequest {
                Caster          = caster,
                Targets         = targets,
                Multipliers     = multOverride     ?? Multipliers,
                AdditionalStats = addOverride      ?? AditionalStats,
                CritCondition   = critOverride     ?? SkillCritModifier,
                TrueDamage      = trueDamageOverride ?? TrueDamage,
                FlatDamage      = flatOverride     ?? FlatDamage,
                Rng             = rng
            };
            DamageResolver.Apply(req);
        }
    }
}

