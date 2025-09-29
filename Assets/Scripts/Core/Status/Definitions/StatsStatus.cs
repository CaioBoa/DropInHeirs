// Autobattler2D/Core/Status/StatModifierStatusSO.cs
using UnityEngine;

namespace Autobattler2D.Core
{
    /// <summary>
    /// Status generico que aplica um StatModifier configurado no proprio status.
    /// O sinal (buff/debuff) utiliza o campo Kind.
    /// </summary>
    [CreateAssetMenu(fileName = "Status_StatModifier_", menuName = "Autobattler/Status/Stat Modifier (Generic)", order = 101)]
    public class StatsStatus : Status
    {
        [Header("Modifier")]
        public StatType TargetStat = StatType.Defense;
        public ModifierKind ModKind = ModifierKind.PercentAdd;

        public StatsStatus()
        {
            Id = "STAT_MOD";
            Unique = false;
            Stackable = false;
            MaxStacks = 1;
        }

        public override void OnApplied(StatusInstance inst)
        {
            ApplyOrUpdateModifier(inst);
        }

        public override void OnReapplied(StatusInstance existing, StatusApplyParams p)
        {
            base.OnReapplied(existing, p);
            ApplyOrUpdateModifier(existing);
        }

        public override void OnRemoved(StatusInstance inst)
        {
            if (inst?.Owner == null)
                return;

            inst.Owner.Stats.RemoveModifiersByTag(BuildTag(inst));
        }

        private void ApplyOrUpdateModifier(StatusInstance inst)
        {
            if (inst?.Owner == null)
                return;

            var tag = BuildTag(inst);
            inst.Owner.Stats.RemoveModifiersByTag(tag);

            float sign = (Kind == StatusKind.Buff) ? 1f : -1f;
            float amount = inst.Power;
            bool isPercentKind = ModKind != ModifierKind.Flat;
            if (isPercentKind)
                amount /= 100f;

            // Support stacking by scaling the total effect by current stacks
            int stacks = Mathf.Max(1, inst.Stacks);
            float total = sign * amount * stacks;
            var mod = new StatModifier(ModKind, total, tag);
            inst.Owner.Stats.AddModifier(TargetStat, mod);
        }

        private static string BuildTag(StatusInstance inst)
        {
            if (inst == null)
                return string.Empty;

            string ownerPart = inst.Owner != null ? inst.Owner.Index.ToString() : "NO_OWNER";
            string keyPart = !string.IsNullOrEmpty(inst.UniqueKey)
                ? inst.UniqueKey
                : (inst.Def != null ? inst.Def.Id ?? "STATUS" : "STATUS");
            return $"STATUS:{ownerPart}:{keyPart}";
        }
    }
}
