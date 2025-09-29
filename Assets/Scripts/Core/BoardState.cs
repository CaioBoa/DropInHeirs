using System;

namespace Autobattler2D.Core
{
    /// <summary>
    /// Estado do combate com DOIS tabuleiros 3×3:
    ///  - LeftBoard  : tabuleiro lógico do assento Seat.Left
    ///  - RightBoard : tabuleiro lógico do assento Seat.Right
    ///
    /// Cada cliente pode solicitar uma "perspectiva" onde o seu próprio tabuleiro
    /// aparece à ESQUERDA e o inimigo à DIREITA (veja PerspectiveFor).
    /// </summary>
    [Serializable]
    public class BoardState
    {
        public const int Rows = 3;
        public const int Cols = 3;
        public const int CellCount = Rows * Cols;

        /// <summary>Tabuleiro do jogador no assento lógico Left.</summary>
        public UnitState[] LeftBoard  = new UnitState[CellCount];

        /// <summary>Tabuleiro do jogador no assento lógico Right.</summary>
        public UnitState[] RightBoard = new UnitState[CellCount];

        /// <summary>Nome do jogador cujo tabuleiro está à esquerda desta perspectiva.</summary>
        public string LeftPlayerName = string.Empty;

        /// <summary>Nome do jogador cujo tabuleiro está à direita desta perspectiva.</summary>
        public string RightPlayerName = string.Empty;

        /// <summary>Contador de rodadas para UI/log.</summary>
        public int Round = 1;

        /// <summary>Converte (row, col) para índice linear 0..8.</summary>
        public static int IndexOf(int row, int col)
        {
            if (row < 0 || row >= Rows) throw new ArgumentOutOfRangeException(nameof(row));
            if (col < 0 || col >= Cols) throw new ArgumentOutOfRangeException(nameof(col));
            return row * Cols + col;
        }

        /// <summary>Converte índice linear 0..8 para (row, col).</summary>
        public static (int row, int col) CoordsOf(int index)
        {
            if (index < 0 || index >= CellCount) throw new ArgumentOutOfRangeException(nameof(index));
            return (index / Cols, index % Cols);
        }

        /// <summary>
        /// Retorna uma cópia profunda do estado (ambos os tabuleiros).
        /// </summary>
        public BoardState Clone()
        {
            var copy = new BoardState
            {
                Round = this.Round,
                LeftPlayerName = this.LeftPlayerName,
                RightPlayerName = this.RightPlayerName
            };
            copy.LeftBoard  = new UnitState[CellCount];
            copy.RightBoard = new UnitState[CellCount];

            for (int i = 0; i < CellCount; i++)
            {
                copy.LeftBoard[i]  = this.LeftBoard[i]?.Clone();
                copy.RightBoard[i] = this.RightBoard[i]?.Clone();
            }
            return copy;
        }

        /// <summary>
        /// Retorna uma cópia profunda com a perspectiva de um cliente:
        /// - Se viewer == Seat.Left  ? mantemos (LeftBoard=meu, RightBoard=inimigo).
        /// - Se viewer == Seat.Right ? invertimos (LeftBoard=meu, RightBoard=inimigo).
        /// OBS: O campo Owner de cada UnitState é preservado (continua indicando o assento lógico).
        /// </summary>
        public BoardState PerspectiveFor(Seat viewer)
        {
            if (viewer == Seat.Left)
            {
                return Clone();
            }
            else // viewer == Seat.Right
            {
                var copy = new BoardState
                {
                    Round = this.Round,
                    LeftPlayerName = this.RightPlayerName,
                    RightPlayerName = this.LeftPlayerName
                };
                copy.LeftBoard  = new UnitState[CellCount];
                copy.RightBoard = new UnitState[CellCount];

                for (int i = 0; i < CellCount; i++)
                {
                    copy.LeftBoard[i]  = this.RightBoard[i]?.Clone(); // meu tabuleiro (Right) vai para a esquerda
                    copy.RightBoard[i] = this.LeftBoard[i]?.Clone();  // inimigo (Left) vai para a direita
                }
                return copy;
            }
        }

        /// <summary>Retorna a referência do array do tabuleiro do assento informado.</summary>
        public UnitState[] BoardOf(Seat seat) => (seat == Seat.Left) ? LeftBoard : RightBoard;

        /// <summary>Retorna a referência do array do tabuleiro do inimigo do assento informado.</summary>
        public UnitState[] EnemyBoardOf(Seat seat) => (seat == Seat.Left) ? RightBoard : LeftBoard;
    }
}
