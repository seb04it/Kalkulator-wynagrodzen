using Microsoft.Extensions.Logging;

namespace Money_Counter
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if WINDOWS
            // On Windows the Picker is a WinUI ComboBox with its own border and padding.
            // The month/year pickers already sit inside a framed Border (see PickerFrame in
            // Styles.xaml), so strip the ComboBox chrome and centre its text vertically.
            Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("MoneyCounterPickerChrome", (handler, view) =>
            {
                var comboBox = handler.PlatformView;
                comboBox.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
                comboBox.Padding = new Microsoft.UI.Xaml.Thickness(10, 0, 0, 0);
                comboBox.VerticalContentAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center;
            });
#endif

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
