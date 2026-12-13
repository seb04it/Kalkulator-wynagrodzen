using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Money_Counter;

/// <summary>
/// Keeps a page's content in a centred column on wide screens (desktop, tablets, landscape).
/// On wide windows the content is limited to <see cref="MaxContentWidth"/> and the free space on both
/// sides becomes two empty "bars" (this control's BackgroundColor) separated from the column by a thin line.
/// On phones (narrow windows) nothing changes: the content fills the whole width and no bars/lines are shown.
///
/// Usage (the single child is normally the page's ScrollView):
///   &lt;local:CenteredFrame BackgroundColor="side bars" ColumnColor="page colour" LineColor="separator"&gt;
///       &lt;ScrollView&gt; ... &lt;/ScrollView&gt;
///   &lt;/local:CenteredFrame&gt;
/// </summary>
public class CenteredFrame : Grid
{
    /// <summary>Width of the centred column on wide screens (device-independent units).</summary>
    public const double MaxContentWidth = 720;

    /// <summary>Bars are shown only when each side would be at least this wide (avoids thin slivers).</summary>
    private const double MinBarWidth = 24;

    public static readonly BindableProperty ColumnColorProperty = BindableProperty.Create(
        nameof(ColumnColor), typeof(Color), typeof(CenteredFrame), Colors.Transparent,
        propertyChanged: (bindable, _, _) => ((CenteredFrame)bindable).ApplyColors());

    public static readonly BindableProperty LineColorProperty = BindableProperty.Create(
        nameof(LineColor), typeof(Color), typeof(CenteredFrame), Colors.Gray,
        propertyChanged: (bindable, _, _) => ((CenteredFrame)bindable).ApplyColors());

    private readonly BoxView _column = new() { VerticalOptions = LayoutOptions.Fill, InputTransparent = true };
    private readonly BoxView _leftLine = CreateLine();
    private readonly BoxView _rightLine = CreateLine();

    /// <summary>Background of the centred column (use the page's background colour).</summary>
    public Color ColumnColor
    {
        get => (Color)GetValue(ColumnColorProperty);
        set => SetValue(ColumnColorProperty, value);
    }

    /// <summary>Colour of the two vertical separator lines.</summary>
    public Color LineColor
    {
        get => (Color)GetValue(LineColorProperty);
        set => SetValue(LineColorProperty, value);
    }

    public CenteredFrame()
    {
        // Order matters: the column is added first so it sits behind the page content added from XAML.
        Children.Add(_column);
        Children.Add(_leftLine);
        Children.Add(_rightLine);

        ApplyColors();
        SizeChanged += (_, _) => UpdateColumn(Width);
    }

    private static BoxView CreateLine() => new()
    {
        WidthRequest = 1,
        VerticalOptions = LayoutOptions.Fill,
        HorizontalOptions = LayoutOptions.Center,
        InputTransparent = true,
        IsVisible = false,
        ZIndex = 10
    };

    private void ApplyColors()
    {
        _column.Color = ColumnColor;
        _leftLine.Color = LineColor;
        _rightLine.Color = LineColor;
    }

    private void UpdateColumn(double width)
    {
        if (width <= 0)
            return;

        bool showBars = width >= MaxContentWidth + 2 * MinBarWidth;
        double columnWidth = showBars ? MaxContentWidth : -1; // -1 = not set, i.e. fill the available width
        LayoutOptions alignment = showBars ? LayoutOptions.Center : LayoutOptions.Fill;

        // Background of the column (stays behind the content, also when the content is shorter than the window).
        SetWidth(_column, alignment, columnWidth);

        // The page content: a ScrollView stays full width (so the scrollbar and mouse-wheel work anywhere),
        // and only its inner layout is limited to the column width and centred.
        foreach (View child in Children.OfType<View>())
        {
            if (ReferenceEquals(child, _column) || ReferenceEquals(child, _leftLine) || ReferenceEquals(child, _rightLine))
                continue;

            View target = child is ScrollView { Content: View inner } ? inner : child;
            SetWidth(target, alignment, columnWidth);
        }

        double edge = MaxContentWidth / 2 - 0.5;
        _leftLine.TranslationX = -edge;
        _rightLine.TranslationX = edge;
        _leftLine.IsVisible = showBars;
        _rightLine.IsVisible = showBars;
    }

    private static void SetWidth(View view, LayoutOptions alignment, double widthRequest)
    {
        if (view.HorizontalOptions.Alignment != alignment.Alignment)
            view.HorizontalOptions = alignment;

        if (view.WidthRequest != widthRequest)
            view.WidthRequest = widthRequest;
    }
}
