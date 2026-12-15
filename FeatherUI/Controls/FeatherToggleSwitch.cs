using Avalonia;
using Avalonia.Controls.Primitives;

namespace FeatherUI.Controls;

/// <summary>
/// 胶囊开关：轨道是全圆角长条，滑块是圆形，选中时填充主题色并平滑滑到右侧。
/// 继承 <see cref="ToggleButton" /> 以保留 IsChecked 与 Click 语义。
/// </summary>
public class FeatherToggleSwitch : ToggleButton
{
    public static readonly StyledProperty<double> TrackWidthProperty =
        AvaloniaProperty.Register<FeatherToggleSwitch, double>(nameof(TrackWidth), 44);

    public static readonly StyledProperty<double> TrackHeightProperty =
        AvaloniaProperty.Register<FeatherToggleSwitch, double>(nameof(TrackHeight), 24);

    /// <summary>开启时显示在开关右侧的内容。</summary>
    public static readonly StyledProperty<object?> OnContentProperty =
        AvaloniaProperty.Register<FeatherToggleSwitch, object?>(nameof(OnContent));

    /// <summary>关闭时显示在开关右侧的内容。</summary>
    public static readonly StyledProperty<object?> OffContentProperty =
        AvaloniaProperty.Register<FeatherToggleSwitch, object?>(nameof(OffContent));

    public object? OnContent
    {
        get => GetValue(OnContentProperty);
        set => SetValue(OnContentProperty, value);
    }

    public object? OffContent
    {
        get => GetValue(OffContentProperty);
        set => SetValue(OffContentProperty, value);
    }

    public double TrackWidth
    {
        get => GetValue(TrackWidthProperty);
        set => SetValue(TrackWidthProperty, value);
    }

    public double TrackHeight
    {
        get => GetValue(TrackHeightProperty);
        set => SetValue(TrackHeightProperty, value);
    }
}
