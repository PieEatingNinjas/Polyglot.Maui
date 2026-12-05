using System.Globalization;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using Polyglot;

namespace Polyglot.Maui;

public sealed class LocalizationManager : ILocalizationManager
{
    private const string UserCulturePreferenceKey = "Polyglot.UserCulture";
    private readonly ILocalizedResourcesProvider _resourceProvider;
    private readonly IMessenger _messenger;
    private CultureInfo? _currentCulture;

    public LocalizationManager(ILocalizedResourcesProvider resourceProvider, IMessenger messenger)
    {
        ArgumentNullException.ThrowIfNull(resourceProvider);
        ArgumentNullException.ThrowIfNull(messenger);
        _resourceProvider = resourceProvider;
        _messenger = messenger;
    }

    public void RestorePreviousCulture(CultureInfo? defaultCulture = null)
        => SetCulture(GetUserCulture(defaultCulture));

    public bool HasUserCulturePreference()
        => Preferences.Default.ContainsKey(UserCulturePreferenceKey);

    public CultureInfo GetUserCulture(CultureInfo? defaultCulture = null)
    {
        if (_currentCulture is not null)
        {
            return _currentCulture;
        }

        var savedCulture = Preferences.Default.Get(UserCulturePreferenceKey, string.Empty);
        _currentCulture = string.IsNullOrEmpty(savedCulture)
            ? defaultCulture ?? CultureInfo.CurrentCulture
            : CultureInfo.GetCultureInfo(savedCulture);

        return _currentCulture;
    }

    public void UpdateUserCulture(CultureInfo cultureInfo)
    {
        ArgumentNullException.ThrowIfNull(cultureInfo);

        Preferences.Default.Set(UserCulturePreferenceKey, cultureInfo.Name);
        SetCulture(cultureInfo);
    }

    private void SetCulture(CultureInfo cultureInfo)
    {
        _currentCulture = cultureInfo;
        CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
        CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

        MainThread.BeginInvokeOnMainThread(() =>
        {
            CultureInfo.CurrentCulture = cultureInfo;
            CultureInfo.CurrentUICulture = cultureInfo;
            _resourceProvider.UpdateCulture(cultureInfo);
            _messenger.Send(new CultureChangedMessage(cultureInfo));
        });
    }
}
