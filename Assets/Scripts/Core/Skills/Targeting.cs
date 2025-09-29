using System.Collections.Generic;
using Autobattler2D.Core;

namespace Autobattler2D.Logic
{
    public enum TargetingMode
    {
        // Default: mesma linha do ator, varrendo as colunas (ordem depende do seat)
        Default,
        // Todos os aliados vivos, em ordem varrendo grade linha->coluna
        AllAllies,
        // Todos os inimigos vivos, em ordem varrendo grade linha->coluna
        AllEnemies
    }

    /// Serviço único de targeting.
    public static class TargetingService
    {
        /// Retorna a lista de alvos, já ordenada, segundo o modo desejado.
        public static List<UnitState> FindTargets(
            BoardState state,
            Seat actorSeat,
            int actorIndex,
            TargetingMode mode)
        {
            switch (mode)
            {
                case TargetingMode.AllAllies:
                    return CollectAllies(state, actorSeat);

                case TargetingMode.AllEnemies:
                    return CollectEnemies(state, actorSeat);

                case TargetingMode.Default:
                default:
                    return CollectDefaultSameRow(state, actorSeat, actorIndex);
            }
        }

        // ---- Implementações específicas (privadas) ----

        // Default: mesma linha do ator; se vazia, varre outras linhas em ordem 0→1→2 (pulando a do ator).
        private static List<UnitState> CollectDefaultSameRow(BoardState state, Seat actorSeat, int actorIndex)
        {
            var enemySeat  = actorSeat == Seat.Left ? Seat.Right : Seat.Left;
            var enemyBoard = state.BoardOf(enemySeat);

            var (rowActor, _) = BoardState.CoordsOf(actorIndex);
            int[] cols = (actorSeat == Seat.Left) ? new[] { 0, 1, 2 } : new[] { 2, 1, 0 };

            // 1) mesma linha do ator, na direção do seat
            foreach (var c in cols)
            {
                int idx = BoardState.IndexOf(rowActor, c);
                var u = enemyBoard[idx];
                if (u != null && u.Alive)
                    return new List<UnitState> { u };
            }

            // 2) outras linhas em ordem 0→1→2, pulando a do ator
            for (int r = 0; r < BoardState.Rows; r++)
            {
                if (r == rowActor) continue;
                foreach (var c in cols)
                {
                    int idx = BoardState.IndexOf(r, c);
                    var u = enemyBoard[idx];
                    if (u != null && u.Alive)
                        return new List<UnitState> { u };
                }
            }

            return new List<UnitState>();
        }

        private static List<UnitState> CollectAllies(BoardState state, Seat actorSeat)
        {
            var result = new List<UnitState>();
            var board = state.BoardOf(actorSeat);

            for (int r = 0; r < BoardState.Rows; r++)
                for (int c = 0; c < BoardState.Cols; c++)
                {
                    int idx = BoardState.IndexOf(r, c);
                    var u = board[idx];
                    if (u != null && u.Alive)
                        result.Add(u);
                }

            return result;
        }

        private static List<UnitState> CollectEnemies(BoardState state, Seat actorSeat)
        {
            var result = new List<UnitState>();
            var enemySeat = actorSeat == Seat.Left ? Seat.Right : Seat.Left;
            var board = state.BoardOf(enemySeat);

            for (int r = 0; r < BoardState.Rows; r++)
                for (int c = 0; c < BoardState.Cols; c++)
                {
                    int idx = BoardState.IndexOf(r, c);
                    var u = board[idx];
                    if (u != null && u.Alive)
                        result.Add(u);
                }

            return result;
        }
    }
}
