using System;

namespace gamelibrary4.Games.TicTacToe
{
    /// <summary>
    /// Логика крестиков-ноликов N×N. Никакого UI, никакой сети.
    /// Доска: массив N*N символов. ' ' = пусто, 'X' / 'O' = занято.
    /// Победа — WinLength в ряд по горизонтали/вертикали/диагоналям.
    /// </summary>
    public class TicTacToeGame
    {
        private char[] _cells = Array.Empty<char>();

        public int Size { get; private set; }
        public int WinLength { get; private set; }

        public TicTacToeGame(int size = 3, int winLength = 3)
        {
            Reset(size, winLength);
        }

        public char this[int x, int y] => _cells[y * Size + x];

        public void Set(int x, int y, char value) => _cells[y * Size + x] = value;

        public bool IsEmpty(int x, int y) => _cells[y * Size + x] == ' ';

        /// <summary>Очистить доску (с сохранением размера).</summary>
        public void Reset() => Reset(Size, WinLength);

        public void Reset(int size, int winLength)
        {
            Size = size;
            WinLength = winLength;
            _cells = new char[size * size];
            for (int i = 0; i < _cells.Length; i++) _cells[i] = ' ';
        }

        /// <summary>Проверка победы. Возвращает 'X', 'O', 'D' (ничья) или ' ' (игра идёт).</summary>
        public char CheckResult()
        {
            // проходим по всем клеткам и проверяем 4 направления из каждой
            int[] dr = { 0, 1, 1, 1 };
            int[] dc = { 1, 0, 1, -1 };

            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    char p = _cells[r * Size + c];
                    if (p == ' ') continue;

                    for (int dir = 0; dir < 4; dir++)
                    {
                        int count = 1;
                        for (int step = 1; step < WinLength; step++)
                        {
                            int nr = r + dr[dir] * step;
                            int nc = c + dc[dir] * step;
                            if (nr < 0 || nr >= Size || nc < 0 || nc >= Size) break;
                            if (_cells[nr * Size + nc] != p) break;
                            count++;
                        }
                        if (count >= WinLength) return p;
                    }
                }
            }

            foreach (var ch in _cells)
                if (ch == ' ') return ' ';

            return 'D';
        }

        public string Serialize() => new string(Array.ConvertAll(_cells, ch => ch == ' ' ? '.' : ch));

        public void Deserialize(string s)
        {
            int len = Math.Min(_cells.Length, s.Length);
            for (int i = 0; i < len; i++)
                _cells[i] = s[i] == '.' ? ' ' : s[i];
        }
    }
}