// Autobattler2D/Core/Status/StatusManager.cs
using System.Collections.Generic;
using UnityEngine;

namespace Autobattler2D.Core
{
    [System.Serializable]
    public class StatusManager
    {
        private readonly List<StatusInstance> _active = new();
        public IReadOnlyList<StatusInstance> Active => _active;

        public readonly struct Snapshot
        {
            public Snapshot(Status def, int stacks, int remainingTurns, float power)
            {
                Def = def;
                Stacks = stacks;
                RemainingTurns = remainingTurns;
                Power = power;
            }

            public Status Def { get; }
            public int Stacks { get; }
            public int RemainingTurns { get; }
            public float Power { get; }
        }

        public bool Has(Status def) => _active.Exists(s => s.Def == def);
        public StatusInstance Get(Status def) => _active.Find(s => s.Def == def);

        public StatusInstance Apply(Status def, UnitState owner, UnitState source, StatusApplyParams p)
        {
            if (def == null)
            {
                Debug.LogWarning("StatusManager.Apply called with null status definition.");
                return null;
            }

            var resolved = ResolveParams(def, p);
            int duration = resolved.durationTurns;

            if (def.Stackable && duration > 0)
            {
                Debug.LogWarning($"{def.name}: stackable statuses should use infinite duration. Forcing duration to -1.");
                duration = -1;
            }

            if (def.Stackable && !def.Unique)
            {
                Debug.LogWarning($"{def.name}: stackable statuses must also be unique. Forcing unique behaviour.");
            }

            bool allowMultipleInstances = !def.Unique && !def.Stackable;
            var existing = allowMultipleInstances ? null : _active.Find(s => s.Def == def);
            if (existing != null)
            {
                var reappliedParams = resolved;
                reappliedParams.durationTurns = duration;
                def.OnReapplied(existing, reappliedParams);
                return existing;
            }

            var inst = new StatusInstance(def, owner, source, duration, resolved.stacks, resolved.power);

            if (def.Stackable)
            {
                int maxStacks = Mathf.Max(1, def.MaxStacks);
                inst.Stacks = Mathf.Clamp(inst.Stacks, 1, maxStacks);
            }
            else
            {
                inst.Stacks = 1;
            }

            _active.Add(inst);
            def.OnApplied(inst);
            return inst;
        }

        public void OnOwnerTurnStart(System.Random rng = null)
        {
            var snapshot = new List<StatusInstance>(_active);
            foreach (var s in snapshot)
            {
                if (!_active.Contains(s))
                    continue;
                s.Def.OnOwnerTurnStart(s, rng);
            }
        }

        public void OnOwnerTurnEnd(System.Random rng = null)
        {
            var snapshot = new List<StatusInstance>(_active);
            foreach (var s in snapshot)
            {
                if (!_active.Contains(s))
                    continue;
                s.Def.OnOwnerTurnEnd(s, rng);
            }

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                var s = _active[i];
                if (!s.HasInfiniteDuration)
                    s.RemainingTurns -= 1;
                if (s.IsExpired)
                    RemoveInternal(s);
            }
        }

        public void Remove(Status def)
        {
            if (def == null)
                return;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i].Def == def)
                    RemoveInternal(_active[i]);
            }
        }

        public void ReplaceWithSnapshots(UnitState owner, IList<Snapshot> snapshots)
        {
            _active.Clear();

            if (owner == null || snapshots == null || snapshots.Count == 0)
                return;

            for (int i = 0; i < snapshots.Count; i++)
            {
                var snap = snapshots[i];
                if (snap.Def == null)
                    continue;

                int stacks = Mathf.Max(1, snap.Stacks);
                var inst = new StatusInstance(snap.Def, owner, source: null, duration: snap.RemainingTurns, stacks: stacks, power: snap.Power);
                inst.RemainingTurns = snap.RemainingTurns;
                inst.Stacks = stacks;
                inst.Power = snap.Power;
                _active.Add(inst);
            }
        }

        private void RemoveInternal(StatusInstance inst)
        {
            if (_active.Remove(inst))
                inst.Def.OnRemoved(inst);
        }

        private static StatusApplyParams ResolveParams(Status def, StatusApplyParams input)
        {
            var resolved = input;

            resolved.durationTurns = input.durationTurns == 0 ? def.BaseDurationTurns : input.durationTurns;
            resolved.stacks = input.stacks == 0 ? Mathf.Max(1, def.DefaultStacks) : input.stacks;
            resolved.power = Mathf.Approximately(input.power, 0f) ? def.DefaultPower : input.power;

            if (!def.Stackable)
            {
                resolved.stacks = 1;
            }
            else
            {
                int maxStacks = Mathf.Max(1, def.MaxStacks);
                resolved.stacks = Mathf.Clamp(resolved.stacks, 1, maxStacks);
            }

            return resolved;
        }
    }
}
