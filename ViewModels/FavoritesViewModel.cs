using System.Collections.ObjectModel;
using System.Windows.Input;
using CityExplore.Models;
using CityExplore.Services;

namespace CityExplore.ViewModels;

public class FavoritesViewModel : BaseViewModel
{
    private readonly DatabaseService databaseService;
    private readonly LocalizationService localizationService;
    private bool isEmpty;

    public ObservableCollection<Place> Favorites { get; } = new();

    public ICommand LoadFavoritesCommand { get; }
    public ICommand DeleteFavoriteCommand { get; }

    public bool IsEmpty
    {
        get => isEmpty;
        set => SetProperty(ref isEmpty, value);
    }

    public string FavoritesSubtitle => localizationService["FavoritesSubtitle"];
    public string EmptyText => localizationService["NoFavorites"];
    public string EmptyHintText => localizationService["NoFavoritesHint"];
    public string RemoveText => localizationService["Remove"];

    public FavoritesViewModel(DatabaseService databaseService, LocalizationService localizationService)
    {
        this.databaseService = databaseService;
        this.localizationService = localizationService;

        LoadFavoritesCommand = new Command(async () => await LoadFavoritesAsync());
        DeleteFavoriteCommand = new Command<Place>(async place => await DeleteFavoriteAsync(place));

        localizationService.LanguageChanged += async (_, _) =>
        {
            RefreshTexts();
            await LoadFavoritesAsync();
        };

        RefreshTexts();
    }

    public async Task LoadFavoritesAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;

        try
        {
            var favorites = await databaseService.GetFavoritesAsync();

            Favorites.Clear();

            foreach (var place in favorites)
            {
                place.CategoryTitle = LocalizedCategoryTitle(place.CategoryKey);
                Favorites.Add(place);
            }

            IsEmpty = Favorites.Count == 0;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteFavoriteAsync(Place? place)
    {
        if (place is null)
            return;

        await databaseService.DeleteFavoriteAsync(place);
        await LoadFavoritesAsync();
    }

    private void RefreshTexts()
    {
        Title = localizationService["FavoritesTitle"];
        OnPropertyChanged(nameof(FavoritesSubtitle));
        OnPropertyChanged(nameof(EmptyText));
        OnPropertyChanged(nameof(EmptyHintText));
        OnPropertyChanged(nameof(RemoveText));
    }

    private string LocalizedCategoryTitle(string key) => key switch
    {
        "History" => localizationService["History"],
        "Parks" => localizationService["Parks"],
        "Food" => localizationService["Food"],
        "Culture" => localizationService["CultureCategory"],
        "Sea" => localizationService["Sea"],
        _ => key
    };
}
