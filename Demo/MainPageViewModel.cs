using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.Messaging;
using Polyglot;

namespace Polyglot.Maui.Demo;

public sealed class MainPageViewModel : INotifyPropertyChanged, IRecipient<CultureChangedMessage>
{
    private readonly ILocalizationManager _localizationManager;
    private readonly ILocalizedResourcesProvider _resources;
    private string? _selectedLanguage;

    public IReadOnlyList<string> Languages { get; } = ["en-US", "fr-FR"];

    public string? SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !Languages.Contains(value) || _selectedLanguage == value)
            {
                return;
            }

            _selectedLanguage = value;
            OnPropertyChanged();
            _localizationManager.UpdateUserCulture(CultureInfo.GetCultureInfo(value));
            OnPropertyChanged(nameof(HasUserCulturePreference));
        }
    }

    public bool HasUserCulturePreference => _localizationManager.HasUserCulturePreference();

    public string GreetingWithNotification => string.Format(_resources["Greeting"], "Alex");

    public string GreetingWithoutNotification => string.Format(_resources["Greeting"], "Alex");

    public event PropertyChangedEventHandler? PropertyChanged;

    public MainPageViewModel(
        ILocalizationManager localizationManager,
        ILocalizedResourcesProvider resources,
        IMessenger messenger)
    {
        _localizationManager = localizationManager;
        _resources = resources;

        var initialCulture = localizationManager.GetUserCulture(CultureInfo.GetCultureInfo("en-US"));
        _selectedLanguage = Languages.Contains(initialCulture.Name) ? initialCulture.Name : "en-US";

        messenger.Register<CultureChangedMessage>(this);
    }

    public void Receive(CultureChangedMessage message)
    {
        OnPropertyChanged(nameof(GreetingWithNotification));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
