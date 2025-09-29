using System;
using Autobattler2D.Core;
using UnityEngine;

namespace Autobattler2D.Logic
{
    public static class CombatRules
    {
        public static void ExecuteTurn(
            BoardState state,
            Seat actorSeat,
            int actorIndex,
            System.Random _rng,
            out string action)
        {
            action = "Basic";

            var actor = state.BoardOf(actorSeat)[actorIndex];
            if (actor == null || !actor.Alive)
            {
                Debug.LogWarning($"[CombatRules] Actor at {actorSeat}#{actorIndex} is null or dead, skipping turn.");
                return;
            }

            // energia por turno
            actor.Stats.IncrementCurrent(StatType.Energy, actor.Stats.GetCurrent(StatType.EnergyRegeneration));
            if (actor.Stats.GetCurrent(StatType.Energy) >= actor.Stats.GetMax(StatType.Energy))
            {
                action = "Supreme";
                actor.Stats.EmptyStat(StatType.Energy);
            }

            // status no início do turno
            actor.Status?.OnOwnerTurnStart(_rng);
            
            // usa habilidade
            if (action == "Basic")
            {   
                actor.Skills.Base.Execute(actor, state, _rng);
            }
            else if (action == "Supreme")
            {
                actor.Skills.Supreme.Execute(actor, state, _rng);
            }
            
            // zera readiness
            actor.Stats.EmptyStat(StatType.Readiness);
            
            // status no fim do turno
            actor.Status?.OnOwnerTurnEnd(_rng);
        }
    }
}
