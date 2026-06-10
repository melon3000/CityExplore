using System.Collections.ObjectModel;
using System.Windows.Input;
using CityExplore.Services;

namespace CityExplore.ViewModels;

public class LanguageOption : BaseViewModel
{
    private bool isSelected;

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public bool IsSelected
    {
        get => isSelected;
        set => SetProperty(ref isSelected, value);
    }
}

//new LanguageOption
//{
//        Code = "ru", 
//    Name = "Русский", 
//    IsSelected = true 
//}
public class SettingsViewModel : BaseViewModel
{
    private readonly LocalizationService localizationService;

    public ObservableCollection<LanguageOption> Languages { get; } = new();

    public ICommand ChangeLanguageCommand { get; }

    public string SettingsSubtitle => localizationService["SettingsSubtitle"];
    public string LanguageText => localizationService["Language"];
    public string SelectLanguageText => localizationService["SelectLanguage"];
    public string LanguageSavedText => localizationService["LanguageSaved"];

    public SettingsViewModel(LocalizationService localizationService)
    {
        this.localizationService = localizationService;

        ChangeLanguageCommand = new Command<LanguageOption>(ChangeLanguage);
        localizationService.LanguageChanged += (_, _) => RefreshTexts();

        RefreshTexts();
    }

    private void ChangeLanguage(LanguageOption? option)
    {
        if (option is null)
            return;

        localizationService.SetLanguage(option.Code);
    }

    private void RefreshTexts()
    {
        Title = localizationService["SettingsTitle"];
        OnPropertyChanged(nameof(SettingsSubtitle));
        OnPropertyChanged(nameof(LanguageText));
        OnPropertyChanged(nameof(SelectLanguageText));
        OnPropertyChanged(nameof(LanguageSavedText));

        Languages.Clear();
        Languages.Add(new LanguageOption { Code = "et", Name = "Eesti", IsSelected = localizationService.CurrentLanguageCode == "et" });
        Languages.Add(new LanguageOption { Code = "en", Name = "English", IsSelected = localizationService.CurrentLanguageCode == "en" });
        Languages.Add(new LanguageOption { Code = "ru", Name = "Русский", IsSelected = localizationService.CurrentLanguageCode == "ru" });
    }
}
