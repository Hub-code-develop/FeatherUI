using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using FeatherUI.Controls;

namespace FeatherUI.Demo;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ToggleTheme(object? sender, RoutedEventArgs e)
    {
        if (Application.Current is null) return;
        Application.Current.RequestedThemeVariant =
            Application.Current.RequestedThemeVariant == ThemeVariant.Dark
                ? ThemeVariant.Light
                : ThemeVariant.Dark;
    }

    private void ShowInfo(object? sender, RoutedEventArgs e) =>
        ToastHost.Show("这是一条普通提示，5 秒后自动收起。", FeatherToastLevel.Info, "提示");

    private void ShowSuccess(object? sender, RoutedEventArgs e) =>
        ToastHost.Show("材质包导出完成，已放到输出目录。", FeatherToastLevel.Success, "导出成功");

    private void ShowWarning(object? sender, RoutedEventArgs e) =>
        ToastHost.Show("网络连接不稳定，部分资源可能未同步。", FeatherToastLevel.Warning, "警告");

    private void ShowError(object? sender, RoutedEventArgs e) =>
        ToastHost.Show("认证失败，请检查账号与重试。", FeatherToastLevel.Error, "启动失败");
}
