using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace FeatherUI.Controls;

/// <summary>通知级别。只有这四种，红/黄/绿仅在此处出现。</summary>
public enum FeatherToastLevel
{
    Info,
    Success,
    Warning,
    Error
}

/// <summary>
/// 圆角通知卡片：16px 圆角 + 柔和投影 + 左侧圆角语义色条，
/// 标题带语义色小图标胶囊，关闭按钮也是圆形。
/// </summary>
public class FeatherToast : ContentControl
{
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<FeatherToast, string?>(nameof(Title));

    public static readonly StyledProperty<string?> MessageProperty =
        AvaloniaProperty.Register<FeatherToast, string?>(nameof(Message));

    public static readonly StyledProperty<FeatherToastLevel> LevelProperty =
        AvaloniaProperty.Register<FeatherToast, FeatherToastLevel>(nameof(Level));

    public static readonly StyledProperty<string?> GlyphProperty =
        AvaloniaProperty.Register<FeatherToast, string?>(nameof(Glyph));

    /// <summary>图标字形所用的字体；必须是 <see cref="FontFamily" /> 类型。</summary>
    public static readonly StyledProperty<FontFamily?> GlyphFontFamilyProperty =
        AvaloniaProperty.Register<FeatherToast, FontFamily?>(nameof(GlyphFontFamily));

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public FeatherToastLevel Level
    {
        get => GetValue(LevelProperty);
        set => SetValue(LevelProperty, value);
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

    /// <summary>自动关闭计时器，由宿主创建并在关闭时停掉，避免计时器悬挂。</summary>
    internal DispatcherTimer? AutoDismissTimer { get; set; }

    /// <summary>用户点关闭时触发，宿主负责移除。</summary>
    public event EventHandler? Dismissed;

    protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (e.NameScope.Find<Button>("PART_Close") is { } close)
            close.Click += (_, _) => RequestDismiss();
    }

    internal void RequestDismiss()
    {
        Dismissed?.Invoke(this, EventArgs.Empty);
    }
}

/// <summary>
/// 通知宿主：右下角垂直堆叠，自动超时关闭，进出场淡入淡出 + 轻微上移。
/// 放在窗口内容的 <see cref="Panel" /> 里即可，自身不影响布局。
/// </summary>
public class FeatherToastHost : StackPanel
{
    private const int MaxVisible = 4;

    public FeatherToastHost()
    {
        Orientation = Avalonia.Layout.Orientation.Vertical;
        Spacing = 10;
        Width = 344;
        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right;
        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom;
        Margin = new Thickness(0, 0, 20, 20);
        IsHitTestVisible = true;
    }

    /// <summary>图标按级别固定，外部不可改，避免出现第五种颜色。</summary>
    private static string ResolveGlyph(FeatherToastLevel level)
    {
        return level switch
        {
            FeatherToastLevel.Success => "✓",
            FeatherToastLevel.Warning => "!",
            FeatherToastLevel.Error => "✕",
            _ => "i"
        };
    }

    public FeatherToast Show(
        string message,
        FeatherToastLevel level = FeatherToastLevel.Info,
        string? title = null,
        TimeSpan? duration = null)
    {
        var toast = new FeatherToast
        {
            Message = message,
            Title = title,
            Level = level,
            Glyph = ResolveGlyph(level),
            Opacity = 0
        };

        toast.Dismissed += (_, _) => Dismiss(toast);
        Children.Add(toast);

        while (Children.Count > MaxVisible && Children[0] is FeatherToast oldest)
            Dismiss(oldest);

        toast.Transitions = new Transitions
        {
            new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(180) },
            new ThicknessTransition { Property = MarginProperty, Duration = TimeSpan.FromMilliseconds(180) }
        };
        toast.Margin = new Thickness(0, 8, 0, 0);
        Dispatcher.UIThread.Post(() =>
        {
            toast.Opacity = 1;
            toast.Margin = default;
        });

        var timeout = duration ?? TimeSpan.FromSeconds(level == FeatherToastLevel.Error ? 8 : 5);
        if (timeout > TimeSpan.Zero)
        {
            var timer = new DispatcherTimer { Interval = timeout };
            timer.Tick += (_, _) =>
            {
                timer.Stop();
                Dismiss(toast);
            };
            toast.AutoDismissTimer = timer;
            timer.Start();
        }

        return toast;
    }

    public void Dismiss(FeatherToast toast)
    {
        if (!Children.Contains(toast)) return;

        toast.AutoDismissTimer?.Stop();
        toast.AutoDismissTimer = null;

        toast.Transitions = new Transitions
        {
            new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(150) }
        };
        toast.Opacity = 0;

        DispatcherTimer.RunOnce(() =>
        {
            if (Children.Contains(toast)) Children.Remove(toast);
        }, TimeSpan.FromMilliseconds(170));
    }

    public void Clear()
    {
        foreach (var child in Children.OfType<FeatherToast>().ToList())
            Dismiss(child);
    }
}
