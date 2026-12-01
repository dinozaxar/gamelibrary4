using System.Windows;
using gamelibrary4.Services;
using gamelibrary4.Views;

namespace gamelibrary4
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            SettingsService.Load();          // или как у вас называется
            ThemeService.InitializeFromSettings();
            LocalizationService.InitializeFromSettings();   // ← ДОБАВИТЬ

            if (!LicenseService.CheckAppIntegrity())
            {
                MessageBox.Show("Файлы приложения повреждены или изменены.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
                return;
            }

            // Проверяем лицензию при старте
            if (!LicenseService.IsLicenseValid())
            {
                var dialog = MessageBox.Show(
                    "Лицензия не найдена или недействительна.\n\n" +
                    "Сгенерировать пробную лицензию для этого ПК?",
                    "Защита gamelibrary4",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (dialog == MessageBoxResult.Yes)
                {
                    LicenseService.GenerateLocalLicense();
                    MessageBox.Show("Лицензия успешно активирована! Перезапустите приложение.",
                                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // Завершаем работу, чтобы пользователь перезапустил
                Shutdown();
            }
            // Если лицензия валидна — MainWindow запустится сам (через StartupUri)
        }
    }
}