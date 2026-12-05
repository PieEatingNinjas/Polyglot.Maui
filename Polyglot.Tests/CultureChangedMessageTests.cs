using System.Globalization;
using System.Resources;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using Polyglot.Maui;
using Polyglot.Maui.Demo;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Polyglot.Tests;

public class CultureChangedMessageTests
{
    [Fact]
    public void UserCulturePreferenceReportsWhetherThePreferenceKeyExists()
    {
        try
        {
            Preferences.Default.Clear();
            var resources = new LocalizedResourcesProvider(CreateResourceManager());
            ILocalizationManager manager = new LocalizationManager(resources, new WeakReferenceMessenger());

            Assert.False(manager.HasUserCulturePreference());
            manager.GetUserCulture(CultureInfo.GetCultureInfo("en-US"));
            Assert.False(manager.HasUserCulturePreference());

            Preferences.Default.Set("Polyglot.UserCulture", "");
            Assert.True(manager.HasUserCulturePreference());

            Preferences.Default.Remove("Polyglot.UserCulture");
            Assert.False(manager.HasUserCulturePreference());
        }
        finally
        {
            Preferences.Default.Clear();
        }
    }

    [Fact]
    public void AddPolyglotRegistersTheDefaultMessengerUnlessOneAlreadyExists()
    {
        var resources = CreateResourceManager();
        using var defaults = new ServiceCollection().AddPolyglot(resources).BuildServiceProvider();
        Assert.Same(WeakReferenceMessenger.Default, defaults.GetRequiredService<IMessenger>());

        var customMessenger = new WeakReferenceMessenger();
        var services = new ServiceCollection();
        services.AddSingleton<IMessenger>(customMessenger);
        services.AddPolyglot(resources);
        using var custom = services.BuildServiceProvider();
        Assert.Same(customMessenger, custom.GetRequiredService<IMessenger>());
    }

    [Fact]
    public void ManagerNotifiesViewModelAfterRestoringAndChangingCulture()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        var originalUiCulture = CultureInfo.CurrentUICulture;
        var originalDefaultCulture = CultureInfo.DefaultThreadCurrentCulture;
        var originalDefaultUiCulture = CultureInfo.DefaultThreadCurrentUICulture;
        try
        {
            Preferences.Default.Clear();
            var messenger = new WeakReferenceMessenger();
            var services = new ServiceCollection();
            services.AddSingleton<IMessenger>(messenger);
            services.AddPolyglot(CreateResourceManager());
            using var provider = services.BuildServiceProvider();
            var manager = provider.GetRequiredService<ILocalizationManager>();
            var resources = provider.GetRequiredService<ILocalizedResourcesProvider>();
            var viewModel = new MainPageViewModel(manager, resources, messenger);
            Assert.False(viewModel.HasUserCulturePreference);
            var notifiedProperties = new List<string?>();
            viewModel.PropertyChanged += (_, e) => notifiedProperties.Add(e.PropertyName);
            var recipient = new MessageRecipient(resources);
            messenger.Register<CultureChangedMessage>(recipient);

            manager.RestorePreviousCulture(CultureInfo.GetCultureInfo("en-US"));
            Assert.False(manager.HasUserCulturePreference());
            Assert.Empty(recipient.Received);
            MainThread.Pending.Dequeue()();
            Assert.Equal(("en-US", "Welcome to Polyglot!"), Assert.Single(recipient.Received));
            Assert.Contains(nameof(viewModel.GreetingWithNotification), notifiedProperties);
            Assert.DoesNotContain(nameof(viewModel.GreetingWithoutNotification), notifiedProperties);

            notifiedProperties.Clear();
            viewModel.SelectedLanguage = "fr-FR";
            Assert.True(manager.HasUserCulturePreference());
            Assert.True(viewModel.HasUserCulturePreference);
            Assert.Contains(nameof(viewModel.HasUserCulturePreference), notifiedProperties);
            Assert.Single(recipient.Received);
            Assert.DoesNotContain(nameof(viewModel.GreetingWithNotification), notifiedProperties);
            MainThread.Pending.Dequeue()();

            Assert.Equal(("fr-FR", "Bienvenue dans Polyglot !"), recipient.Received[1]);
            Assert.Equal("Bonjour, Alex !", viewModel.GreetingWithNotification);
            Assert.Contains(nameof(viewModel.GreetingWithNotification), notifiedProperties);
            Assert.DoesNotContain(nameof(viewModel.GreetingWithoutNotification), notifiedProperties);
            Assert.Equal("fr-FR", Preferences.Default.Get("Polyglot.UserCulture", ""));

            notifiedProperties.Clear();
            resources.UpdateCulture(CultureInfo.GetCultureInfo("en-US"));
            Assert.Empty(notifiedProperties);
            Assert.Equal(2, recipient.Received.Count);

            var restartedManager = new LocalizationManager(resources, messenger);
            restartedManager.RestorePreviousCulture();
            MainThread.Pending.Dequeue()();
            Assert.Equal(("fr-FR", "Bienvenue dans Polyglot !"), recipient.Received[2]);
            Assert.Contains(nameof(viewModel.GreetingWithNotification), notifiedProperties);
            Assert.Empty(MainThread.Pending);
        }
        finally
        {
            MainThread.Pending.Clear();
            Preferences.Default.Clear();
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUiCulture;
            CultureInfo.DefaultThreadCurrentCulture = originalDefaultCulture;
            CultureInfo.DefaultThreadCurrentUICulture = originalDefaultUiCulture;
        }
    }

    private static ResourceManager CreateResourceManager() =>
        new("Polyglot.Tests.AppResources", typeof(CultureChangedMessageTests).Assembly);

    internal sealed class MessageRecipient(ILocalizedResourcesProvider resources) : IRecipient<CultureChangedMessage>
    {
        public List<(string Culture, string Welcome)> Received { get; } = [];

        public void Receive(CultureChangedMessage message)
            => Received.Add((message.Value.Name, resources["Welcome"]));
    }
}
