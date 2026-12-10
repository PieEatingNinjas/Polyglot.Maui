![Polyglot.Maui logo](https://raw.githubusercontent.com/PieEatingNinjas/Polyglot.Maui/main/assets/logo.png)

# Polyglot.Maui

Runtime localization for .NET MAUI apps, with automatically updating XAML
bindings and notifications for view models.

## Features

- Look up strings from your app's `.resx` resources.
- Update XAML translations when the culture changes.
- Notify view models using CommunityToolkit.Mvvm messaging.
- Persist and restore the user's culture with MAUI Preferences.

## Packages and requirements

- `Polyglot.Abstractions` targets .NET 11 and contains the localization interfaces,
  resource provider, and culture change message. It does not depend on MAUI.
- `Polyglot.Maui` targets .NET 11 and requires .NET MAUI 11. It provides
  MAUI integration for Android, iOS, Mac Catalyst, and Windows, and depends
  on `Polyglot.Abstractions`.

## Installation and setup

```sh
dotnet add package Polyglot.Maui
```

For a platform-independent project, such as a view model library, install
`Polyglot.Abstractions` instead:

```sh
dotnet add package Polyglot.Abstractions
```

The public namespace remains `Polyglot`. Applications upgrading
`Polyglot.Maui` receive `Polyglot.Abstractions` as a transitive dependency; no
namespace changes are needed.

Create `.resx` resource files and register their generated resource manager
before loading localized XAML:

```csharp
using Polyglot.Maui;
using YourApp.Resources.Strings;

builder.Services.AddPolyglot(AppResources.ResourceManager);
```

Restore the culture at startup, before creating pages that use translations:

```csharp
using System.Globalization;
using Polyglot;

localizationManager.RestorePreviousCulture(CultureInfo.GetCultureInfo("en-US"));
```

Here `localizationManager` is an injected `ILocalizationManager`. Change the
language with `localizationManager.UpdateUserCulture(CultureInfo.GetCultureInfo("fr-FR"))`.
The chosen culture is saved to MAUI Preferences. Missing resource keys fall
back to the key itself.

Call `localizationManager.HasUserCulturePreference()` to check whether a
culture preference has been saved. Restoring a default culture does not save
a preference.

## XAML translations

Declare the namespace and use a resource key:

```xml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:polyglot="clr-namespace:Polyglot.Maui;assembly=Polyglot.Maui">
    <Label Text="{polyglot:Translate Welcome}" />
</ContentPage>
```

The binding updates automatically when the culture changes.

## View models

Inject `ILocalizedResourcesProvider` to read translations and `IMessenger` to
receive `CultureChangedMessage`. The message's `Value` contains the new
`CultureInfo`. Raise `PropertyChanged` for computed properties that depend on
translated strings; unlike XAML `Translate` bindings, they do not update by
themselves. Unregister an inactive recipient if it must stop receiving
messages, even when using weak registration.

`AddPolyglot` registers `WeakReferenceMessenger.Default` if no `IMessenger`
is already registered. Register your own messenger first to use it instead.

## License

[MIT](LICENSE)
