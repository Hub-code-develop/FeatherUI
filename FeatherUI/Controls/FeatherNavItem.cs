using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace FeatherUI.Controls;

/// <summary>
/// 圆角导航项。选中态是「主题色浅底 + 主题色文字 + 圆角小指示条」，
/// 比 InfinityUI 的实心反色块更轻，适合侧边栏与底部导航。
/// </summary>
public class FeatherNavItem : Button
{
    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<FeatherNavItem, bool>(nameof(IsActive));

    public static readonly StyledProperty<string?> GlyphProperty =
        AvaloniaProperty.Register<FeatherNavItem, string?>(nameof(Glyph));

    public static readonly StyledProperty<FontFamily?> GlyphFontFamilyProperty =
        AvaloniaProperty.Register<FeatherNavItem, FontFamily?>(nameof(GlyphFontFamily));

    public static readonly StyledProperty<bool> ShowIndicatorProperty =
        AvaloniaProperty.Register<FeatherNavItem, bool>(nameof(ShowIndicator));

    /// <summary>有没有字形，供模板决定显隐。</summary>
    public static readonly DirectProperty<FeatherNavItem, bool> HasGlyphProperty =
        AvaloniaProperty.RegisterDirect<FeatherNavItem, bool>(nameof(HasGlyph), o => o.HasGlyph);

    private bool _hasGlyph;

    static FeatherNavItem()
    {
        GlyphProperty.Changed.AddClassHandler<FeatherNavItem>((item, _) =>
            item.SetAndRaise(HasGlyphProperty, ref item._hasGlyph, !string.IsNullOrEmpty(item.Glyph)));
    }

    public bool HasGlyph
    {
        get => _hasGlyph;
        private set => SetAndRaise(HasGlyphProperty, ref _hasGlyph, value);
    }

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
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

    /// <summary>选中时在左侧显示 3px 主题色圆角指示条（侧边导航用）。</summary>
    public bool ShowIndicator
    {
        get => GetValue(ShowIndicatorProperty);
        set => SetValue(ShowIndicatorProperty, value);
    }

}
