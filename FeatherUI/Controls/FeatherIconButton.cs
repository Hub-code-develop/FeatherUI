using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace FeatherUI.Controls;

/// <summary>圆角方形图标按钮，用于工具栏与行内操作。尺寸固定，图标走字形。</summary>
public class FeatherIconButton : Button
{
    public static readonly StyledProperty<double> IconSizeProperty =
        AvaloniaProperty.Register<FeatherIconButton, double>(nameof(IconSize), 16);

    public static readonly StyledProperty<double> BoxSizeProperty =
        AvaloniaProperty.Register<FeatherIconButton, double>(nameof(BoxSize), 32);

    /// <summary>图标字形（配合宿主传入的图标字体）。</summary>
    public static readonly StyledProperty<string?> GlyphProperty =
        AvaloniaProperty.Register<FeatherIconButton, string?>(nameof(Glyph));

    public static readonly StyledProperty<FontFamily?> GlyphFontFamilyProperty =
        AvaloniaProperty.Register<FeatherIconButton, FontFamily?>(nameof(GlyphFontFamily));

    /// <summary>有没有字形，供模板决定显隐（避免在 XAML 里用转换器）。</summary>
    public static readonly DirectProperty<FeatherIconButton, bool> HasGlyphProperty =
        AvaloniaProperty.RegisterDirect<FeatherIconButton, bool>(nameof(HasGlyph), o => o.HasGlyph);

    private bool _hasGlyph;

    static FeatherIconButton()
    {
        GlyphProperty.Changed.AddClassHandler<FeatherIconButton>((button, _) =>
            button.SetAndRaise(HasGlyphProperty, ref button._hasGlyph,
                !string.IsNullOrEmpty(button.Glyph)));
    }

    public double IconSize
    {
        get => GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    public double BoxSize
    {
        get => GetValue(BoxSizeProperty);
        set => SetValue(BoxSizeProperty, value);
    }

    public string? Glyph
    {
        get => GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    public FontFamily? GlyphFontFamily
    {
        get => GetValue(GlyphFontFamilyProperty);
        set => SetValue(GlyphFontFamilyProperty, value);
    }

    public bool HasGlyph
    {
        get => _hasGlyph;
        private set => SetAndRaise(HasGlyphProperty, ref _hasGlyph, value);
    }
}
