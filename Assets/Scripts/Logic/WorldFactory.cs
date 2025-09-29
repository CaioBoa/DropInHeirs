using Autobattler2D.Core;
using UnityEngine;

namespace Autobattler2D.Logic
{
    /// <summary>
    /// Constrói o estado inicial com dois tabuleiros 3×3 (Left/Right),
    /// criando unidades com StatsManager inicializado a partir do provider.
    /// </summary>
    public static class WorldFactory
    {
        // Layouts iniciais (linhas 0..2, colunas 0..2)
        private static readonly ActorCell[] LeftSlots =
        {
            new ActorCell(0, 0, "Hami"),
            new ActorCell(1, 0, "Gulin"),
            new ActorCell(2, 0, "Zuvina"),
            new ActorCell(0, 1, "Daru"),
        };

        private static readonly ActorCell[] RightSlots =
        {
            new ActorCell(0, 2, "OutlawBurrito"),
            new ActorCell(1, 2, "Marda"),
            new ActorCell(2, 2, "CanSa"),
            new ActorCell(1, 1, "HannaMuller"),
        };

        /// <summary>
        /// Cria o board inicial usando um provider (ex.: UnitDataProvider).
        /// </summary>
        public static BoardState CreateInitialBoard(IStatsProvider provider)
        {
            if (provider == null)
            {
                Debug.LogError("WorldFactory.CreateInitialBoard: provider nulo.");
                return new BoardState();
            }

            var state = new BoardState();

            // ----- Left -----
            for (int i = 0; i < LeftSlots.Length; i++)
            {
                var slot = LeftSlots[i];
                int idx = BoardState.IndexOf(slot.Cell.Row, slot.Cell.Col);
                if (state.LeftBoard[idx] != null) idx = FindFirstEmpty(state.LeftBoard);

                state.LeftBoard[idx] = CreateUnit(
                    id: $"L{i}",
                    owner: Seat.Left,
                    slot: slot,
                    provider: provider
                );
            }

            // ----- Right -----
            for (int i = 0; i < RightSlots.Length; i++)
            {
                var slot = RightSlots[i];
                int idx = BoardState.IndexOf(slot.Cell.Row, slot.Cell.Col);
                if (state.RightBoard[idx] != null) idx = FindFirstEmpty(state.RightBoard);

                state.RightBoard[idx] = CreateUnit(
                    id: $"R{i}",
                    owner: Seat.Right,
                    slot: slot,
                    provider: provider
                );
            }

            return state;
        }

        /// <summary>
        /// Helper centralizado: cria UnitState, seta metadados e inicializa StatsManager.
        /// </summary>
        private static UnitState CreateUnit(string id, Seat owner, ActorCell slot, IStatsProvider provider)
        {
            var u = new UnitState
            {
                Id        = id,
                Owner     = owner,
                ActorCell = slot,
            };

            // Inicializa Stats via provider (catalog/ScriptableObjects/JSON etc.)
            try
            {
                u.Init(provider);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Falha ao inicializar stats de '{slot.UnitTypeKey}' (Unit '{id}'): {ex.Message}");
            }

            var so = (provider as UnitDataProvider)?.Catalog?.GetSO(slot.UnitTypeKey);
            if (so)
            {
                u.Skills = new SkillLoadout {
                    Base    = so.BaseSkill,
                    Supreme = so.SupremeSkill,
                    Passive = so.PassiveSkill
                };
            }

            return u;
        }

        /// <summary>
        /// Retorna o primeiro índice vazio em um array de 9 células.
        /// </summary>
        private static int FindFirstEmpty(UnitState[] boardArray)
        {
            for (int i = 0; i < BoardState.CellCount; i++)
                if (boardArray[i] == null) return i;
            // fallback (não deveria ocorrer)
            return 0;
        }
    }
}
