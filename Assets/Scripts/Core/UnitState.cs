using System;
using Autobattler2D.Net;

namespace Autobattler2D.Core
{
    [Serializable]
    public class UnitState
    {
        public string Id;
        public Seat Owner;
        public ActorCell ActorCell;
        public SkillLoadout Skills = new SkillLoadout();
        public StatusManager Status = new StatusManager();

        public Cell Cell => ActorCell.Cell;
        public string UnitTypeKey => ActorCell.UnitTypeKey;
        public int Index => Cell.Index;

        // Novo: gerenciador de atributos
        public StatsManager Stats { get; private set; } = new StatsManager();

        /// <summary>Viva se HP atual &gt; 0.</summary>
        public bool Alive => Stats.GetCurrent(StatType.HP) > 0;

        /// <summary>
        /// Inicializa os atributos consultando a base (provider) pelo UnitTypeKey.
        /// Chame isto logo após criar a UnitState.
        /// </summary>
        public void Init(IStatsProvider provider)
        {
            if (provider == null)
                throw new ArgumentNullException(nameof(provider));

            var def = provider.GetDefinition(UnitTypeKey);
            if (def == null)
                throw new InvalidOperationException($"Nenhuma definição de stats para '{UnitTypeKey}'.");

            Stats.ApplyDefinition(def);
        }
        public UnitState Clone()
        {
            return (UnitState)this.MemberwiseClone();
        }
    } 
}
