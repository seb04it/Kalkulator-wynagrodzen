using System.Globalization;
using Microsoft.Maui.Storage;

namespace Money_Counter;

/// <summary>
/// Minimal localisation helper. Polish is the default language; English can be chosen in Settings.
/// All texts live in <see cref="LocStrings"/> (one entry = Polish + English).
/// </summary>
public static class Loc
{
    private const string PreferenceKey = "Money_Counter.Language";

    public const string Polish = "pl";
    public const string English = "en";

    private static readonly CultureInfo PolishCulture = CultureInfo.GetCultureInfo("pl-PL");
    private static readonly CultureInfo EnglishCulture = CultureInfo.GetCultureInfo("en-GB");
    private static readonly NumberFormatInfo EnglishMoneyFormat = CreateEnglishMoneyFormat();

    /// <summary>"pl" or "en".</summary>
    public static string Language { get; private set; } = Polish;

    /// <summary>Culture used for month/day names and number formatting in the UI (not for parsing input).</summary>
    public static CultureInfo Culture => Language == English ? EnglishCulture : PolishCulture;

    /// <summary>Loads the saved language (call once at start-up). Default: Polish.</summary>
    public static void Init()
    {
        Language = Normalize(Preferences.Get(PreferenceKey, Polish));
    }

    public static void SaveAndApply(string language)
    {
        Language = Normalize(language);
        Preferences.Set(PreferenceKey, Language);
    }

    /// <summary>Returns the text for <paramref name="key"/> in the current language.</summary>
    public static string T(string key)
    {
        if (LocStrings.Texts.TryGetValue(key, out (string Pl, string En) pair))
            return Language == English ? pair.En : pair.Pl;

        return key; // a missing key is visible on screen instead of crashing
    }

    /// <summary>Like <see cref="T"/> but with string.Format placeholders ({0}, {1:0.##}...).</summary>
    public static string F(string key, params object?[] args)
    {
        return string.Format(Culture, T(key), args);
    }

    public static string[] MonthNames => Language == English ? LocStrings.MonthsEn : LocStrings.MonthsPl;

    /// <summary>Short weekday names, Monday first.</summary>
    public static string[] ShortWeekdays => Language == English ? LocStrings.WeekdaysEn : LocStrings.WeekdaysPl;

    /// <summary>Formats an amount in PLN: "1 234,56 zł" (Polish) or "PLN 1,234.56" (English).</summary>
    public static string Money(decimal value)
    {
        return Language == English
            ? value.ToString("C", EnglishMoneyFormat)
            : value.ToString("C", PolishCulture);
    }

    private static string Normalize(string? language)
    {
        return language == English ? English : Polish;
    }

    private static NumberFormatInfo CreateEnglishMoneyFormat()
    {
        var format = (NumberFormatInfo)CultureInfo.GetCultureInfo("en-GB").NumberFormat.Clone();
        format.CurrencySymbol = "PLN";
        format.CurrencyPositivePattern = 2; // PLN 1,234.56
        format.CurrencyNegativePattern = 9; // -PLN 1,234.56
        return format;
    }
}
