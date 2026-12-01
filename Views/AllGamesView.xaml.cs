using gamelibrary4.Contracts;
using gamelibrary4.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace gamelibrary4.Views
{
    public partial class AllGamesView : UserControl
    {
        public event Action<string> GameRequested;

        public AllGamesView()
        {
            InitializeComponent();
            LoadGames();
        }

        private void LoadGames()
        {
            var modules = GameRegistry.Modules.ToList();

            var rows = modules.Select(m => new GameRow
            {
                Key = m.Key,
                Title = m.Title,
                Emoji = m.Emoji,
                Description = m.Description,
                IsFavorite = UserService.IsFavorite(m.Key)
            }).ToList();

            // Сортировка
            string sortTag = (SortCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Fav";
            switch (sortTag)
            {
                case "Fav":
                    rows = rows.OrderByDescending(r => r.IsFavorite)
                               .ThenBy(r => r.Title).ToList();
                    break;
                case "Name":
                    rows = rows.OrderBy(r => r.Title).ToList();
                    break;
                default:
                    rows = rows.OrderBy(r => r.Title).ToList();
                    break;
            }

            // Фильтр
            if (OnlyFavCheck.IsChecked == true)
                rows = rows.Where(r => r.IsFavorite).ToList();

            // Финальные значения для биндингов
            foreach (var r in rows)
            {
                r.StarSymbol = r.IsFavorite ? "★" : "☆";
                r.StarColor = r.IsFavorite
                    ? (Brush)Application.Current.FindResource("CoralBrush")
                    : (Brush)Application.Current.FindResource("MutedTextBrush");
            }

            GamesList.ItemsSource = rows;
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (IsLoaded) LoadGames();
        }

        private void StarButton_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string key = (string)btn.Tag;
            UserService.ToggleFavorite(key);
            LoadGames();
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string key = (string)btn.Tag;
            GameRequested?.Invoke(key);
        }
    }

    public class GameRow
    {
        public string Key { get; set; }
        public string Title { get; set; }
        public string Emoji { get; set; }
        public string Description { get; set; }
        public bool IsFavorite { get; set; }
        public string StarSymbol { get; set; }
        public Brush StarColor { get; set; }
    }
}