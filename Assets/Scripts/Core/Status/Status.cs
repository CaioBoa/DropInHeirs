// Autobattler2D/Core/Status/Status.cs
using UnityEngine;

namespace Autobattler2D.Core
{
    public enum StatusKind { Buff, Debuff }
    public enum ReapplyDurationRule { KeepHigher, RefreshToNew, Additive }

    [System.Serializable]
    public struct StatusApplyParams
    {
        public int durationTurns;
        public int stacks;
        public float power;
    }

    public abstract class Status : ScriptableObject
    {
        [Header("Identidade")]
        public string Id = "STATUS_ID";
        public StatusKind Kind = StatusKind.Debuff;

        [Header("Regras")]
        public bool Unique = false;
        public bool Stackable = false;
        public int MaxStacks = 99;
        public int BaseDurationTurns = 1;
        public ReapplyDurationRule UniqueDurationRule = ReapplyDurationRule.KeepHigher;

        [Header("Defaults")]
        [Tooltip("Used when an application provides 0 stacks.")]
        public int DefaultStacks = 1;
        [Tooltip("Used when an application provides power equal to 0.")]
        public float DefaultPower = 0f;

        [Header("UI")]
        [Tooltip("Icon shown on the unit status bar.")]
        public Sprite IconSprite;

        [Header("Dispell / Flags")]
        public bool Dispellable = true;

        public virtual void OnApplied(StatusInstance inst) { }
        public virtual void OnOwnerTurnStart(StatusInstance inst, System.Random rng = null) { }
        public virtual void OnOwnerTurnEnd(StatusInstance inst, System.Random rng = null) { }
        public virtual void OnRemoved(StatusInstance inst) { }

        public virtual void OnReapplied(StatusInstance existing, StatusApplyParams p)
        {
            if (Stackable)
            {
                int addedStacks = Mathf.Max(1, p.stacks);
                existing.Stacks = Mathf.Min(existing.Stacks + addedStacks, MaxStacks);

                if (p.durationTurns != 0)
                {
                    if (p.durationTurns < 0)
                        existing.RemainingTurns = p.durationTurns;
                    else
                        existing.RemainingTurns = Mathf.Max(existing.RemainingTurns, p.durationTurns);
                }
                else
                {
                    int baseDur = BaseDurationTurns;
                    existing.RemainingTurns = Mathf.Max(existing.RemainingTurns, baseDur);
                }

                existing.Power = Mathf.Max(existing.Power, p.power);
            }
            else if (Unique)
            {
                int newDur = p.durationTurns != 0 ? p.durationTurns : BaseDurationTurns;
                switch (UniqueDurationRule)
                {
                    case ReapplyDurationRule.KeepHigher:
                        if (newDur < 0)
                            existing.RemainingTurns = newDur;
                        else
                            existing.RemainingTurns = Mathf.Max(existing.RemainingTurns, newDur);
                        break;
                    case ReapplyDurationRule.RefreshToNew:
                        existing.RemainingTurns = newDur;
                        break;
                    case ReapplyDurationRule.Additive:
                        existing.RemainingTurns += newDur;
                        break;
                }

                existing.Power = Mathf.Max(existing.Power, p.power);
            }
            else
            {
                int newDur = p.durationTurns != 0 ? p.durationTurns : BaseDurationTurns;
                if (newDur < 0)
                    existing.RemainingTurns = newDur;
                else
                    existing.RemainingTurns = Mathf.Max(existing.RemainingTurns, newDur);

                existing.Power = Mathf.Max(existing.Power, p.power);
            }
        }
    }
}
