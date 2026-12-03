using System.Resources;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Polyglot.Maui;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPolyglot(
        this IServiceCollection services,
        ResourceManager resourceManager)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(resourceManager);

        var resources = new LocalizedResourcesProvider(resourceManager);
        services.AddSingleton<ILocalizedResourcesProvider>(resources);
        services.TryAddSingleton<IMessenger>(WeakReferenceMessenger.Default);
        services.AddSingleton<ILocalizationManager, LocalizationManager>();
        return services;
    }
}
