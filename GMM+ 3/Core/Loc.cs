using System.Windows;

namespace GMM__3.Core
{
    public static class Loc
    {
        public static event Action? LanguageChanged;

        public static string Get(string key)
            => Application.Current.TryFindResource(key) as string ?? key;

        public static string Format(string key, params object[] args)
            => string.Format(Get(key), args);

        public static void SetLanguage(string languageCode)
        {
            var dictionaries = Application.Current.Resources.MergedDictionaries;
            var existingLangDict = dictionaries.FirstOrDefault(d =>
                d.Source != null && d.Source.OriginalString.StartsWith("Localization/Strings.", StringComparison.OrdinalIgnoreCase));

            if (existingLangDict != null)
                dictionaries.Remove(existingLangDict);

            string uri = languageCode.Equals("it", StringComparison.OrdinalIgnoreCase)
                ? "Localization/Strings.it.xaml"
                : "Localization/Strings.en.xaml";

            dictionaries.Add(new ResourceDictionary { Source = new Uri(uri, UriKind.Relative) });
            LanguageChanged?.Invoke();
        }
    }
}
