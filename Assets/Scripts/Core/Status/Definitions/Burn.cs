// Autobattler2D/Core/Status/Examples/BurnStatusSO.cs
using UnityEngine;

namespace Autobattler2D.Core
{
    [CreateAssetMenu(fileName = "Status_Burn", menuName = "Autobattler/Status/Burn (DoT)", order = 100)]
    public class Burn : Status
    {
        private int BaseDamage = 300;
        private bool TrueDamage = false;

        public Burn()
        {
            Id = "BURN";
            Kind = StatusKind.Debuff;
            Unique = false;
            Stackable = false;
            BaseDurationTurns = 2;
        }

        public override void OnOwnerTurnStart(StatusInstance inst, System.Random rng = null)
        {
            if (inst.Owner == null) return;

            var caster = inst.Source != null ? inst.Source : inst.Owner;

            DamageResolver.ApplyFlat(
                caster: caster,
                target: inst.Owner,
                flat: BaseDamage,
                trueDamage: TrueDamage,
                crit: DamageCritCondition.CannotCrit,
                rng: rng
            );
        }

    }

}

