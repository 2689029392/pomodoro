# 番茄钟 (Pomodoro Timer)

一个基于 WPF 的桌面番茄钟应用，采用 MVVM 架构和 Catppuccin Mocha 暗色主题，帮助你高效管理时间，保持专注。

## 版本信息

- **当前版本**: v1.0.0
- **最后更新**: 2026-05-21

## 技术栈

| 技术 | 用途 |
|------|------|
| **C# 12** | 编程语言 |
| **.NET 8.0** | 运行时与基础框架 |
| **WPF (Windows Presentation Foundation)** | 桌面 UI 框架 |
| **MVVM** | 架构模式 (Model-View-ViewModel) |
| **XAML** | 界面标记语言 |
| **System.Timers.Timer** | 计时器核心 |
| **System.Text.Json** | 本地数据持久化 (设置 / 统计) |
| **System.Windows.Interactivity** | 命令绑定支持 |
| **Catppuccin Mocha** | 配色方案 |

## 技术路线

```
v1.0.0 (当前)
├── 核心番茄钟计时
├── 专注 / 短休息 / 长休息 三阶段循环
├── 环形进度动画
├── 设置窗口（自定义时长）
├── 每日统计持久化
└── 声音通知

v1.1.0 (规划中)
├── 白噪声 / 专注音效
├── 任务清单集成
├── 番茄中断记录
└── 托盘区最小化

v2.0.0 (规划中)
├── 周 / 月统计数据可视化
├── 番茄历史趋势图
├── 自定义主题色
└── 多语言支持

v2.1.0 (规划中)
├── 云同步 (OneDrive / iCloud)
├── 番茄钟小组件
└── 快捷键全局控制
```

## 实现思路

### 架构设计

采用 **MVVM (Model-View-ViewModel)** 架构模式，将 UI 逻辑与业务逻辑分离：

```
┌─────────────────┐    数据绑定    ┌─────────────────┐    调用服务    ┌──────────────┐
│   View (XAML)   │ ◄──────────► │  ViewModel      │ ◄──────────► │   Model /    │
│  MainWindow     │   INPC/命令   │  MainViewModel  │              │   Services   │
│  SettingsWindow │               │                 │              │              │
└─────────────────┘               └─────────────────┘              │ TimerService │
                                                                    │ SettingsSvc  │
                                                                    │ StatisticsSvc│
                                                                    │ NotifySvc    │
                                                                    └──────────────┘
```

- **View**: 纯 XAML，通过 DataContext 绑定 ViewModel
- **ViewModel**: 通过 `INotifyPropertyChanged` 和 `RelayCommand` 驱动 UI 更新
- **Service 层**: 封装计时、设置、统计、通知等核心业务逻辑
- **数据持久化**: 设置与统计数据以 JSON 格式存储于 `%LOCALAPPDATA%/PomodoroTimer/`

### 番茄钟工作流

```
用户点击 [开始]
    │
    ▼
┌──────────┐    完成    ┌────────────┐
│ 专注 25分 │ ────────► │  短休息 5分  │
│  (粉色)   │           │   (绿色)    │
└──────────┘           └────────────┘
    ▲                        │
    │     第4个番茄完成        │
    └─────────────────────────▼
                      ┌────────────┐
                      │  长休息 15分 │
                      │   (绿色)    │
                      └────────────┘
                                │
                                ▼
                        回到专注阶段（循环）
```

- 每完成 1 个番茄，界面上的圆点指示器点亮一个
- 默认 4 个番茄后触发长休息
- 支持跳过休息、暂停/继续/重置

### 环形进度条原理

利用 WPF 的 `Ellipse` 控件和 `StrokeDashArray` 实现：

```
环周长 = 2 × π × 130 ≈ 816.81
进度偏移 = 周长 × (1 - 完成百分比)
```

通过 `ProgressToOffsetConverter`（`IMultiValueConverter`）绑定进度值和周长，计算出 `StrokeDashOffset` 实现环形进度动画。

## 部署环境

### 系统要求

- **操作系统**: Windows 10 1809+ / Windows 11
- **运行时**: .NET 8.0 Desktop Runtime (x64)
- **屏幕**: 分辨率 1280×720 或更高
- **内存**: 最低 256 MB，建议 512 MB+
- **磁盘**: 约 50 MB 空闲空间

### 开发环境

- **Visual Studio 2022** (建议 17.8+) 或 **JetBrains Rider 2023.3+**
- **.NET SDK 8.0**（含桌面开发工作负载）
- **Git**（版本管理）

## 部署步骤

### 方案一：下载发布包直接运行

1. 前往 [Releases](https://github.com/2689029392/pomodoro/releases) 页面
2. 下载最新版本的 `PomodoroTimer-x.x.x.zip`
3. 解压到任意目录
4. 双击运行 `PomodoroTimer.exe`

### 方案二：从源码构建

#### 1. 克隆仓库

```bash
git clone https://github.com/2689029392/pomodoro.git
cd pomodoro
```

#### 2. 确保安装 .NET SDK 8.0

```bash
dotnet --version
# 应输出 8.0.x
```

如果未安装，请前往 [dotnet.microsoft.com](https://dotnet.microsoft.com/zh-cn/download/dotnet/8.0) 下载并安装 .NET SDK 8.0。

#### 3. 还原依赖

```bash
dotnet restore PomodoroTimer/PomodoroTimer.csproj
```

#### 4. 编译项目

```bash
# Debug 模式
dotnet build PomodoroTimer/PomodoroTimer.csproj -c Debug

# Release 模式
dotnet build PomodoroTimer/PomodoroTimer.csproj -c Release
```

#### 5. 运行应用

```bash
dotnet run --project PomodoroTimer/PomodoroTimer.csproj
```

或者直接运行编译产物：

```bash
# Release 模式
./PomodoroTimer/bin/Release/net8.0-windows/PomodoroTimer.exe
```

#### 6. 发布单文件（可选）

```bash
dotnet publish PomodoroTimer/PomodoroTimer.csproj -c Release -o ./publish \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:SelfContained=false
```

生成的可执行文件位于 `./publish/PomodoroTimer.exe`。

### 方案三：使用 Visual Studio 2022

1. 打开 `PomodoroTimer/PomodoroTimer.csproj` 或直接打开根目录文件夹
2. 确保已安装 ".NET 桌面开发" 工作负载
3. 按 `F5` 构建并运行

## 项目结构

```
pomodoro/
├── PomodoroTimer/           # 主项目目录
│   ├── App.xaml             # 应用入口 + 全局样式 / 主题
│   ├── App.xaml.cs          # App 启动代码
│   ├── MainWindow.xaml      # 主窗口 UI (番茄钟界面)
│   ├── MainWindow.xaml.cs   # 主窗口代码隐藏
│   ├── PomodoroTimer.csproj # 项目文件
│   ├── Converters/          # 值转换器
│   │   ├── BoolToVisibilityConverter.cs
│   │   └── ProgressToOffsetConverter.cs
│   ├── Services/            # 业务服务层
│   │   ├── TimerService.cs       # 计时核心
│   │   ├── SettingsService.cs    # 设置读写
│   │   ├── StatisticsService.cs  # 统计持久化
│   │   └── NotificationService.cs # 声音通知
│   ├── ViewModels/          # 视图模型层
│   │   ├── BaseViewModel.cs      # INPC 基类
│   │   ├── MainViewModel.cs      # 主窗口 VM
│   │   └── RelayCommand.cs       # ICommand 实现
│   └── Views/               # 附加视图
│       ├── SettingsWindow.xaml
│       └── SettingsWindow.xaml.cs
├── .gitignore
└── README.md
```

## 功能特性

- 🎯 **专注计时**: 默认 25 分钟，支持 1~60 分钟自定义
- 🌿 **灵活休息**: 短休息（1~30 分钟）/ 长休息（1~60 分钟）
- 🔄 **自动循环**: 专注 → 休息 → 专注的自动流转
- ⏸️ **暂停/继续/重置**: 完整的计时控制
- 📊 **每日统计**: 自动记录每天完成的番茄数和专注时长
- ⚙️ **设置面板**: 自定义各项时长和自动开始行为
- 🎨 **暗色主题**: Catppuccin Mocha 配色，护眼美观
- 🖱️ **无边框窗口**: 干净沉浸的体验，支持拖拽
- 🔔 **完成提醒**: 专注或休息完成时发出系统提示音

## 自定义配置

设置文件路径：`%LOCALAPPDATA%/PomodoroTimer/settings.json`

```json
{
  "FocusDuration": 25,           // 专注时长（分钟）
  "ShortBreakDuration": 5,       // 短休息时长（分钟）
  "LongBreakDuration": 15,       // 长休息时长（分钟）
  "PomodorosBeforeLongBreak": 4, // 长休息间隔番茄数
  "AutoStartBreaks": false,      // 自动开始休息
  "AutoStartFocus": false        // 自动开始专注
}
```

统计数据路径：`%LOCALAPPDATA%/PomodoroTimer/statistics.json`

## License

MIT License
