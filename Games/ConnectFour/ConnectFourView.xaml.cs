using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using gamelibrary4.Core;

namespace gamelibrary4.Games.ConnectFour
{
    public partial class ConnectFourView : UserControl, IGameControl
    {
        public string GameId => "connect4";
        public string Title => "Четыре в ряд";

        private ConnectFourLogic _logic = null!;
        private readonly Ellipse[,] _cells = new Ellipse[ConnectFourBoard.Rows, ConnectFourBoard.Columns];
        private readonly Button[] _dropButtons = new Button[ConnectFourBoard.Columns];

        public ConnectFourView()
        {
            InitializeComponent();
            BuildBoard();
            StartGame();
        }

        // ---------- IGameControl ----------
        public void StartGame()
        {
            _logic = new ConnectFourLogic(new ConnectFourBoard());
            Render();
        }

        public void StopGame()
        {
            // Таймеров/потоков нет — реализовано по контракту.
        }

        // ---------- Построение поля ----------
        private void BuildBoard()
        {
            BoardGrid.Children.Clear();
            DropButtons.Children.Clear();

            // Шашки
            for (int r = 0; r < ConnectFourBoard.Rows; r++)
            {
                for (int c = 0; c < ConnectFourBoard.Columns; c++)
                {
                    var ellipse = new Ellipse
                    {
                        Width = 70,
                        Height = 70,
                        Margin = new Thickness(4),
                        Fill = new SolidColorBrush(Color.FromRgb(0xF0, 0xF0, 0xF0))
                    };
                    _cells[r, c] = ellipse;
                    BoardGrid.Children.Add(ellipse);
                }
            }

            // Кнопки сброса
            for (int c = 0; c < ConnectFourBoard.Columns; c++)
            {
                int col = c;
                var btn = new Button
                {
                    Content = "▼",
                    FontSize = 18,
                    Margin = new Thickness(4, 0, 4, 0),
                    Padding = new Thickness(0, 4, 0, 4)
                };
                btn.Click += (_, _) => OnDrop(col);
                _dropButtons[c] = btn;
                DropButtons.Children.Add(btn);
            }
        }

        // ---------- Отрисовка ----------
        private void Render()
        {
            for (int r = 0; r < ConnectFourBoard.Rows; r++)
                for (int c = 0; c < ConnectFourBoard.Columns; c++)
                {
                    var cell = _logic.Board.Cells[r, c];
                    _cells[r, c].Fill = cell switch
                    {
                        Cell.Red => new SolidColorBrush(Color.FromRgb(0xE0, 0x30, 0x30)),
                        Cell.Yellow => new SolidColorBrush(Color.FromRgb(0xF0, 0xC0, 0x20)),
                        _ => new SolidColorBrush(Color.FromRgb(0xF0, 0xF0, 0xF0))
                    };
                }

            StatusText.Text = _logic.CurrentPlayer == Cell.Red ? "Ход красных" : "Ход жёлтых";

            var status = _logic.GetStatus();
            if (status != GameStatus.Playing)
            {
                string result = status switch
                {
                    GameStatus.RedWin => "Победа красных!",
                    GameStatus.YellowWin => "Победа жёлтых!",
                    GameStatus.Draw => "Ничья",
                    _ => ""
                };
                StatusText.Text = result;
                MessageBox.Show(result, "Игра окончена", MessageBoxButton.OK, MessageBoxImage.Information);
                // При желании — заменить на GameResultWindow из 1.0.2.
            }
        }

        // ---------- Ход ----------
        private void OnDrop(int col)
        {
            if (_logic.GetStatus() != GameStatus.Playing) return;
            _logic.Drop(col);
            Render();
        }

        private void NewGame_Click(object sender, RoutedEventArgs e) => StartGame();

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            StopGame();
            // Возврат на главный экран через навигационный сервис.
        }
    }
}