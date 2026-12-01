using System;

namespace gamelibrary4.Games.Checkers
{
    public enum PieceType
    {
        Empty,
        WhiteMan,
        BlackMan,
        WhiteKing,
        BlackKing
    }

    /// <summary>
    /// Доска 8×8 (русские шашки). Белые внизу (строки 5–7), чёрные сверху (строки 0–2).
    /// Игровые (тёмные) клетки — там, где (row + col) нечётное.
    /// </summary>
    public class CheckersBoard
    {
        public const int Size = 8;

        public PieceType[,] Cells { get; } = new PieceType[Size, Size];
        public bool WhiteToMove { get; set; } = true;

        public CheckersBoard()
        {
            SetupInitialPosition();
        }

        private void SetupInitialPosition()
        {
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    Cells[r, c] = PieceType.Empty;

            for (int r = 0; r < 3; r++)
                for (int c = 0; c < Size; c++)
                    if (IsDarkCell(r, c))
                        Cells[r, c] = PieceType.BlackMan;

            for (int r = 5; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    if (IsDarkCell(r, c))
                        Cells[r, c] = PieceType.WhiteMan;
        }

        public static bool IsDarkCell(int row, int col) => (row + col) % 2 == 1;

        public static bool InBounds(int row, int col) =>
            row >= 0 && row < Size && col >= 0 && col < Size;

        public static bool IsWhite(PieceType p) =>
            p == PieceType.WhiteMan || p == PieceType.WhiteKing;

        public static bool IsBlack(PieceType p) =>
            p == PieceType.BlackMan || p == PieceType.BlackKing;

        public static bool IsKing(PieceType p) =>
            p == PieceType.WhiteKing || p == PieceType.BlackKing;

        public bool BelongsToCurrentPlayer(PieceType p) =>
            WhiteToMove ? IsWhite(p) : IsBlack(p);
    }
}