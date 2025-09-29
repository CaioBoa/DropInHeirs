// Autobattler2D/Core/Skills/StatusEffectSO.cs
using System.Collections.Generic;
using UnityEngine;

namespace Autobattler2D.Core
{
    [CreateAssetMenu(fileName = "StatusEffect_", menuName = "Autobattler/Effects/Apply Status", order = 11)]
    public class StatusEffect : Effect
    {
        [Header("Status a aplicar")]
        public Status Status;

        [Header("Parametros de aplicacao")]
        [Tooltip("Use 0 para adotar a duracao padrao do status.")]
        public int DurationTurns = 0;
        [Tooltip("Use 0 para adotar os stacks padrao do status.")]
        public int Stacks = 0;
        [Tooltip("Use 0 para adotar a potencia padrao do status.")]
        public float Power = 0f;

        public override void Apply(UnitState caster, List<UnitState> targets, System.Random _rng = null)
        {
            if (Status == null || targets == null || targets.Count == 0)
                return;

            var parameters = new StatusApplyParams
            {
                durationTurns = DurationTurns,
                stacks = Stacks,
                power = Power
            };

            foreach (var t in targets)
            {
                if (t == null)
                    continue;

                t.Status ??= new StatusManager();
                t.Status.Apply(Status, owner: t, source: caster, parameters);
            }
        }
    }
}
