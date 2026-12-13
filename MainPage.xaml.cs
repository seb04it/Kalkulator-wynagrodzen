using Microsoft.Maui.Controls;

namespace Money_Counter;

public partial class MainPage : ContentPage
{
    private readonly bool _openSettingsOnAppearing;
    private bool _settingsOpened;

    public MainPage() : this(false)
    {
    }

    /// <param name="openSettings">True after a language change: re-opens Settings in the new language.</param>
    public MainPage(bool openSettings)
    {
        InitializeComponent();
        _openSettingsOnAppearing = openSettings;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_openSettingsOnAppearing && !_settingsOpened)
        {
            _settingsOpened = true;
            await Navigation.PushAsync(new SettingsPage(), false);
        }
    }

    private async void OnOpenBasicClicked(object? sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new BasicCalculatorPage());
    }

    private async void OnOpenAdvancedCalculatorClicked(object? sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new AdvancedCalculatorPage());
    }

    private async void OnOpenSettingsClicked(object? sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage());
    }
}
