using System.ComponentModel;
using System.Globalization;
using System.Resources;

namespace Polyglot;

public sealed class LocalizedResourcesProvider : ILocalizedResourcesProvider, INotifyPropertyChanged
{
    private readonly ResourceManager _resourceManager;
    private CultureInfo _currentCulture;

    public static LocalizedResourcesProvider? Instance { get; private set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string this[string key] => _resourceManager.GetString(key, _currentCulture) ?? key;

    public LocalizedResourcesProvider(ResourceManager resourceManager)
    {
        ArgumentNullException.ThrowIfNull(resourceManager);

        _resourceManager = resourceManager;
        _currentCulture = CultureInfo.CurrentUICulture;
        Instance = this;
    }

    public void UpdateCulture(CultureInfo cultureInfo)
    {
        ArgumentNullException.ThrowIfNull(cultureInfo);

        _currentCulture = cultureInfo;
        // MAUI uses the indexer name to refresh bindings for every key.
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item"));
    }
}
