using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using gamelibrary4.Core;
using gamelibrary4.Games.Checkers;

namespace gamelibrary4.Games.Checkers
{
    public partial class CheckersView : UserControl, IGameControl
    {
        public string GameId => "checkers";
        public string Title => "Шашки";

        private CheckersLogic _logic = null!;
        private (int Row, int Col)? _selected;
        private readonly Border[,] _cells = new Border[CheckersBoard.Size, CheckersBoard.Size];

        public CheckersView()
        {
            InitializeComponent();
            BuildBoard();
            StartGame();
        }

        // ---------- IGameControl ----------
        public void StartGame()
        {
            _logic = new CheckersLogic(new CheckersBoard());
            _selected = null;
            Render();
        }

        public void StopGame()
        {
            // Таймеров/потоков нет — реализовано по контракту.
        }

        // ---------- Доска ----------
        private void BuildBoard()
        {
            BoardGrid.Children.Clear();
            for (int r = 0; r < CheckersBoard.Size; r++)
            {
                for (int c = 0; c < CheckersBoard.Size; c++)
                {
                    bool dark = CheckersBoard.IsDarkCell(r, c);
                    var cell = new Border
                    {
                        Background = dark
                            ? new SolidColorBrush(Color.FromRgb(0x5A, 0x3A, 0x1F))
                            : new SolidColorBrush(Color.FromRgb(0xE8, 0xD5, 0xB0)),
                        Tag = (r, c),
                        Child = new Grid()
                    };
                    cell.MouseLeftButtonDown += Cell_Click;
                    _cells[r, c] = cell;
                    BoardGrid.Children.Add(cell);
                }
            }
        }

        private void Render()
        {
            for (int r = 0; r < CheckersBoard.Size; r++)
                for (int c = 0; c < CheckersBoard.Size; c++)
                {
                    var grid = (Grid)_cells[r, c].Child;
                    grid.Children.Clear();
                    _cells[r, c].BorderBrush = Brushes.Transparent;
                    _cells[r, c].BorderThickness = new Thickness(0);

                    var piece = _logic.Board.Cells[r, c];
                    if (piece == PieceType.Empty) continue;

                    var ellipse = new Ellipse
                    {
                        Width = 52,
                        Height = 52,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    bool white = CheckersBoard.IsWhite(piece);
                    ellipse.Fill = white
                        ? new SolidColorBrush(Color.FromRgb(0xF5, 0xF0, 0xE0))
                        : new SolidColorBrush(Color.FromRgb(0x22, 0x22, 0x22));
                    ellipse.Stroke = new SolidColorBrush(Color.FromRgb(0x11, 0x11, 0x11));
                    ellipse.StrokeThickness = 2;

                    if (CheckersBoard.IsKing(piece))
                    {
                        var crown = new TextBlock
                        {
                            Text = "♛",
                            FontSize = 24,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center,
                            Foreground = white
                                ? new SolidColorBrush(Color.FromRgb(0xB0, 0x7A, 0x00))
                                : new SolidColorBrush(Color.FromRgb(0xF0, 0xC4, 0x3A))
                        };
                        var holder = new Grid();
                        holder.Children.Add(ellipse);
                        holder.Children.Add(crown);
                        grid.Children.Add(holder);
                    }
                    else
                    {
                        grid.Children.Add(ellipse);
                    }
                }

            if (_selected.HasValue)
            {
                var cell = _cells[_selected.Value.Row, _selected.Value.Col];
                cell.BorderBrush = new SolidColorBrush(Color.FromRgb(0x7C, 0x9C, 0xFF));
                cell.BorderThickness = new Thickness(3);
            }

            if (_logic.HasPendingChain)
                StatusText.Text = _logic.Board.WhiteToMove ? "Белые бьют (продолжайте)" : "Чёрные бьют (продолжайте)";
            else
                StatusText.Text = _logic.Board.WhiteToMove ? "Ход белых" : "Ход чёрных";

            var status = _logic.GetStatus();
            if (status != GameStatus.Playing)
            {
                string result = status switch
                {
                    GameStatus.WhiteWin => "Победа белых!",
                    GameStatus.BlackWin => "Победа чёрных!",
                    GameStatus.Draw => "Ничья",
                    _ => ""
                };
                StatusText.Text = result;
                MessageBox.Show(result, "Игра окончена", MessageBoxButton.OK, MessageBoxImage.Information);
                // При желании — заменить на ваш GameResultWindow из 1.0.2.
            }
        }

        private void Cell_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_logic is null) return;
            if (_logic.GetStatus() != GameStatus.Playing) return;

            var cell = (Border)sender;
            var (r, c) = ((int, int))cell.Tag;
            var piece = _logic.Board.Cells[r, c];
            var legal = _logic.GetAllLegalMoves();

            if (_selected.HasValue)
            {
                var move = legal.Find(m =>
                    m.FromRow == _selected.Value.Row && m.FromCol == _selected.Value.Col &&
                    m.ToRow == r && m.ToCol == c);

                if (move != null)
                {
                    _logic.TryMakeMove(move);
                    _selected = _logic.HasPendingChain ? _logic.ChainCell : null;
                    Render();
                    return;
                }
            }

            if (piece != PieceType.Empty && _logic.Board.BelongsToCurrentPlayer(piece))
            {
                if (_logic.HasPendingChain && (_logic.ChainCell.Value.Row != r || _logic.ChainCell.Value.Col != c))
                    return;

                _selected = (r, c);
                Render();
                return;
            }

            _selected = null;
            Render();
        }

        private void NewGame_Click(object sender, RoutedEventArgs e) => StartGame();

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            StopGame();
            // Здесь — возврат на главный экран через ваш навигационный сервис.
        }
    }
}