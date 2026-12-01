using System;
using System.Linq;
using System.Windows;

namespace gamelibrary4.Services
{
    public enum AppLanguage
    {
        Russian,
        English
    }

    public static class LocalizationService
    {
        private const string RuUri = "Styles/Strings.ru.xaml";
        private const string EnUri = "Styles/Strings.en.xaml";

        public static AppLanguage Current { get; private set; } = AppLanguage.Russian;

        /// <summary>Событие: язык изменён (экраны с DynamicResource обновятся сами).</summary>
        public static event Action LanguageChanged;

        public static void Apply(AppLanguage lang)
        {
            var uri = new Uri(lang == AppLanguage.Russian ? RuUri : EnUri, UriKind.Relative);
            var dict = new ResourceDictionary { Source = uri };

            var appDict = Application.Current.Resources.MergedDictionaries;

            // ищем старый словарь строк и заменяем
            var old = appDict.FirstOrDefault(d =>
                d.Source != null &&
                (d.Source.OriginalString.Contains("Strings.ru") ||
                 d.Source.OriginalString.Contains("Strings.en")));

            if (old != null)
            {
                int index = appDict.IndexOf(old);
                appDict[index] = dict;
            }
            else
            {
                appDict.Add(dict);
            }

            Current = lang;

            // сохраняем в настройки
            SettingsService.Current.Language = lang.ToString();
            SettingsService.Save();

            LanguageChanged?.Invoke();
        }

        public static void Toggle()
        {
            Apply(Current == AppLanguage.Russian ? AppLanguage.English : AppLanguage.Russian);
        }

        public static void InitializeFromSettings()
        {
            if (Enum.TryParse<AppLanguage>(SettingsService.Current.Language, out var saved))
                Apply(saved);
            else
                Apply(AppLanguage.Russian);
        }

        /// <summary>Хелпер для получения строки из кода: LocalizationService.Get("Menu_Home").</summary>
        public static string Get(string key)
        {
            var value = Application.Current.TryFindResource(key);
            return value as string ?? key;
        }
    }
}