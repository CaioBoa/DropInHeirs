// Autobattler2D/Core/SOStatsProvider.cs
using UnityEngine;

namespace Autobattler2D.Core
{
    [CreateAssetMenu(fileName = "UnitDataProvider", menuName = "Autobattler/Unit Data Provider", order = 12)]
    public class UnitDataProvider : ScriptableObject, IStatsProvider
    {
        public UnitDataCatalog Catalog;
        public StatRangeCatalog StatDefaults;

        public StatsDefinition GetDefinition(string unitTypeKey)
        {
            StatsDefinition definition = null;

            if (Catalog != null)
            {
                var so = Catalog.GetSO(unitTypeKey);
                if (so)
                    definition = so.ToDefinition(StatDefaults);
            }

            if (definition == null)
            {
                definition = new StatsDefinition();
                if (StatDefaults != null)
                {
                    foreach (var entry in StatDefaults.GetEntries())
                        definition.SetRange(entry);
                }
            }

            return definition;
        }
    }
}