using Avalonia;
using Avalonia.Controls;

namespace FeatherUI.Controls;

/// <summary>
/// 圆角卡片容器：浅描边 + 柔和投影 + 分级底色，层级不再只靠 1px 线条。
/// 默认圆角取 FuiRadiusLg（16），可用 <see cref="CornerRadius" /> 单独覆盖。
/// </summary>
public class FeatherCard : ContentControl
{
    public static readonly StyledProperty<bool> IsRaisedProperty =
        AvaloniaProperty.Register<FeatherCard, bool>(nameof(IsRaised));

    public static readonly StyledProperty<bool> ShowBorderProperty =
        AvaloniaProperty.Register<FeatherCard, bool>(nameof(ShowBorder), true);

    public static readonly StyledProperty<Thickness> ContentPaddingProperty =
        AvaloniaProperty.Register<FeatherCard, Thickness>(nameof(ContentPadding), new Thickness(18));

    /// <summary>抬高一级的底色与更明显的投影（用于浮层里的卡片）。</summary>
    public bool IsRaised
    {
        get => GetValue(IsRaisedProperty);
        set => SetValue(IsRaisedProperty, value);
    }

    public bool ShowBorder
    {
        get => GetValue(ShowBorderProperty);
        set => SetValue(ShowBorderProperty, value);
    }

    public Thickness ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

}
