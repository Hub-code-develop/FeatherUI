# FeatherUI

圆角 + 柔和阴影的现代化 Avalonia 控件库，是 [InfinityUI](https://github.com/Hub-code-develop/InfinityUI) 直角体系的替代方案。控件类型与模板全部自绘，不继承第三方视觉主题。

## 设计取向

| 维度 | InfinityUI | FeatherUI |
| --- | --- | --- |
| 圆角 | `InfRadius = 0`，全直角 | 四级圆角令牌：4 / 8 / 10 / 16 + 胶囊 999 |
| 层级 | 仅靠 1px 描边与灰阶 | 浅描边 + 柔和投影 + 分级底色 |
| 主题色 | 黑白两极 | 克制的蓝（Dark `#7AA2F7` / Light `#3B6FE0`） |
| 语义色 | 红 / 黄 / 绿 | 红 / 黄 / 绿（纪律不变，只用于状态） |
| 交互 | 即时切换 | 背景、描边、阴影、滑块位置带 140–180ms 过渡 |
| 主题 | Dark / Light | Dark / Light，跟随 `RequestedThemeVariant` |

红色只用于错误与破坏性操作，黄色只用于警告，绿色只用于成功；不存在「第六种颜色」。主题色是唯一的彩色扩展，用于主操作与选中态。

## 安装

```
<PackageReference Include="FeatherUI-CodeHub" Version="0.1.0" />
```

## 接入

`App.axaml`：

```xml
<Application.Resources>
  <ResourceDictionary>
    <ResourceDictionary.MergedDictionaries>
      <ResourceInclude Source="avares://FeatherUI/Tokens/FeatherTokens.axaml" />
    </ResourceDictionary.MergedDictionaries>
  </ResourceDictionary>
</Application.Resources>

<Application.Styles>
  <!-- 放在最后，才能覆盖宿主里已有的控件主题 -->
  <StyleInclude Source="avares://FeatherUI/Themes/FeatherTheme.axaml" />
</Application.Styles>
```

## 控件

| 控件 | 说明 |
| --- | --- |
| `FeatherButton` | `Variant`：`Primary` / `Secondary` / `Ghost` / `Danger`；`IsCompact` 切 30 高；`CornerRadius` 可覆盖 |
| `FeatherIconButton` | 圆角方形图标按钮，`Glyph` + `GlyphFontFamily` + `BoxSize`，`CornerRadius` 可覆盖 |
| `FeatherToggleSwitch` | 胶囊轨道 + 圆形滑块，支持 `OnContent` / `OffContent`，滑块带位置过渡 |
| `FeatherCard` | 圆角容器，`IsRaised` 抬高一级层和投影，`ShowBorder` 控制描边，`CornerRadius` 默认 16 |
| `FeatherNavItem` | 圆角导航项，选中态为浅色底 + 主题色文字 + 圆角指示条 |
| `FeatherToast` | 圆角通知卡：左侧圆角语义色条 + 语义色图标胶囊 + 圆形关闭按钮 |
| `FeatherToastHost` | 通知宿主：右下角堆叠、自动超时、淡入淡出 |

示例：

```xml
<ui:FeatherButton Content="开始游戏" Variant="Primary" Click="OnLaunch" />
<ui:FeatherButton Content="删除" Variant="Danger" />
<ui:FeatherIconButton Glyph="&#xe627;" GlyphFontFamily="{StaticResource IconFont}" />

<ui:FeatherCard IsRaised="True" CornerRadius="20">
  <TextBlock Text="内容" />
</ui:FeatherCard>

<ui:FeatherToggleSwitch IsChecked="{Binding Enabled}" OnContent="开" OffContent="关" />
```

```csharp
var host = new FeatherToastHost();
rootPanel.Children.Add(host);

host.Show("安装完成", FeatherToastLevel.Success, "导出成功");
host.Show("认证失败，请检查网络", FeatherToastLevel.Error, "启动失败");
```

## 令牌

颜色：`FuiSurface` / `FuiSurfaceAlt` / `FuiSurfaceRaised`、`FuiBorder` / `FuiBorderStrong`、`FuiOnSurface` / `FuiMuted`、`FuiAccent` / `FuiOnAccent` / `FuiAccentSoft`、`FuiDanger` / `FuiWarning` / `FuiSuccess`（及对应 `Soft`）。

| 令牌 | 值 | 用途 |
| --- | --- | --- |
| `FuiRadiusXs` | 4 | 小徽标、指示条 |
| `FuiRadiusSm` | 8 | 紧凑按钮、图标按钮 |
| `FuiRadiusMd` | 10 | 按钮、导航项（默认 `FuiRadius`） |
| `FuiRadiusLg` | 16 | 卡片、通知 |
| `FuiRadiusPill` | 999 | 开关轨道、滑块、圆形按钮 |

尺寸：`FuiControlHeight`（36）、`FuiControlHeightCompact`（30）、`FuiFontSize`（13）、`FuiFontSizeTitle`（15）、`FuiCardPadding`（18）、`FuiControlPadding`（16,0）。

## 从 InfinityUI 迁移

| InfinityUI | FeatherUI | 备注 |
| --- | --- | --- |
| `InfinityButton` / `InfinityButtonVariant` | `FeatherButton` / `FeatherButtonVariant` | 属性名一致，新增 `CornerRadius` |
| `InfinityIconButton` | `FeatherIconButton` | `BoxSize` 默认 30 → 32，新增 `CornerRadius` |
| `InfinityToggleSwitch` | `FeatherToggleSwitch` | 轨道 42×20 → 44×24，滑块改圆形 |
| `InfinityCard` | `FeatherCard` | `ContentPadding` 默认 14 → 18，新增 `CornerRadius` |
| `InfinityNavItem` | `FeatherNavItem` | 选中态改为浅底主题色文字，高度 38 → 40 |
| `InfinityToast` / `InfinityToastLevel` | `FeatherToast` / `FeatherToastLevel` | 图标增加语义色胶囊底 |
| `InfinityToastHost` | `FeatherToastHost` | 堆叠间距 8 → 10，边距 18/96 → 20/20 |
| `Inf*` 令牌 | `Fui*` 令牌 | 按同名后缀替换，例如 `InfSurface` → `FuiSurface` |
| `InfRadius = 0` | `FuiRadius = 10` | 直角改圆角的核心差异 |

没有提供类型别名：控件类型名不同是为了避免两个主题同时命中同一类型时互相覆盖。批量迁移按上表替换类型名、命名空间和令牌前缀即可。

## 运行示例

```
dotnet run --project FeatherUI.Demo
```

Demo 展示全部控件、明暗主题切换与四种通知。

若本机使用 CodeNet SDK，Roslyn 共享编译服务可能不稳定（表现为构建段错误或 `MSB4166`）；改用：

```
dotnet msbuild FeatherUI.slnx -t:Build -p:Configuration=Debug -p:UseSharedCompilation=false -m:1
```

## 已知限制

- 与 InfinityUI 一样，目前只覆盖 Button / IconButton / ToggleSwitch / Card / NavItem / Toast；TextBox、ComboBox、Slider、菜单与对话框尚未实现。
- 投影使用 Avalonia 12 的 `Border.BoxShadow`，需要 Skia 渲染后端（桌面平台默认满足）。
- 通知自动关闭依赖 UI 线程的 `DispatcherTimer`，后台线程调用 `Show` 需自行切回 UI 线程。
- 仍继承 InfinityUI 的 GPL-3.0-or-later 许可；商用前请自行确认兼容性 qwq

## 许可

GPL-3.0-or-later。详见 `LICENSE`。
