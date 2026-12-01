using System;
using System.Collections.Generic;
using System.Linq;

namespace gamelibrary4.Games.Checkers
{
    public enum GameStatus
    {
        Playing,
        WhiteWin,
        BlackWin,
        Draw
    }

    public record Move(
        int FromRow,
        int FromCol,
        int ToRow,
        int ToCol,
        bool IsCapture,
        (int Row, int Col)? Captured);

    /// <summary>
    /// Чистая логика русских шашек без UI. Покрывается юнит-тестами xUnit.
    /// Правила: обязательное взятие, цепочки взятий, превращение в дамку,
    /// дамка ходит/бьёт по диагонали на любое расстояние, ничья по 15 тихим ходам.
    /// </summary>
    public class CheckersLogic
    {
        private readonly CheckersBoard _board;

        private int _quietMoves;
        private const int DrawQuietMovesLimit = 15;

        private (int Row, int Col)? _chainCell;

        public CheckersLogic(CheckersBoard board)
        {
            _board = board;
        }

        public CheckersBoard Board => _board;
        public bool HasPendingChain => _chainCell.HasValue;
        public (int Row, int Col)? ChainCell => _chainCell;

        public List<Move> GetAllLegalMoves()
        {
            var captures = new List<Move>();
            var simple = new List<Move>();

            for (int r = 0; r < CheckersBoard.Size; r++)
            {
                for (int c = 0; c < CheckersBoard.Size; c++)
                {
                    var piece = _board.Cells[r, c];
                    if (piece == PieceType.Empty) continue;
                    if (!_board.BelongsToCurrentPlayer(piece)) continue;

                    if (_chainCell.HasValue && (r != _chainCell.Value.Row || c != _chainCell.Value.Col))
                        continue;

                    var pieceCaptures = GetCaptures(r, c, piece);
                    if (pieceCaptures.Count > 0)
                        captures.AddRange(pieceCaptures);
                    else if (!_chainCell.HasValue)
                        simple.AddRange(GetSimpleMoves(r, c, piece));
                }
            }

            if (_chainCell.HasValue && captures.Count > 0)
                return captures;

            return captures.Count > 0 ? captures : simple;
        }

        private List<Move> GetSimpleMoves(int r, int c, PieceType piece)
        {
            var result = new List<Move>();

            if (CheckersBoard.IsKing(piece))
            {
                foreach (var (dr, dc) in Diagonals)
                {
                    int nr = r + dr, nc = c + dc;
                    while (CheckersBoard.InBounds(nr, nc) && _board.Cells[nr, nc] == PieceType.Empty)
                    {
                        result.Add(new Move(r, c, nr, nc, false, null));
                        nr += dr; nc += dc;
                    }
                }
            }
            else
            {
                int dir = CheckersBoard.IsWhite(piece) ? -1 : 1;
                foreach (int dc in new[] { -1, 1 })
                {
                    int nr = r + dir, nc = c + dc;
                    if (CheckersBoard.InBounds(nr, nc) && _board.Cells[nr, nc] == PieceType.Empty)
                        result.Add(new Move(r, c, nr, nc, false, null));
                }
            }

            return result;
        }

        private List<Move> GetCaptures(int r, int c, PieceType piece)
        {
            var result = new List<Move>();

            if (CheckersBoard.IsKing(piece))
            {
                foreach (var (dr, dc) in Diagonals)
                {
                    int nr = r + dr, nc = c + dc;
                    while (CheckersBoard.InBounds(nr, nc) && _board.Cells[nr, nc] == PieceType.Empty)
                    {
                        nr += dr; nc += dc;
                    }
                    if (!CheckersBoard.InBounds(nr, nc)) continue;
                    if (_board.BelongsToCurrentPlayer(_board.Cells[nr, nc])) continue;

                    int landingR = nr + dr, landingC = nc + dc;
                    while (CheckersBoard.InBounds(landingR, landingC) &&
                           _board.Cells[landingR, landingC] == PieceType.Empty)
                    {
                        result.Add(new Move(r, c, landingR, landingC, true, (nr, nc)));
                        landingR += dr; landingC += dc;
                    }
                }
            }
            else
            {
                foreach (var (dr, dc) in Diagonals)
                {
                    int mr = r + dr, mc = c + dc;
                    int lr = r + 2 * dr, lc = c + 2 * dc;

                    if (!CheckersBoard.InBounds(lr, lc)) continue;
                    if (_board.Cells[lr, lc] != PieceType.Empty) continue;

                    var mid = _board.Cells[mr, mc];
                    if (mid == PieceType.Empty) continue;
                    if (_board.BelongsToCurrentPlayer(mid)) continue;

                    result.Add(new Move(r, c, lr, lc, true, (mr, mc)));
                }
            }

            return result;
        }

        public bool TryMakeMove(Move move)
        {
            var legal = GetAllLegalMoves();
            if (!legal.Any(m => m == move)) return false;

            var piece = _board.Cells[move.FromRow, move.FromCol];
            _board.Cells[move.FromRow, move.FromCol] = PieceType.Empty;
            _board.Cells[move.ToRow, move.ToCol] = piece;

            if (move.IsCapture && move.Captured.HasValue)
                _board.Cells[move.Captured.Value.Row, move.Captured.Value.Col] = PieceType.Empty;

            piece = PromoteIfNeeded(move.ToRow, move.ToCol, piece);
            _board.Cells[move.ToRow, move.ToCol] = piece;

            if (move.IsCapture)
            {
                _chainCell = (move.ToRow, move.ToCol);
                var next = GetCaptures(move.ToRow, move.ToCol, piece);
                if (next.Count > 0)
                {
                    _quietMoves = 0;
                    return true;
                }
            }

            _chainCell = null;
            _board.WhiteToMove = !_board.WhiteToMove;

            if (!move.IsCapture && !CheckersBoard.IsKing(piece))
                _quietMoves++;
            else
                _quietMoves = 0;

            return true;
        }

        private PieceType PromoteIfNeeded(int row, int col, PieceType piece)
        {
            if (piece == PieceType.WhiteMan && row == 0) return PieceType.WhiteKing;
            if (piece == PieceType.BlackMan && row == CheckersBoard.Size - 1) return PieceType.BlackKing;
            return piece;
        }

        public GameStatus GetStatus()
        {
            bool hasPiecesForCurrent = AnyPieces(_board.WhiteToMove);
            if (!hasPiecesForCurrent)
                return _board.WhiteToMove ? GameStatus.BlackWin : GameStatus.WhiteWin;

            var moves = GetAllLegalMoves();
            if (moves.Count == 0)
                return _board.WhiteToMove ? GameStatus.BlackWin : GameStatus.WhiteWin;

            if (_quietMoves >= DrawQuietMovesLimit)
                return GameStatus.Draw;

            return GameStatus.Playing;
        }

        private bool AnyPieces(bool white)
        {
            for (int r = 0; r < CheckersBoard.Size; r++)
                for (int c = 0; c < CheckersBoard.Size; c++)
                {
                    var p = _board.Cells[r, c];
                    if (white ? CheckersBoard.IsWhite(p) : CheckersBoard.IsBlack(p))
                        return true;
                }
            return false;
        }

        private static readonly (int dr, int dc)[] Diagonals =
        {
            (-1, -1), (-1, 1), (1, -1), (1, 1)
        };
    }
}