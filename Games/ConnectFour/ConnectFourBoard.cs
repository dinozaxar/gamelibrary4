using System;

namespace gamelibrary4.Games.ConnectFour
{
    public enum Cell
    {
        Empty,
        Red,
        Yellow
    }

    /// <summary>
    /// Доска 7 столбцов × 6 строк. Красные ходят первыми.
    /// Строка 0 — верх, строка 5 — низ (куда падают шашки).
    /// </summary>
    public class ConnectFourBoard
    {
        public const int Columns = 7;
        public const int Rows = 6;
        public const int WinLength = 4;

        public Cell[,] Cells { get; } = new Cell[Rows, Columns];

        /// <summary>true — ход красных, false — жёлтых.</summary>
        public bool RedToMove { get; set; } = true;

        public ConnectFourBoard()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns; c++)
                    Cells[r, c] = Cell.Empty;
        }

        public static bool InBounds(int row, int col) =>
            row >= 0 && row < Rows && col >= 0 && col < Columns;

        public static Cell Opponent(Cell cell) =>
            cell == Cell.Red ? Cell.Yellow : Cell.Red;

        /// <summary>Первый свободный ряд в столбце (снизу вверх) или -1, если столбец полон.</summary>
        public int GetDropRow(int col)
        {
            if (col < 0 || col >= Columns) return -1;
            for (int r = Rows - 1; r >= 0; r--)
                if (Cells[r, col] == Cell.Empty)
                    return r;
            return -1;
        }

        public bool IsFull()
        {
            for (int c = 0; c < Columns; c++)
                if (Cells[0, c] == Cell.Empty)
                    return false;
            return true;
        }
    }
}