using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using gamelibrary4.Services;

namespace gamelibrary4.Views
{
    public partial class SettingsView : UserControl
    {
        private bool _initializing = true;

        public SettingsView()
        {
            InitializeComponent();
            Loaded += SettingsView_Loaded;
        }

        private void SettingsView_Loaded(object sender, RoutedEventArgs e)
        {
            _initializing = true;

            // Тема
            ThemeDark.IsChecked = ThemeService.Current == AppTheme.Dark;
            ThemeLight.IsChecked = ThemeService.Current == AppTheme.Light;

            // Язык
            LangRu.IsChecked = LocalizationService.Current == AppLanguage.Russian;
            LangEn.IsChecked = LocalizationService.Current == AppLanguage.English;

            // Громкость
            VolumeSlider.Value = SettingsService.Current.Volume;
            VolumeValueText.Text = $"{(int)(SettingsService.Current.Volume * 100)}%";

            // Shuffle
            ShuffleCheck.IsChecked = SettingsService.Current.Shuffle;

            _initializing = false;
        }

        // ---------- Тема ----------
        private void ThemeDark_Checked(object sender, RoutedEventArgs e)
        {
            if (_initializing) return;
            ThemeService.Apply(AppTheme.Dark);
        }

        private void ThemeLight_Checked(object sender, RoutedEventArgs e)
        {
            if (_initializing) return;
            ThemeService.Apply(AppTheme.Light);
        }

        // ---------- Язык ----------
        private void LangRu_Checked(object sender, RoutedEventArgs e)
        {
            if (_initializing) return;
            LocalizationService.Apply(AppLanguage.Russian);
        }

        private void LangEn_Checked(object sender, RoutedEventArgs e)
        {
            if (_initializing) return;
            LocalizationService.Apply(AppLanguage.English);
        }

        // ---------- Громкость ----------
        private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_initializing) return;

            SettingsService.Current.Volume = e.NewValue;
            SettingsService.Save();

            VolumeValueText.Text = $"{(int)(e.NewValue * 100)}%";

            // Если у вас есть MusicService / PlayerService — продублируйте громкость туда:
            // MusicService.SetVolume(e.NewValue);
        }

        // ---------- Shuffle ----------
        private void ShuffleCheck_Click(object sender, RoutedEventArgs e)
        {
            if (_initializing) return;

            SettingsService.Current.Shuffle = ShuffleCheck.IsChecked == true;
            SettingsService.Save();

            // MusicService.SetShuffle(...);
        }

        // ---------- Папки ----------
        private void OpenData_Click(object sender, RoutedEventArgs e)
        {
            OpenFolder(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "gamelibrary4"));
        }

        private void OpenPlugins_Click(object sender, RoutedEventArgs e)
        {
            OpenFolder(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "gamelibrary4", "plugins"));
        }

        private void OpenFolder(string path)
        {
            try
            {
                Directory.CreateDirectory(path);
                Process.Start(new ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть папку: " + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // ---------- Назад ----------
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            // Возврат на главный экран. Зависит от вашей навигации:
            // NavigationService?.GoBack();   — если используется Frame
            // или через ваш сервис навигации.
        }
    }
}