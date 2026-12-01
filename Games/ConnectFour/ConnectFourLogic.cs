using System;

namespace gamelibrary4.Games.ConnectFour
{
    public enum GameStatus
    {
        Playing,
        RedWin,
        YellowWin,
        Draw
    }

    /// <summary>
    /// Чистая логика «Четыре в ряд» без UI. Покрывается юнит-тестами.
    /// </summary>
    public class ConnectFourLogic
    {
        private readonly ConnectFourBoard _board;

        public ConnectFourLogic(ConnectFourBoard board)
        {
            _board = board;
        }

        public ConnectFourBoard Board => _board;

        public Cell CurrentPlayer =>
            _board.RedToMove ? Cell.Red : Cell.Yellow;

        /// <summary>Сбросить шашку в столбец. Возвращает ряд, куда упала, или -1 при недопустимом ходе.</summary>
        public int Drop(int col)
        {
            if (GetStatus() != GameStatus.Playing) return -1;

            int row = _board.GetDropRow(col);
            if (row < 0) return -1;

            var player = CurrentPlayer;
            _board.Cells[row, col] = player;

            if (!HasFourInRow(row, col, player))
                _board.RedToMove = !_board.RedToMove;

            return row;
        }

        public GameStatus GetStatus()
        {
            if (HasFourInRowAnywhere(Cell.Red)) return GameStatus.RedWin;
            if (HasFourInRowAnywhere(Cell.Yellow)) return GameStatus.YellowWin;
            if (_board.IsFull()) return GameStatus.Draw;
            return GameStatus.Playing;
        }

        private bool HasFourInRowAnywhere(Cell player)
        {
            for (int r = 0; r < ConnectFourBoard.Rows; r++)
                for (int c = 0; c < ConnectFourBoard.Columns; c++)
                    if (_board.Cells[r, c] == player && HasFourInRow(r, c, player))
                        return true;
            return false;
        }

        /// <summary>Проверка 4 в ряд, проходящих через клетку (row, col).</summary>
        public bool HasFourInRow(int row, int col, Cell player)
        {
            if (_board.Cells[row, col] != player) return false;

            return CountDirection(row, col, player, 0, 1) >= ConnectFourBoard.WinLength   // горизонталь
                || CountDirection(row, col, player, 1, 0) >= ConnectFourBoard.WinLength   // вертикаль
                || CountDirection(row, col, player, 1, 1) >= ConnectFourBoard.WinLength   // диагональ ↘
                || CountDirection(row, col, player, 1, -1) >= ConnectFourBoard.WinLength; // диагональ ↙
        }

        private int CountDirection(int row, int col, Cell player, int dr, int dc)
        {
            int count = 1;

            for (int step = 1; step < ConnectFourBoard.WinLength; step++)
            {
                int r = row + dr * step, c = col + dc * step;
                if (!ConnectFourBoard.InBounds(r, c) || _board.Cells[r, c] != player) break;
                count++;
            }
            for (int step = 1; step < ConnectFourBoard.WinLength; step++)
            {
                int r = row - dr * step, c = col - dc * step;
                if (!ConnectFourBoard.InBounds(r, c) || _board.Cells[r, c] != player) break;
                count++;
            }

            return count;
        }
    }
}