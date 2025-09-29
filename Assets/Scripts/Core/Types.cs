using System;

namespace Autobattler2D.Core
{
    public enum Seat : byte
    {
        Left = 0,
        Right = 1
    }

    public struct ActorCell
    {
        public Cell Cell;
        public string UnitTypeKey;

        public ActorCell(int row, int col, string unitTypeKey)
        {
            Cell = new Cell(row, col);
            UnitTypeKey = unitTypeKey;
        }
    }

    [Serializable]
    public struct Cell
    {
        public int Row;
        public int Col;

        public Cell(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public int Index => Row * 3 + Col;
    }
}
