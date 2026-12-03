using System.Globalization;
using Polyglot;

namespace Polyglot.Maui.Demo;

public partial class App : Application
{
    private readonly MainPage _mainPage;

    public App(ILocalizationManager localizationManager, MainPage mainPage)
    {
        localizationManager.RestorePreviousCulture(CultureInfo.GetCultureInfo("en-US"));
        _mainPage = mainPage;
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState) => new(_mainPage);
}
