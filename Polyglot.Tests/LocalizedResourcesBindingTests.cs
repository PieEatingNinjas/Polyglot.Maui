using System.Globalization;
using System.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Polyglot.Maui;
using Xunit;

namespace Polyglot.Tests;

public class LocalizedResourcesBindingTests
{
    [Fact]
    public void CultureChangeRefreshesAllBoundResourceKeys()
    {
        DispatcherProvider.SetCurrent(new TestDispatcherProvider());
        try
        {
            var resources = new LocalizedResourcesProvider(
                new ResourceManager("Polyglot.Tests.AppResources", typeof(LocalizedResourcesBindingTests).Assembly));
            resources.UpdateCulture(CultureInfo.GetCultureInfo("en-US"));
            var welcome = CreateTarget("Welcome");
            var pickerTitle = CreateTarget("SelectLanguage");

            Assert.Equal("Welcome to Polyglot!", welcome.GetValue(TextProperty));
            Assert.Equal("Choose a language", pickerTitle.GetValue(TextProperty));

            resources.UpdateCulture(CultureInfo.GetCultureInfo("fr-FR"));

            Assert.Equal("Bienvenue dans Polyglot !", welcome.GetValue(TextProperty));
            Assert.Equal("Choisissez une langue", pickerTitle.GetValue(TextProperty));

            resources.UpdateCulture(CultureInfo.GetCultureInfo("en-US"));

            Assert.Equal("Welcome to Polyglot!", welcome.GetValue(TextProperty));
            Assert.Equal("Choose a language", pickerTitle.GetValue(TextProperty));
        }
        finally
        {
            DispatcherProvider.SetCurrent(null);
        }
    }

    private static readonly BindableProperty TextProperty =
        BindableProperty.Create("Text", typeof(string), typeof(TestTarget));

    private static TestTarget CreateTarget(string key)
    {
        var target = new TestTarget();
        var binding = new TranslateExtension { Key = key }.ProvideValue(null!);
        target.SetBinding(TextProperty, binding);
        return target;
    }

    private sealed class TestTarget : BindableObject;

    private sealed class TestDispatcherProvider : IDispatcherProvider, IDispatcher
    {
        public IDispatcher GetForCurrentThread() => this;
        public bool IsDispatchRequired => false;
        public bool Dispatch(Action action) { action(); return true; }
        public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException();
        public IDispatcherTimer CreateTimer() => throw new NotSupportedException();
    }
}
