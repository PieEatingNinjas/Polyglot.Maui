using System.Resources;

namespace Polyglot.Maui.Demo.Resources.Strings;

internal static class AppResources
{
    public static ResourceManager ResourceManager { get; } =
        new("Polyglot.Maui.Demo.Resources.Strings.AppResources", typeof(AppResources).Assembly);
}
