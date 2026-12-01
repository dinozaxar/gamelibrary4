using System.Windows;

namespace gamelibrary4.Views
{
    public partial class GameResultWindow : Window
    {
        public GameResultWindow(string title, string message, bool isWin)
        {
            InitializeComponent();
            TitleText.Text = title;
            MessageText.Text = message;

            if (isWin)
            {
                EmojiText.Text = "🏆";
                TitleText.Foreground = (System.Windows.Media.Brush)Application.Current.FindResource("CoralBrush");
            }
            else
            {
                EmojiText.Text = "😔";
                TitleText.Foreground = (System.Windows.Media.Brush)Application.Current.FindResource("TextBrush");
                OkButton.Background = (System.Windows.Media.Brush)Application.Current.FindResource("OverlayMediumBrush");
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}