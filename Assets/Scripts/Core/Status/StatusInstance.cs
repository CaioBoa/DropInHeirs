// Autobattler2D/Core/Status/StatusInstance.cs
using System.Threading;
using UnityEngine;

namespace Autobattler2D.Core
{
    [System.Serializable]
    public class StatusInstance
    {
        private static int _nextInstanceId;

        public Status Def;
        public UnitState Owner;
        public UnitState Source;
        public float Power = 0f;
        public int Stacks = 1;
        public int RemainingTurns;  // -1 => permanente

        public bool HasInfiniteDuration => RemainingTurns < 0;
        public bool IsExpired => !HasInfiniteDuration && RemainingTurns <= 0;

        public int InstanceId { get; }
        public string UniqueKey { get; }

        public StatusInstance(Status def, UnitState owner, UnitState source, int duration, int stacks, float power = 0f)
        {
            Def = def;
            Owner = owner;
            Source = source;
            RemainingTurns = duration;
            Stacks = Mathf.Max(1, stacks);
            Power = power;

            InstanceId = Interlocked.Increment(ref _nextInstanceId);
            var idPart = string.IsNullOrEmpty(def?.Id) ? (def != null ? def.name : "Status") : def.Id;
            UniqueKey = $"{idPart}#{InstanceId}";
        }
    }
}
