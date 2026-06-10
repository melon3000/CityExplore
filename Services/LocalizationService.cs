using System.Globalization;
using System.Resources;

namespace CityExplore.Services;

public class LocalizationService
{
    private const string LanguagePreferenceKey = "cityexplorer_language";
    private readonly ResourceManager resourceManager =
        new("CityExplore.Resources.Strings.AppResources", typeof(LocalizationService).Assembly);

    public event EventHandler? LanguageChanged;

    public string CurrentLanguageCode { get; private set; } = "et";

    public string this[string key] => GetString(key);

    public string GetString(string key)
    {
        try
        {
            return resourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        }
        catch
        {
            return key;
        }
    }

    public void LoadSavedLanguage()
    {
        var savedLanguage = Preferences.Default.Get(LanguagePreferenceKey, "et");
        SetLanguage(savedLanguage, save: false);
    }

    public void SetLanguage(string languageCode)
    {
        SetLanguage(languageCode, save: true);
    }

    private void SetLanguage(string languageCode, bool save)
    {
        if (string.IsNullOrWhiteSpace(languageCode))
            languageCode = "et";

        if (languageCode is not ("et" or "en" or "ru"))
            languageCode = "et";

        var culture = new CultureInfo(languageCode);
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;

        CurrentLanguageCode = languageCode;

        if (save)
            Preferences.Default.Set(LanguagePreferenceKey, languageCode);

        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }
}
