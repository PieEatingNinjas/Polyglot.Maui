# Polyglot.Maui

This solution contains the `Polyglot` localization core, the `Polyglot.Maui`
integration, and a small .NET MAUI demo with English and French resources.

The demo contrasts three bindings when you change the language:

1. `Translate` in XAML updates automatically because it binds to the resource
   provider.
2. A view-model property formats a translated greeting with a name. It updates
   because the view model receives `CultureChangedMessage` and raises
   `PropertyChanged`.
3. The same greeting without that notification deliberately remains displayed
   in its initial language. Its getter would return the new translation if
   re-evaluated, but the binding has not been told to read it again.

The selected culture is persisted using MAUI Preferences. The explanatory
labels are intentionally in English so the behavior remains clear while
switching languages.

## Register localization

Register the app's resource manager before loading localized XAML:

```csharp
using Polyglot.Maui;

builder.Services.AddPolyglot(AppResources.ResourceManager);
```

This registers `ILocalizedResourcesProvider` and `ILocalizationManager` as
singletons and registers `WeakReferenceMessenger.Default` as `IMessenger` if
none is already registered. Register a custom `IMessenger` before calling
`AddPolyglot` if the app uses a different messenger.

Inject `ILocalizationManager` and call `RestorePreviousCulture` when the app
starts. After restoring or changing the culture, the manager updates the
resource provider and sends `CultureChangedMessage` on the UI thread.
View models can inject the same `IMessenger` and register as
`IRecipient<CultureChangedMessage>`, as the demo does. The message carries the
new `CultureInfo` in its `Value` property. A VM still needs to raise
`PropertyChanged` for its own computed properties; XAML `Translate` bindings
update independently through the provider. Weak registration avoids retaining
recipients, but an inactive recipient that is still alive should unregister if
it must stop receiving messages.

## Build the demo

On macOS, build the Mac Catalyst target:

```sh
dotnet build Demo/Polyglot.Maui.Demo.csproj --framework net11.0-maccatalyst
```

The MAUI projects also target Android and iOS, with Windows included when
building on Windows.

## Run the localization binding test

```sh
dotnet test Polyglot.Tests/Polyglot.Tests.csproj
```

The test exercises the MAUI binding engine with multiple resource keys and
verifies that both change when the culture is switched and restored.

## Create NuGet packages

```sh
dotnet pack Polyglot/Polyglot.csproj --configuration Release
dotnet pack Polyglot.Maui/Polyglot.Maui.csproj --configuration Release
```

Both libraries target .NET 11 and currently use version `0.1.0`. Packages are
created locally under each project's `bin/Release` directory; publishing is
intentionally not configured.
