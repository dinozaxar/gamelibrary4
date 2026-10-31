using gamelibrary4.Contracts;
using gamelibrary4.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace gamelibrary4.Views
{
    public partial class FavoritesView : UserControl
    {
        public event Action<string> GameRequested;

        public FavoritesView()
        {
            InitializeComponent();
            Loaded += (s, e) => LoadFavorites();   // ← перезагружаем при каждом появлении
        }

        private void LoadFavorites()
        {
            var user = UserService.CurrentUser;
            if (user == null) { ShowEmpty(); return; }

            // Защита от null
            var favKeys = user.FavoriteGames ?? new List<string>();

            // Диагностика в окне Вывод (можно потом убрать)
            System.Diagnostics.Debug.WriteLine(
                $"[Favorites] user={user.Login}, favKeys=[{string.Join(",", favKeys)}], " +
                $"modules=[{string.Join(",", GameRegistry.Modules.Select(m => m.Key))}]");

            var items = GameRegistry.Modules
                .Where(m => favKeys.Any(k =>
                    string.Equals(k, m.Key, StringComparison.OrdinalIgnoreCase)))
                .Select(m => new FavoriteRow
                {
                    Key = m.Key,
                    Title = m.Title,
                    Emoji = m.Emoji,
                    Description = m.Description
                })
                .ToList();

            System.Diagnostics.Debug.WriteLine($"[Favorites] found {items.Count} items");

            FavoritesList.ItemsSource = items;

            bool has = items.Count > 0;
            EmptyPanel.Visibility = has ? Visibility.Collapsed : Visibility.Visible;
            FilledPanel.Visibility = has ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ShowEmpty()
        {
            FavoritesList.ItemsSource = null;
            EmptyPanel.Visibility = Visibility.Visible;
            FilledPanel.Visibility = Visibility.Collapsed;
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string key = (string)btn.Tag;
            GameRequested?.Invoke(key);
        }

        private void Card_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.DataContext is FavoriteRow row)
                GameRequested?.Invoke(row.Key);
        }
    }

    public class FavoriteRow
    {
        public string Key { get; set; }
        public string Title { get; set; }
        public string Emoji { get; set; }
        public string Description { get; set; }
    }
}