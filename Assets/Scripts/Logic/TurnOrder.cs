using System;
using System.Collections.Generic;
using Autobattler2D.Core;

namespace Autobattler2D.Logic
{
    /// <summary>
    /// Small data packet describing a readiness advance produced by TurnOrder.
    /// </summary>
    public readonly struct ReadinessAdvance
    {
        public ReadinessAdvance(Seat seat, int index, string unitId, float start, float end)
        {
            Seat = seat;
            Index = index;
            UnitId = unitId;
            Start = start;
            End = end;
        }

        public Seat Seat { get; }
        public int Index { get; }
        public string UnitId { get; }
        public float Start { get; }
        public float End { get; }
    }

    /// <summary>
    /// Controle de turno baseado em prontidão (ATB) para DOIS tabuleiros 3×3.
    /// Percorre LeftBoard e RightBoard somando prontidão até que alguma unidade
    /// atinja >= 100. Em caso de empate, seleciona entre as de maior prontidão
    /// de forma aleatória.
    /// </summary>
    public static class TurnOrder
    {
        /// <summary>
        /// Avança o tempo lógico até que alguma unidade atinja prontidão ≥ 100.
        /// Retorna o assento (Seat) e o índice 0..8 (no tabuleiro do ator) da
        /// unidade selecionada. Este método modifica a prontidão das unidades em `state`.
        /// </summary>
        /// <param name="state">Estado atual com dois tabuleiros (Left/Right).</param>
        /// <param name="rng">Gerador de números aleatórios para desempate.</param>
        /// <param name="actorSeat">Saída: assento do ator (Left/Right).</param>
        /// <param name="actorIndex">Saída: índice 0..8 no tabuleiro do ator.</param>
        public static float StepUntilNextActor(BoardState state, Random rng, List<ReadinessAdvance> advances, out Seat actorSeat, out int actorIndex)
        {
            const float target = 100f;
            const float epsSteps = 1e-4f;
            const float epsSpeed = 1e-4f;

            advances?.Clear();

            var candidates = new List<(Seat seat, int index, string unitId, float readiness, float speed, float steps)>();

            void AddBoard(UnitState[] board, Seat seat)
            {
                for (int i = 0; i < BoardState.CellCount; i++)
                {
                    var u = board[i];
                    if (u == null || !u.Alive) continue;
                    float r = u.Stats.GetCurrent(StatType.Readiness);
                    float s = u.Stats.GetCurrent(StatType.Speed);
                    float steps;
                    if (r >= target) steps = 0f;
                    else if (s <= 0f) steps = float.PositiveInfinity;
                    else steps = (target - r) / s;
                    candidates.Add((seat, i, u.Id, r, s, steps));
                }
            }

            AddBoard(state.LeftBoard, Seat.Left);
            AddBoard(state.RightBoard, Seat.Right);

            if (candidates.Count == 0)
            {
                actorSeat = Seat.Left;
                actorIndex = 0;
                return 0f;
            }

            float minSteps = float.PositiveInfinity;
            foreach (var c in candidates)
                if (c.steps < minSteps) minSteps = c.steps;

            if (float.IsPositiveInfinity(minSteps))
            {
                var pick = candidates[rng.Next(candidates.Count)];
                actorSeat = pick.seat;
                actorIndex = pick.index;
                return 0f;
            }

            void Advance(UnitState[] board)
            {
                if (minSteps <= 0f)
                    return;

                for (int i = 0; i < BoardState.CellCount; i++)
                {
                    var u = board[i];
                    if (u == null || !u.Alive) continue;
                    float s = u.Stats.GetCurrent(StatType.Speed);
                    if (s > 0f)
                        u.Stats.IncrementCurrent(StatType.Readiness, s * minSteps);
                }
            }

            Advance(state.LeftBoard);
            Advance(state.RightBoard);

            if (advances != null)
            {
                for (int i = 0; i < candidates.Count; i++)
                {
                    var c = candidates[i];
                    var board = c.seat == Seat.Left ? state.LeftBoard : state.RightBoard;
                    float end = c.readiness;
                    if (board != null && c.index >= 0 && c.index < board.Length && board[c.index] != null)
                        end = board[c.index].Stats.GetCurrent(StatType.Readiness);
                    advances.Add(new ReadinessAdvance(c.seat, c.index, c.unitId ?? string.Empty, c.readiness, end));
                }
            }

            var close = new List<(Seat seat, int index, float speed)>();
            foreach (var c in candidates)
            {
                if (Math.Abs(c.steps - minSteps) <= epsSteps)
                    close.Add((c.seat, c.index, c.speed));
            }

            if (close.Count == 1)
            {
                actorSeat = close[0].seat;
                actorIndex = close[0].index;
                return minSteps;
            }

            close.Sort((a, b) => a.speed.CompareTo(b.speed));
            var bestSpeed = close[0].speed;
            var bestGroup = new List<(Seat seat, int index)> { (close[0].seat, close[0].index) };
            for (int i = 1; i < close.Count; i++)
            {
                if (Math.Abs(close[i].speed - bestSpeed) <= epsSpeed)
                    bestGroup.Add((close[i].seat, close[i].index));
                else
                    break;
            }

            var chosen = bestGroup[rng.Next(bestGroup.Count)];
            actorSeat = chosen.seat;
            actorIndex = chosen.index;
            return minSteps;
        }
    }
}

