using System.Collections.Generic;
using UnityEngine;

namespace Autobattler2D.Core
{
    [CreateAssetMenu(fileName = "StatRangeCatalog", menuName = "Autobattler/Stats/Range Catalog", order = 1)]
    public class StatRangeCatalog : ScriptableObject
    {
        [Tooltip("Definições globais de Min/Base/Max para cada StatType.")]
        public List<StatRangeDefinition> Entries = new();

        public IEnumerable<StatRangeDefinition> GetEntries()
        {
            if (Entries == null)
                yield break;

            foreach (var entry in Entries)
            {
                if (!System.Enum.IsDefined(typeof(StatType), entry.Type))
                    continue;
                yield return entry;
            }
        }
    }
}