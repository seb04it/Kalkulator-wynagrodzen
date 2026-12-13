namespace Money_Counter;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // "System" is the default and follows the device appearance.
        // The user's choice is restored before the first page is displayed.
        AppThemeService.ApplySavedTheme();

        // Polish is the default language; the user's choice (Settings) is restored here.
        Loc.Init();

        MainPage = new NavigationPage(new MainPage());
    }
}
