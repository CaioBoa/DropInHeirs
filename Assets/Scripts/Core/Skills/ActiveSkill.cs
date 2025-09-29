// Autobattler2D/Core/Skills/ActiveSkillSO.cs
using System;
using System.Collections.Generic;
using Autobattler2D.Logic;
using UnityEngine;

namespace Autobattler2D.Core
{
    public abstract class ActiveSkill : Skill
    {
        [Header("Efeitos (executados em ordem)")]
        public List<Effect> Effects = new();
        public List<TargetingMode> TargetingModes = new();

        public virtual void Execute(UnitState caster, BoardState state, System.Random _rng)
        {
            if (TargetingModes.Count != Effects.Count)
                throw new Exception($"Número de TargetingModes ({TargetingModes.Count}) diferente do número de Effects ({Effects.Count}) na skill {name}");
            for (int i = 0; i < TargetingModes.Count; i++)
            {
                var mode = TargetingModes[i];
                var targets = TargetingService.FindTargets(state, caster.Owner, caster.Index, mode);
                Effects[i].Apply(caster, targets, _rng);
            }
        }
    }
}
