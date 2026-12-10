using System.Globalization;

namespace Polyglot;

public interface ILocalizationManager
{
    void RestorePreviousCulture(CultureInfo? defaultCulture = null);
    void UpdateUserCulture(CultureInfo cultureInfo);
    CultureInfo GetUserCulture(CultureInfo? defaultCulture = null);
    bool HasUserCulturePreference();
}
