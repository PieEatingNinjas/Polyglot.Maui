using System.Globalization;
using System.ComponentModel;

namespace Polyglot;

public interface ILocalizedResourcesProvider : INotifyPropertyChanged
{
    string this[string key] { get; }

    void UpdateCulture(CultureInfo cultureInfo);
}
