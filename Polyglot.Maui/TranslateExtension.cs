using Polyglot;

namespace Polyglot.Maui;

[ContentProperty(nameof(Key))]
public sealed class TranslateExtension : IMarkupExtension<Binding>
{
    public string Key { get; set; } = string.Empty;

    object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider)
        => ProvideValue(serviceProvider);

    public Binding ProvideValue(IServiceProvider serviceProvider)
    {
        var resources = LocalizedResourcesProvider.Instance
            ?? throw new InvalidOperationException(
                "Create a LocalizedResourcesProvider before loading localized XAML.");

        return new Binding
        {
            Mode = BindingMode.OneWay,
            Path = $"[{Key}]",
            Source = resources
        };
    }
}
