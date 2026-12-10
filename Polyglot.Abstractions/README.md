# Polyglot.Abstractions

MAUI-independent localization types for .NET 11 projects and view models.

```sh
dotnet add package Polyglot.Abstractions
```

Use the `Polyglot` namespace to access `ILocalizationManager`,
`ILocalizedResourcesProvider`, `LocalizedResourcesProvider`, and
`CultureChangedMessage`. The package depends on CommunityToolkit.Mvvm, not MAUI.

For MAUI integration, install `Polyglot.Maui` in the application project.
It supplies the localization manager, service registration, and XAML bindings,
and brings in this package automatically. See the
[project documentation](https://github.com/PieEatingNinjas/Polyglot.Maui#readme).
