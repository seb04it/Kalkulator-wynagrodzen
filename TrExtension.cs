using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;

namespace Money_Counter;

/// <summary>
/// XAML markup extension returning a translated text for the current app language.
/// Usage: Text="{local:Tr Nav_Basic}"  (keys are defined in LocStrings.cs)
/// </summary>
[ContentProperty(nameof(Key))]
public class TrExtension : IMarkupExtension
{
    public string? Key { get; set; }

    public object? ProvideValue(IServiceProvider serviceProvider)
    {
        return string.IsNullOrEmpty(Key) ? string.Empty : Loc.T(Key);
    }
}
