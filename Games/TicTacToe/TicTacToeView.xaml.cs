using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using gamelibrary4.Games.TicTacToe.Network;

namespace gamelibrary4.Games.TicTacToe
{
    public partial class TicTacToeView : UserControl, gamelibrary4.Core.IGameControl
    {
        private const int DefaultPort = 55555;

        // ---- Сетевое ----
        private GameServer _server;
        private GameClient _client;
        private bool _isHost;
        private bool _isConnected;

        // ---- Игровая логика (у хоста — авторитет) ----
        private TicTacToeGame _game = new TicTacToeGame(3, 3);
        private char _mySymbol;   // 'X' или 'O'
        private char _turn;       // чей ход

        // ---- Доска (пересоздаётся под размер) ----
        private Button[,] _cells = new Button[0, 0];
        private int _boardSize = 3;
        private int _winLength = 3;

        // ---- Реванш ----
        private char _nextFirst = 'X';       // кто начнёт следующую партию
        private bool _rematchRequested;      // мы отправили запрос и ждём ответа

        public TicTacToeView()
        {
            InitializeComponent();
        }

        // ================================================================
        //  ЛОББИ
        // ================================================================
        private void HostButton_Click(object sender, RoutedEventArgs e)
        {
            LobbyErrorText.Visibility = Visibility.Collapsed;

            // читаем выбранный размер поля
            (_boardSize, _winLength) = GetSelectedSizeAndWin();
            _game = new TicTacToeGame(_boardSize, _winLength);

            _isHost = true;
            _mySymbol = 'X';
            _turn = 'X';
            _nextFirst = 'O';            // на реванш первым пойдёт гость
            RoleText.Text = "Хост · X";

            _server = new GameServer(DefaultPort);
            _server.Connected += OnConnectedAsHost;
            _server.MessageReceived += OnMessageReceived;
            _server.Disconnected += OnDisconnected;

            if (!_server.Start())
            {
                ShowLobbyError("Не удалось открыть порт. Возможно, занят.");
                return;
            }

            string ip = GetLocalIp();
            ShowLobbyError($"Ждём подключения...\nВаш IP: {ip}\nПорт: {DefaultPort}\nРазмер поля: {_boardSize}×{_boardSize}\nСкажите другу подключиться к этому IP.", false);
        }

        private void JoinButton_Click(object sender, RoutedEventArgs e)
        {
            LobbyErrorText.Visibility = Visibility.Collapsed;

            string host = HostIpBox.Text.Trim();
            if (string.IsNullOrEmpty(host))
            {
                ShowLobbyError("Введите IP-адрес хоста.");
                return;
            }

            _isHost = false;
            _mySymbol = 'O';
            _turn = 'X';
            RoleText.Text = "Гость · O";
            // размер поля узнаем из init от хоста

            _client = new GameClient();
            _client.Connected += OnConnectedAsGuest;
            _client.MessageReceived += OnMessageReceived;
            _client.Disconnected += OnDisconnected;

            var task = _client.ConnectAsync(host, DefaultPort);
            task.ContinueWith(t =>
            {
                Dispatcher.Invoke(() =>
                {
                    if (t.Result != null)
                    {
                        ShowLobbyError(t.Result);
                        _client = null;
                    }
                });
            });
        }

        private (int size, int win) GetSelectedSizeAndWin()
        {
            if (Size5.IsChecked == true) return (5, 5);
            if (Size4.IsChecked == true) return (4, 4);
            return (3, 3);
        }

        private void OnConnectedAsHost()
        {
            Dispatcher.Invoke(() =>
            {
                _isConnected = true;
                LobbyPanel.Visibility = Visibility.Collapsed;
                GamePanel.Visibility = Visibility.Visible;

                BuildBoard();
                UpdateTurnStatus();
                InfoText.Text = "Соперник подключён. Ваш ход.";
                RematchButton.Visibility = Visibility.Collapsed;

                // handshake: сообщаем размер, первый ход, стартовую доску
                _server?.Send(new NetworkMessage
                {
                    Type = "init",
                    BoardSize = _boardSize,
                    FirstTurn = "X",
                    Turn = _turn.ToString(),
                    Board = _game.Serialize()
                });
            });
        }

        private void OnConnectedAsGuest()
        {
            Dispatcher.Invoke(() =>
            {
                _isConnected = true;
                LobbyPanel.Visibility = Visibility.Collapsed;
                GamePanel.Visibility = Visibility.Visible;
                InfoText.Text = "Подключено. Ждём инициализацию...";
                // BuildBoard() — после получения init
            });
        }

        private void OnDisconnected(string reason)
        {
            Dispatcher.Invoke(() =>
            {
                if (!_isConnected) return;
                _isConnected = false;

                MessageBox.Show(reason, "Соединение потеряно",
                                MessageBoxButton.OK, MessageBoxImage.Warning);

                GamePanel.Visibility = Visibility.Collapsed;
                LobbyPanel.Visibility = Visibility.Visible;
                InfoText.Text = "";
                StatusText.Text = "Ход: X";
                RematchButton.Visibility = Visibility.Collapsed;
                _rematchRequested = false;
            });
        }

        private void LeaveButton_Click(object sender, RoutedEventArgs e)
        {
            CleanupNetwork();
            GamePanel.Visibility = Visibility.Collapsed;
            LobbyPanel.Visibility = Visibility.Visible;
            LobbyErrorText.Visibility = Visibility.Collapsed;
            RematchButton.Visibility = Visibility.Collapsed;
            _rematchRequested = false;
        }

        private void CleanupNetwork()
        {
            _isConnected = false;
            try { _server?.Stop(); } catch { }
            try { _client?.Stop(); } catch { }
            _server = null;
            _client = null;
        }

        // ================================================================
        //  ДОСКА
        // ================================================================
        private void BuildBoard()
        {
            BoardGrid.Children.Clear();
            BoardGrid.Rows = _boardSize;
            BoardGrid.Columns = _boardSize;

            double side = _boardSize == 3 ? 420 : 480;
            BoardGrid.Width = side;
            BoardGrid.Height = side;

            _cells = new Button[_boardSize, _boardSize];

            for (int y = 0; y < _boardSize; y++)
            {
                for (int x = 0; x < _boardSize; x++)
                {
                    var btn = new Button
                    {
                        Width = side / _boardSize - 12,
                        Height = side / _boardSize - 12,
                        Margin = new Thickness(6),
                        FontSize = _boardSize == 3 ? 54 : 40,
                        FontWeight = FontWeights.Bold,
                        Cursor = System.Windows.Input.Cursors.Hand,
                        Tag = (x, y),
                        Focusable = false
                    };

                    btn.Template = BuildCellTemplate();
                    btn.Click += Cell_Click;

                    _cells[x, y] = btn;
                    BoardGrid.Children.Add(btn);
                    RefreshCell(x, y);
                }
            }
        }

        private ControlTemplate BuildCellTemplate()
        {
            var template = new ControlTemplate(typeof(Button));
            var border = new FrameworkElementFactory(typeof(Border), "bd");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(16));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));

            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(presenter);
            template.VisualTree = border;

            var hover = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, (Brush)Application.Current.FindResource("OverlayWeakBrush"), "bd"));
            template.Triggers.Add(hover);

            return template;
        }

        private void RefreshCell(int x, int y)
        {
            var btn = _cells[x, y];
            char c = _game[x, y];

            if (c == ' ')
            {
                btn.Content = "";
                btn.Background = (Brush)FindResource("CellOpenBrush");
            }
            else if (c == 'X')
            {
                btn.Content = "✕";
                btn.Foreground = (Brush)FindResource("XBrush");
                btn.Background = (Brush)FindResource("OverlayWeakBrush");
            }
            else
            {
                btn.Content = "◯";
                btn.Foreground = (Brush)FindResource("OBrush");
                btn.Background = (Brush)FindResource("OverlayWeakBrush");
            }
        }

        private void RefreshBoard()
        {
            for (int y = 0; y < _boardSize; y++)
                for (int x = 0; x < _boardSize; x++)
                    RefreshCell(x, y);
        }

        // ================================================================
        //  ХОДЫ
        // ================================================================
        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            if (!_isConnected) return;
            if (_turn != _mySymbol) return;

            var btn = (Button)sender;
            var (x, y) = ((int, int))btn.Tag;

            if (!_game.IsEmpty(x, y)) return;

            if (_isHost)
            {
                ApplyMove(x, y, _mySymbol);
                SendState();
            }
            else
            {
                var msg = new NetworkMessage
                {
                    Type = "move",
                    X = x,
                    Y = y
                };
                _client?.Send(msg);
                InfoText.Text = "Ход отправлен. Ждём ответа...";
            }
        }

        private void ApplyMove(int x, int y, char symbol)
        {
            _game.Set(x, y, symbol);
            RefreshCell(x, y);

            char result = _game.CheckResult();
            if (result == 'X' || result == 'O')
            {
                _turn = ' ';
                UpdateTurnStatus();
                InfoText.Text = result == _mySymbol ? "🎉 Вы победили!" : "😔 Вы проиграли.";
                ShowRematchButtonAfterGame();
                return;
            }
            if (result == 'D')
            {
                _turn = ' ';
                UpdateTurnStatus();
                InfoText.Text = "🤝 Ничья.";
                ShowRematchButtonAfterGame();
                return;
            }

            _turn = symbol == 'X' ? 'O' : 'X';
            UpdateTurnStatus();
            InfoText.Text = _turn == _mySymbol ? "Ваш ход" : "Ход соперника";
        }

        private void UpdateTurnStatus()
        {
            if (_turn == ' ')
                StatusText.Text = "Игра окончена";
            else
                StatusText.Text = $"Ход: {_turn}";
        }

        // ================================================================
        //  СЕТЕВЫЕ СООБЩЕНИЯ
        // ================================================================
        private void SendState()
        {
            if (!_isHost) return;

            char result = _game.CheckResult();
            string resultStr = result == ' ' ? "" : result.ToString();

            var msg = new NetworkMessage
            {
                Type = "state",
                Board = _game.Serialize(),
                Turn = _turn.ToString(),
                Result = resultStr
            };

            _server?.Send(msg);
        }

        private void OnMessageReceived(NetworkMessage msg)
        {
            Dispatcher.Invoke(() =>
            {
                switch (msg.Type)
                {
                    case "init":
                        // Гость узнаёт размер и стартовое состояние от хоста
                        if (_isHost) return;

                        _boardSize = msg.BoardSize > 0 ? msg.BoardSize : 3;
                        _winLength = _boardSize;
                        _game = new TicTacToeGame(_boardSize, _winLength);
                        _game.Deserialize(msg.Board ?? "");

                        _turn = string.IsNullOrEmpty(msg.Turn) ? 'X' : msg.Turn[0];
                        _nextFirst = !string.IsNullOrEmpty(msg.FirstTurn) ? msg.FirstTurn[0] : 'X';

                        BuildBoard();
                        RefreshBoard();
                        UpdateTurnStatus();
                        InfoText.Text = _turn == _mySymbol ? "Ваш ход" : "Ход соперника";
                        RematchButton.Visibility = Visibility.Collapsed;
                        _rematchRequested = false;
                        break;

                    case "move":
                        if (!_isHost) return;
                        if (_turn != 'O') return;
                        if (msg.X < 0 || msg.X >= _boardSize || msg.Y < 0 || msg.Y >= _boardSize) return;
                        if (!_game.IsEmpty(msg.X, msg.Y)) return;

                        ApplyMove(msg.X, msg.Y, 'O');
                        SendState();
                        break;

                    case "state":
                        if (_isHost) return;

                        _game.Deserialize(msg.Board ?? "");
                        RefreshBoard();

                        _turn = string.IsNullOrEmpty(msg.Turn) ? ' ' : msg.Turn[0];
                        UpdateTurnStatus();

                        if (!string.IsNullOrEmpty(msg.Result))
                        {
                            char res = msg.Result[0];
                            if (res == 'D') InfoText.Text = "🤝 Ничья.";
                            else InfoText.Text = res == _mySymbol ? "🎉 Вы победили!" : "😔 Вы проиграли.";
                            ShowRematchButtonAfterGame();
                        }
                        else
                        {
                            InfoText.Text = _turn == _mySymbol ? "Ваш ход" : "Ход соперника";
                        }
                        break;

                    case "rematch_request":
                        // Соперник предлагает реванш
                        var answer = MessageBox.Show(
                            "Соперник предлагает реванш. Начать новую партию?",
                            "Реванш", MessageBoxButton.YesNo, MessageBoxImage.Question);

                        if (answer == MessageBoxResult.Yes)
                        {
                            if (_isHost)
                            {
                                StartRematchAsHost(msg.FirstTurn);
                            }
                            else
                            {
                                _client?.Send(new NetworkMessage
                                {
                                    Type = "rematch_accept",
                                    BoardSize = _boardSize,
                                    FirstTurn = _nextFirst.ToString()
                                });
                            }
                        }
                        else
                        {
                            if (_isHost) _server?.Send(new NetworkMessage { Type = "rematch_decline" });
                            else _client?.Send(new NetworkMessage { Type = "rematch_decline" });
                        }
                        break;

                    case "rematch_accept":
                        if (!_isHost) return;
                        StartRematchAsHost(msg.FirstTurn);
                        break;

                    case "rematch_decline":
                        _rematchRequested = false;
                        RematchButton.IsEnabled = true;
                        MessageBox.Show("Соперник отклонил реванш.", "Реванш",
                                        MessageBoxButton.OK, MessageBoxImage.Information);
                        break;
                }
            });
        }

        // ================================================================
        //  РЕВАНШ
        // ================================================================
        private void ShowRematchButtonAfterGame()
        {
            RematchButton.Visibility = Visibility.Visible;
            RematchButton.IsEnabled = true;
        }

        private void RematchButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isConnected) return;

            // по очереди: следующий начинающий — противоположный прошлому первому
            _nextFirst = _nextFirst == 'X' ? 'O' : 'X';

            if (_isHost)
            {
                StartRematchAsHost(_nextFirst.ToString());
            }
            else
            {
                _rematchRequested = true;
                RematchButton.IsEnabled = false;
                _client?.Send(new NetworkMessage
                {
                    Type = "rematch_request",
                    BoardSize = _boardSize,
                    FirstTurn = _nextFirst.ToString()
                });
                InfoText.Text = "Запрос реванша отправлен...";
            }
        }

        /// <summary>Хост применяет реванш: новый первый ход, очистка доски, рассылка init.</summary>
        private void StartRematchAsHost(string firstTurn)
        {
            _turn = string.IsNullOrEmpty(firstTurn) ? 'X' : firstTurn[0];
            _nextFirst = _turn == 'X' ? 'O' : 'X';
            _game.Reset(_boardSize, _winLength);
            RefreshBoard();
            UpdateTurnStatus();
            InfoText.Text = _turn == _mySymbol ? "Реванш! Ваш ход" : "Реванш! Ход соперника";
            RematchButton.Visibility = Visibility.Collapsed;
            _rematchRequested = false;

            _server?.Send(new NetworkMessage
            {
                Type = "init",
                BoardSize = _boardSize,
                FirstTurn = _turn.ToString(),
                Turn = _turn.ToString(),
                Board = _game.Serialize()
            });
        }

        // ================================================================
        //  ВСПОМОГАТЕЛЬНОЕ
        // ================================================================
        private void ShowLobbyError(string text, bool isError = true)
        {
            LobbyErrorText.Text = text;
            LobbyErrorText.Foreground = isError
                ? (Brush)FindResource("CoralBrush")
                : (Brush)FindResource("MutedTextBrush");
            LobbyErrorText.Visibility = Visibility.Visible;
        }

        private string GetLocalIp()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                var ip = host.AddressList.FirstOrDefault(a =>
                    a.AddressFamily == AddressFamily.InterNetwork &&
                    !IPAddress.IsLoopback(a));

                return ip?.ToString() ?? "127.0.0.1";
            }
            catch
            {
                return "127.0.0.1";
            }
        }

        // IGameControl
        public void StartGame()
        {
            // при необходимости — сброс в лобби
            CleanupNetwork();
            GamePanel.Visibility = Visibility.Collapsed;
            LobbyPanel.Visibility = Visibility.Visible;
            RematchButton.Visibility = Visibility.Collapsed;
            _rematchRequested = false;
        }

        public void StopGame()
        {
            CleanupNetwork();
            _rematchRequested = false;
        }

        public void Shutdown() => CleanupNetwork();
    }
}