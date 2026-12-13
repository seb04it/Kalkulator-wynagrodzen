namespace Money_Counter;

public partial class SettingsPage : ContentPage
{
    private bool _isUpdatingSelection;

    public SettingsPage()
    {
        InitializeComponent();
        LoadThemeSelection();
        LoadLanguageSelection();
    }

    private void LoadThemeSelection()
    {
        _isUpdatingSelection = true;

        string preference = AppThemeService.GetSavedPreference();
        SystemThemeRadio.IsChecked = preference == AppThemeService.System;
        LightThemeRadio.IsChecked = preference == AppThemeService.Light;
        DarkThemeRadio.IsChecked = preference == AppThemeService.Dark;

        _isUpdatingSelection = false;
        UpdateThemeDescription(preference);
    }

    private void LoadLanguageSelection()
    {
        _isUpdatingSelection = true;

        PolishLanguageRadio.IsChecked = Loc.Language == Loc.Polish;
        EnglishLanguageRadio.IsChecked = Loc.Language == Loc.English;

        _isUpdatingSelection = false;
    }

    private void OnThemeOptionChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (_isUpdatingSelection || !e.Value)
            return;

        string preference = sender switch
        {
            RadioButton radio when ReferenceEquals(radio, SystemThemeRadio) => AppThemeService.System,
            RadioButton radio when ReferenceEquals(radio, LightThemeRadio) => AppThemeService.Light,
            RadioButton radio when ReferenceEquals(radio, DarkThemeRadio) => AppThemeService.Dark,
            _ => AppThemeService.System
        };

        AppThemeService.SaveAndApply(preference);
        UpdateThemeDescription(preference);
    }

    private void OnLanguageOptionChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (_isUpdatingSelection || !e.Value)
            return;

        string language = ReferenceEquals(sender, EnglishLanguageRadio) ? Loc.English : Loc.Polish;
        if (language == Loc.Language)
            return;

        Loc.SaveAndApply(language);

        // Texts are read when a page is created, so rebuild the app's pages in the new language
        // and come back to Settings (MainPage re-opens it when openSettings is true).
        Window? window = Window ?? Application.Current?.Windows.FirstOrDefault();
        if (window is not null)
            window.Page = new NavigationPage(new MainPage(openSettings: true));
    }

    private void UpdateThemeDescription(string preference)
    {
        if (preference == AppThemeService.System)
        {
            AppTheme current = Application.Current?.RequestedTheme ?? AppTheme.Light;
            string currentName = Loc.T(current == AppTheme.Dark ? "Set_ThemeNowDark" : "Set_ThemeNowLight");
            ThemeDescriptionLabel.Text = Loc.F("Set_ThemeSystemDesc", currentName);
            return;
        }

        ThemeDescriptionLabel.Text = Loc.T(preference == AppThemeService.Dark
            ? "Set_ThemeAlwaysDark"
            : "Set_ThemeAlwaysLight");
    }
}
