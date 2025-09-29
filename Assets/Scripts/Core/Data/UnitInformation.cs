// Autobattler2D/Core/UnitStatsSO.cs
using System.Collections.Generic;
using UnityEngine;

namespace Autobattler2D.Core
{
    [CreateAssetMenu(fileName = "UnitInformation_", menuName = "Autobattler/Unit Information", order = 10)]
    public class UnitInformation : ScriptableObject
    {
        [Header("Chave única do tipo (ex.: \"Gulin\")")]
        public string UnitTypeKey;

        [Header("Apresentação")]
        public string DisplayName;
        public Sprite IconSprite;

        [Header("Valores base por unidade (sobrescrevem o padrão)")]
        public List<StatValuePair> BaseValues = new()
        {
            new StatValuePair { Type = StatType.Attack,  Value = 10  },
            new StatValuePair { Type = StatType.Defense, Value = 5   },
            new StatValuePair { Type = StatType.Speed,   Value = 100 },
            new StatValuePair { Type = StatType.HP,      Value = 100 },
            new StatValuePair { Type = StatType.Energy,  Value = 100 },
        };

        [Header("Overrides específicos de Min/Base/Max (opcional)")]
        public List<StatRangeDefinition> RangeOverrides = new();

        [Header("Skills")]
        public BaseSkill BaseSkill;
        public SupremeSkill SupremeSkill;
        public PassiveSkill PassiveSkill;

        public StatsDefinition ToDefinition(StatRangeCatalog catalog = null)
        {
            var def = new StatsDefinition();

            if (catalog != null)
            {
                foreach (var entry in catalog.GetEntries())
                {
                    if (!System.Enum.IsDefined(typeof(StatType), entry.Type))
                        continue;
                    def.SetRange(entry);
                }
            }

            if (RangeOverrides != null)
            {
                foreach (var entry in RangeOverrides)
                {
                    if (!System.Enum.IsDefined(typeof(StatType), entry.Type))
                        continue;
                    def.SetRange(entry);
                }
            }

            if (BaseValues != null)
            {
                foreach (var p in BaseValues)
                {
                    if (!System.Enum.IsDefined(typeof(StatType), p.Type))
                        continue;
                    def.SetOverride(p.Type, p.Value);
                }
            }

            return def;
        }
    }
}