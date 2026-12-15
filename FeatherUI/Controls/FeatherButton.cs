using Avalonia;
using Avalonia.Controls;

namespace FeatherUI.Controls;

/// <summary>FeatherUI 按钮的语义变体。与 InfinityUI 的四种变体一一对应。</summary>
public enum FeatherButtonVariant
{
    /// <summary>主操作：主题色实心（现代蓝）+ 柔和投影。</summary>
    Primary,

    /// <summary>次操作：浅描边 + 圆角，悬停时描边染上主题色。</summary>
    Secondary,

    /// <summary>纯文字按钮，用于工具栏、行内操作。</summary>
    Ghost,

    /// <summary>破坏性操作：红色实心。全库唯一允许用红的按钮。</summary>
    Danger
}

/// <summary>
/// FeatherUI 基础按钮：继承 <see cref="Button" /> 以复用 Click / Command / 焦点逻辑，
/// 模板整体自绘，圆角由 <see cref="CornerRadius" /> 控制（默认取 FuiRadiusMd）。
/// </summary>
public class FeatherButton : Button
{
    public static readonly StyledProperty<FeatherButtonVariant> VariantProperty =
        AvaloniaProperty.Register<FeatherButton, FeatherButtonVariant>(nameof(Variant));

    public static readonly StyledProperty<bool> IsCompactProperty =
        AvaloniaProperty.Register<FeatherButton, bool>(nameof(IsCompact));

    public FeatherButtonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public bool IsCompact
    {
        get => GetValue(IsCompactProperty);
        set => SetValue(IsCompactProperty, value);
    }

}
