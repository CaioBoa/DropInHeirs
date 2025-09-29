using System.Collections.Generic;

namespace Autobattler2D.Core
{
    // Ajuste os nomes dos enums conforme seu projeto
    public enum SkillStatsType { Flat, Percent, Override }

    public static class SkillStatUtil
    {
        /// Retorna o valor do stat do caster considerando "additionals".
        /// - Flat     => soma
        /// - Percent  => multiplica por (1 + v/100)
        /// - Override => substitui
        public static float ReturnSkillStat(
            UnitState caster,
            StatType stat,
            List<StatValuePair> additionals = null,
            SkillStatsType type = SkillStatsType.Flat)
        {
            // Base inicial: o valor "Current" do stat
            float v = caster.Stats.GetCurrent(stat);

            if (additionals != null)
            {
                if (additionals.Exists(s => s.Type == stat))
                {
                    if (type == SkillStatsType.Override)
                    {
                        return additionals.Find(s => s.Type == stat).Value;
                    }
                    else if (type == SkillStatsType.Percent)
                    {
                        v *= 1 + additionals.Find(s => s.Type == stat).Value / 100f;
                    }
                    else
                    {
                        v += additionals.Find(s => s.Type == stat).Value;
                    }
                }
            }
            return v;
        }
    }
}
