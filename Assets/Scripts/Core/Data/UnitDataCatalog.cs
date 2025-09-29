// Autobattler2D/Core/UnitStatsCatalogSO.cs
using System.Collections.Generic;
using UnityEngine;

namespace Autobattler2D.Core
{
    [CreateAssetMenu(fileName = "UnitDataCatalog", menuName = "Autobattler/Unit Data Catalog", order = 11)]
    public class UnitDataCatalog : ScriptableObject
    {
        [Tooltip("Arraste aqui todos os UnitInformationSO que fazem parte do jogo")]
        public List<UnitInformation> Items = new();

        // Lookup rápido em runtime
        private Dictionary<string, UnitInformation> _byKey;

        private void OnEnable()
        {
            BuildIndex();
        }

        private void BuildIndex()
        {
            _byKey = new Dictionary<string, UnitInformation>();
            foreach (var it in Items)
            {
                if (it == null || string.IsNullOrWhiteSpace(it.UnitTypeKey)) continue;
                if (_byKey.ContainsKey(it.UnitTypeKey))
                    Debug.LogWarning($"UnitTypeKey duplicada no catálogo: {it.UnitTypeKey}");
                _byKey[it.UnitTypeKey] = it;
            }
        }

        public UnitInformation GetSO(string unitTypeKey)
        {
            if (_byKey == null || _byKey.Count != Items.Count) BuildIndex();
            _byKey.TryGetValue(unitTypeKey, out var so);
            return so;
        }
    }
}
