using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;

namespace Money_Counter;

/// <summary>
/// XAML markup extension that loads a PNG embedded in the assembly
/// (see Resources\Icons and the EmbeddedResource item in the .csproj).
/// Usage: Source="{local:ImageResource icon_wallet.png}"
/// </summary>
[ContentProperty(nameof(Source))]
public class ImageResourceExtension : IMarkupExtension
{
    public string? Source { get; set; }

    public object? ProvideValue(IServiceProvider serviceProvider)
    {
        if (string.IsNullOrEmpty(Source))
            return null;

        return ImageSource.FromResource(Source, typeof(ImageResourceExtension).Assembly);
    }
}
