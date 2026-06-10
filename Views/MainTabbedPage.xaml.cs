using CityExplore.Services;

namespace CityExplore.Views;

public partial class MainTabbedPage : TabbedPage
{
    private readonly LocalizationService localizationService;

    public MainTabbedPage(
        ExplorePage explorePage,
        FavoritesPage favoritesPage,
        SettingsPage settingsPage,
        LocalizationService localizationService)
    {
        InitializeComponent();

        this.localizationService = localizationService;

        Children.Clear();
        Children.Add(explorePage);
        Children.Add(favoritesPage);
        Children.Add(settingsPage);

        localizationService.LanguageChanged += (_, _) => UpdateTabTitles();
        UpdateTabTitles();
    }

    private void UpdateTabTitles()
    {
        if (Children.Count < 3)
            return;

        Children[0].Title = localizationService["ExploreTitle"];
        Children[1].Title = localizationService["FavoritesTitle"];
        Children[2].Title = localizationService["SettingsTitle"];
    }
}
