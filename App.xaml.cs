using CityExplore.Services;
using CityExplore.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CityExplore;

public partial class App : Application
{
    private readonly IServiceProvider services;

    public App(IServiceProvider services, LocalizationService localizationService)
    {
        InitializeComponent();

        this.services = services;
        localizationService.LoadSavedLanguage();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var mainPage = services.GetRequiredService<MainTabbedPage>();
        return new Window(mainPage);
    }
}
