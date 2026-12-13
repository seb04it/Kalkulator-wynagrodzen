using Microsoft.Maui.Storage;

namespace Money_Counter;

/// <summary>Stores the user's appearance preference and applies it to the MAUI app.
/// "System" maps to AppTheme.Unspecified, which follows the operating-system theme.
/// </summary>
public static class AppThemeService
{
    private const string PreferenceKey = "Money_Counter.ThemePreference";

    public const string System = "System";
    public const string Light = "Light";
    public const string Dark = "Dark";

    public static string GetSavedPreference()
    {
        string saved = Preferences.Get(PreferenceKey, System);
        return saved is System or Light or Dark ? saved : System;
    }

    public static void ApplySavedTheme()
    {
        Apply(GetSavedPreference());
    }

    public static void SaveAndApply(string preference)
    {
        if (preference is not (System or Light or Dark))
            preference = System;

        Preferences.Set(PreferenceKey, preference);
        Apply(preference);
    }

    private static void Apply(string preference)
    {
        if (Application.Current is null)
            return;

        Application.Current.UserAppTheme = preference switch
        {
            Light => AppTheme.Light,
            Dark => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };
    }
}
