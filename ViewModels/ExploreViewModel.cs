using System.Collections.ObjectModel;
using System.Windows.Input;
using CityExplore.Models;
using CityExplore.Services;

namespace CityExplore.ViewModels;

public class ExploreViewModel : BaseViewModel
{
    private readonly DatabaseService databaseService;
    private readonly LocalizationService localizationService;
    private readonly List<Place> allPlaces = new();
    private string selectedCategoryKey = "History";

    public ObservableCollection<Place> Places { get; } = new();
    public ObservableCollection<Category> Categories { get; } = new();

    public ICommand SelectCategoryCommand { get; }
    public ICommand ShowPlaceCommand { get; }

    public string AppTitle => localizationService["AppTitle"];
    public string ExploreSubtitle => localizationService["ExploreSubtitle"];
    public string CardHintText => localizationService["CardHint"];

    public ExploreViewModel(DatabaseService databaseService, LocalizationService localizationService)
    {
        this.databaseService = databaseService;
        this.localizationService = localizationService;

        SelectCategoryCommand = new Command<Category>(SelectCategory);
        ShowPlaceCommand = new Command<Place>(async place => await ShowPlaceAsync(place));

        localizationService.LanguageChanged += (_, _) => RefreshTexts();

        RefreshTexts();
    }

    private void RefreshTexts()
    {
        Title = localizationService["ExploreTitle"];
        OnPropertyChanged(nameof(AppTitle));
        OnPropertyChanged(nameof(ExploreSubtitle));
        OnPropertyChanged(nameof(CardHintText));

        LoadPlaces();
        LoadCategories();
        FilterPlaces();
    }

    private void LoadCategories()
    {
        Categories.Clear();
        Categories.Add(CreateCategory("History", "🏰", "History"));
        Categories.Add(CreateCategory("Parks", "🌳", "Parks"));
        Categories.Add(CreateCategory("Food", "🍽️", "Food"));
        Categories.Add(CreateCategory("Culture", "🎨", "CultureCategory"));
        Categories.Add(CreateCategory("Sea", "🌊", "Sea"));
    }

    private Category CreateCategory(string key, string emoji, string resourceKey)
    {
        return new Category
        {
            Key = key,
            Emoji = emoji,
            Title = localizationService[resourceKey],
            IsSelected = selectedCategoryKey == key
        };
    }

    private void SelectCategory(Category? category)
    {
        if (category is null)
            return;

        selectedCategoryKey = category.Key;
        LoadCategories();
        FilterPlaces();
    }

    private void FilterPlaces()
    {
        Places.Clear();

        foreach (var place in allPlaces.Where(p => p.CategoryKey == selectedCategoryKey))
            Places.Add(place);
    }

    private async Task ShowPlaceAsync(Place? place)
    {
        if (place is null || IsBusy)
            return;

        var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (mainPage is null)
            return;

        try
        {
            IsBusy = true;

            var shouldAdd = await mainPage.DisplayAlertAsync(
                place.Name,
                place.FullDescription,
                localizationService["AddToFavorites"],
                localizationService["Ok"]);

            if (!shouldAdd)
                return;

            if (await databaseService.IsFavoriteAsync(place.Name))
            {
                await mainPage.DisplayAlertAsync(localizationService["AlreadyFavorite"], place.Name, localizationService["Ok"]);
                return;
            }

            var added = await databaseService.AddFavoriteAsync(place);
            await mainPage.DisplayAlertAsync(
                added ? localizationService["AddedToFavorites"] : localizationService["Error"],
                added ? place.Name : localizationService["ErrorMessage"],
                localizationService["Ok"]);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void LoadPlaces()
    {
        allPlaces.Clear();

        var language = localizationService.CurrentLanguageCode;
        allPlaces.AddRange(language switch
        {
            "ru" => CreateRussianPlaces(),
            "en" => CreateEnglishPlaces(),
            _ => CreateEstonianPlaces()
        });
    }

    private List<Place> CreateEstonianPlaces() => new()
    {
        P("Toompea Castle", "Ajalooline loss ja Eesti parlamendi kodu.", "Toompea loss seisab Toompea mäel ja on üks Tallinna tähtsamaid ajaloolisi sümboleid. Tänapäeval töötab seal Riigikogu.", "toompea_castle.png", "History", "🏰"),
        P("Alexander Nevsky Cathedral", "Võimas õigeusu katedraal kuulsate kuplitega.", "Aleksander Nevski katedraal on rikkalikult kaunistatud kirik Toompeal. See on tuntud sibulkuplite, mosaiikide ja kellade poolest.", "alexander_nevsky.png", "History", "🏰"),
        P("Town Hall Square", "Tallinna vanalinna keskaegne süda.", "Raekoja plats on olnud linna kohtumispaik sajandeid. Seda ümbritsevad värvikad majad, kohvikud ja gooti stiilis raekoda.", "town_hall_square.png", "History", "🏰"),
        P("Kadriorg Park", "Elegantne park lossi, aedade ja jalutusteedega.", "Kadrioru park on üks Tallinna ilusamaid rohelisi alasid. Siin on purskkaevud, muuseumid, lilleaiad ja rahulikud teed.", "kadriorg_park.png", "Parks", "🌳"),
        P("Danish King's Garden", "Väike atmosfääriline aed linnamüüri kõrval.", "Taani Kuninga aed on rahulik ja legendidega seotud koht vanalinnas, kust avaneb ilus vaade keskaegsele Tallinnale.", "danish_kings_garden.png", "Parks", "🌳"),
        P("Balti Jaama Turg", "Moodne turg toidu, disaini ja kohaliku eluga.", "Balti Jaama Turg ühendab tänavatoidu, värske kauba, kohvikud, vintage-poed ja kohaliku disaini.", "balti_jaama_turg.png", "Food", "🍽️"),
        P("Telliskivi Creative City", "Loomelinnak restoranide ja tänavakunstiga.", "Telliskivi Loomelinnak on elav piirkond, kus on restoranid, galeriid, disainipoed, üritused ja värvikas tänavakunst.", "telliskivi.png", "Food", "🍽️"),
        P("KUMU Art Museum", "Eesti juhtiv kunstimuuseum Kadriorus.", "KUMU tutvustab Eesti kunsti klassikast kaasaegsete töödeni. Ka hoone ise on tähelepanuväärne arhitektuuriline maamärk.", "kumu.png", "Culture", "🎨"),
        P("Estonian Maritime Museum", "Merendusajalugu, laevad ja avastuslood.", "Eesti Meremuuseum räägib Tallinna tugevast sidemest merega läbi laevade, näituste ja põnevate lugude.", "maritime_museum.png", "Culture", "🎨"),
        P("Pirita Promenade", "Värske mereõhk ja ilus jalutuskäik.", "Pirita promenaad sobib jalutamiseks, rattasõiduks ja merevaadete nautimiseks. Siit avaneb kaunis panoraam Tallinnale.", "pirita_promenade.png", "Sea", "🌊"),
        P("Noblessner", "Moodne mereäärne kvartal kohvikute ja galeriidega.", "Noblessner on endine allveelaevatehas, millest on saanud kaasaegne piirkond restoranide, galerii, jahisadama ja tööstusarhitektuuriga.", "noblessner.png", "Sea", "🌊")
    };

    private List<Place> CreateEnglishPlaces() => new()
    {
        P("Toompea Castle", "Historic castle and home of the Estonian Parliament.", "Toompea Castle stands on Toompea Hill and is one of Tallinn's most important historic landmarks. Today it houses the Riigikogu, the Parliament of Estonia.", "toompea_castle.png", "History", "🏰"),
        P("Alexander Nevsky Cathedral", "A grand Orthodox cathedral with iconic domes.", "Alexander Nevsky Cathedral is a richly decorated Orthodox cathedral on Toompea Hill. It is famous for its onion domes, mosaics and impressive bells.", "alexander_nevsky.png", "History", "🏰"),
        P("Town Hall Square", "The medieval heart of Tallinn Old Town.", "Town Hall Square has been Tallinn's social centre for centuries. It is surrounded by colourful merchant houses, cafés and the famous Gothic Town Hall.", "town_hall_square.png", "History", "🏰"),
        P("Kadriorg Park", "Elegant park with palace gardens and quiet paths.", "Kadriorg Park remains one of Tallinn's most beautiful green spaces, with fountains, gardens, museums and peaceful walking paths.", "kadriorg_park.png", "Parks", "🌳"),
        P("Danish King's Garden", "Small atmospheric garden near the city wall.", "Danish King's Garden is a quiet and legendary place in Tallinn Old Town. It offers medieval views, sculptures and a calm break from busy streets.", "danish_kings_garden.png", "Parks", "🌳"),
        P("Balti Jaama Turg", "Modern market full of food, design and local life.", "Balti Jaama Turg combines street food, fresh produce, cafés, vintage shops and local design. It is a great place to taste modern Tallinn.", "balti_jaama_turg.png", "Food", "🍽️"),
        P("Telliskivi Creative City", "Creative district with restaurants and street art.", "Telliskivi Creative City is a lively urban area with restaurants, design shops, galleries, events and colourful street art.", "telliskivi.png", "Food", "🍽️"),
        P("KUMU Art Museum", "Estonia's leading art museum in Kadriorg.", "KUMU Art Museum presents Estonian art from classics to contemporary works. The building itself is a modern architectural landmark.", "kumu.png", "Culture", "🎨"),
        P("Estonian Maritime Museum", "Sea history, ships and stories of exploration.", "The Estonian Maritime Museum introduces Tallinn's deep connection with the sea through historic ships, interactive exhibitions and maritime stories.", "maritime_museum.png", "Culture", "🎨"),
        P("Pirita Promenade", "Fresh sea air and one of Tallinn's best walks.", "Pirita Promenade is perfect for walking, cycling and enjoying sea views. It connects the city with the beach and gives a beautiful panorama of Tallinn.", "pirita_promenade.png", "Sea", "🌊"),
        P("Noblessner", "Trendy seaside quarter with cafés and galleries.", "Noblessner is a former submarine shipyard transformed into a modern seaside district with restaurants, galleries, a marina and industrial architecture.", "noblessner.png", "Sea", "🌊")
    };

    private List<Place> CreateRussianPlaces() => new()
    {
        P("Toompea Castle", "Исторический замок и дом парламента Эстонии.", "Замок Тоомпеа расположен на холме Тоомпеа и считается одним из главных исторических символов Таллинна. Сегодня здесь работает парламент Эстонии — Рийгикогу.", "toompea_castle.png", "History", "🏰"),
        P("Alexander Nevsky Cathedral", "Величественный православный собор с куполами.", "Собор Александра Невского — богато украшенный православный собор на Тоомпеа. Он известен куполами, мозаиками и мощным колокольным звоном.", "alexander_nevsky.png", "History", "🏰"),
        P("Town Hall Square", "Средневековое сердце Старого города.", "Ратушная площадь веками была центром городской жизни. Её окружают цветные купеческие дома, кафе и знаменитая готическая ратуша.", "town_hall_square.png", "History", "🏰"),
        P("Kadriorg Park", "Элегантный парк с дворцом и тихими аллеями.", "Парк Кадриорг — одно из самых красивых зелёных мест Таллинна. Здесь есть фонтаны, музеи, сады и спокойные дорожки для прогулок.", "kadriorg_park.png", "Parks", "🌳"),
        P("Danish King's Garden", "Небольшой атмосферный сад у городской стены.", "Сад датского короля — тихое легендарное место в Старом городе с красивыми видами на средневековый Таллинн.", "danish_kings_garden.png", "Parks", "🌳"),
        P("Balti Jaama Turg", "Современный рынок с едой, дизайном и локальной жизнью.", "Balti Jaama Turg объединяет уличную еду, свежие продукты, кафе, винтажные магазины и местный дизайн.", "balti_jaama_turg.png", "Food", "🍽️"),
        P("Telliskivi Creative City", "Креативный квартал с ресторанами и стрит-артом.", "Telliskivi Creative City — живой городской район с ресторанами, галереями, дизайн-магазинами, событиями и ярким стрит-артом.", "telliskivi.png", "Food", "🍽️"),
        P("KUMU Art Museum", "Главный художественный музей Эстонии в Кадриорге.", "KUMU показывает эстонское искусство от классики до современных работ. Само здание тоже является архитектурной достопримечательностью.", "kumu.png", "Culture", "🎨"),
        P("Estonian Maritime Museum", "История моря, корабли и рассказы об открытиях.", "Эстонский морской музей рассказывает о связи Таллинна с морем через корабли, интерактивные выставки и морские истории.", "maritime_museum.png", "Culture", "🎨"),
        P("Pirita Promenade", "Морской воздух и одна из лучших прогулок в Таллинне.", "Променад Пирита отлично подходит для прогулок, велосипеда и морских видов. Отсюда открывается красивый вид на город.", "pirita_promenade.png", "Sea", "🌊"),
        P("Noblessner", "Модный морской квартал с кафе и галереями.", "Noblessner — бывшая верфь подводных лодок, превращённая в современный морской район с ресторанами, галереями, мариной и индустриальной архитектурой.", "noblessner.png", "Sea", "🌊")
    };

    private Place P(string name, string shortDescription, string fullDescription, string imageName, string categoryKey, string emoji)
    {
        return new Place
        {
            Name = name,
            ShortDescription = shortDescription,
            FullDescription = fullDescription,
            ImageName = imageName,
            CategoryKey = categoryKey,
            CategoryEmoji = emoji,
            CategoryTitle = CategoryTitle(categoryKey)
        };
    }

    private string CategoryTitle(string key) => key switch
    {
        "History" => localizationService["History"],
        "Parks" => localizationService["Parks"],
        "Food" => localizationService["Food"],
        "Culture" => localizationService["CultureCategory"],
        "Sea" => localizationService["Sea"],
        _ => key
    };
}
