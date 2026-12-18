# SpotifyRepeatLock

<p>
  <a href="README.md">
    <img src="assets/flag-cn.svg" width="22" alt="China flag">
    <b>简体中文</b>
  </a>
  &nbsp;|&nbsp;
  <a href="README.en.md">
    <img src="assets/flag-us.svg" width="22" alt="United States flag">
    English
  </a>
</p>

现代化的 Windows 桌面工具，让 Spotify 的单曲循环与列表循环在切歌、切换歌单后依然保持你选择的状态。软件将循环锁定插件、Spicetify 部署与三语配置整合在一起，支持一键安装和一键卸载。

> 项目仓库：<https://github.com/CHTTSWIT/SpotifyRepeatLock>

## 预览

| 概览 | 功能设置 |
| :---: | :---: |
| ![简体中文 · 概览](assets/screenshot-zh.png?v=3) | ![简体中文 · 功能设置](assets/screenshot-features-zh.png?v=3) |
| **配置方案** | **关于软件** |
| ![简体中文 · 配置方案](assets/screenshot-config-zh.png?v=3) | ![简体中文 · 关于软件](assets/screenshot-about-zh.png?v=3) |

**完整功能展示：** [打开完整功能展示页](https://chttswit.github.io/SpotifyRepeatLock/showcase.html?lang=zh&v=5) — 支持在线交互体验：可直接在网页内调整标准主题与自定义主题色、强调色、应用图标颜色、窗口与卡片圆角、界面内容缩放、动画、菜单文案与 Spotify 原生内置图标及配置方案并实时预览（循环锁定在网页演示中已锁定不可操作）；下方另含 17 组中英文实机截图，完整覆盖首次启动、功能设置与菜单自定义、多套配置、关于软件、主题、应用图标、圆角与界面缩放、强调色、动画效果及启动动画。

## 功能特性

- **现代桌面软件**：WPF 现代界面，卡片式布局、强调色光晕、侧边导航、状态卡片与实时操作日志；左下角仅显示版本号；侧边栏与「关于」页面均提供项目 GitHub 链接
- **外观与动画**：支持浅色、深色与跟随系统标准主题，以及整套界面一起变色的自定义主题色；标准主题与自定义主题色互斥，开启任一方会自动关闭另一方。自定义主题色与「颜色」页的强调色彼此独立，均提供调色轮盘与自定义调色盘（色谱、明度条、HSV/RGB 输入）两种取色方式，并可分别保存最多 24 个颜色。主题、强调色、应用图标、边角圆润度、界面缩放与动画均采用「总开关 + 可折叠二级菜单」：总开关关闭时隐藏定制项并恢复默认效果。支持抗锯齿渐变平滑的窗口外边缘圆角（4–28 px，由标题栏、侧边栏、背景光泽层圆角表面自然拼接）与卡片圆角二级选项（窗口圆角关闭时禁止启用，卡片圆角默认关闭且关闭时所有卡片与内嵌面板均为直角）。界面缩放提供 50% / 75% / 85% / 95% / 100% 五档切换，仅缩放软件内容而窗口本身尺寸保持不变，关闭缩放总开关恢复 100%；界面渲染去除模糊阴影与常驻重绘动画以保持流畅。应用图标采用 Simple Icons 官方 Spotify 路径，完全对齐 Spotify 桌面客户端标志的比例与倾角，并在右上角叠加小型单曲循环徽标，纯矢量绘制、无白边杂色光晕，启动画面仅居中显示无徽标、无外框的原生 Spotify 图标，可跟随主题色、跟随强调色、经典绿色或自定义颜色，标题栏、侧边栏、关于页与任务栏同步更新。「关于」默认收起，点击展开并默认进入原版「关于软件」页，内含「关于软件 / 主题 / 颜色 / 动画」分类；支持动画总开关与二级菜单中的动画速度、页面切换效果，首次启动默认播放约 4 秒无文字无语音的开场动画（可点击或按键跳过，可在「动画」中关闭）
- **三种语言**：首次启动时选择 `SZH` 简体中文、`TZH` 繁體中文 或 `EN` English；之后可在「功能」中即时切换，软件界面与 Spotify 内菜单同步生效
- **循环模式锁定**：
  - 单曲循环锁定（默认开启）：切歌或被界面重置后自动恢复单曲循环
  - 循环播放锁定（可按需开启）：切换歌单或播放环境后保持列表循环
- **Spotify 原生右键菜单**：在歌曲、歌单、专辑或任意列表上右键，打开「播放方式锁定」二级菜单，两种锁定可独立开关；可在「功能」中单独启用或关闭
- **底部控制栏二级菜单**：在播放控制栏的循环按钮上右键打开；选项不带「锁定」字样，保留展开箭头和勾选标记，与原版 Spotify 菜单风格一致；可在「功能」中单独启用或关闭，并可自定义是否显示前置图标
- **扩展菜单自定义**：启用前置图标后，「功能」页会在底部控制栏卡片下方展开「自定义底部控制栏二级菜单」，在原生右键菜单卡片下方展开「自定义 Spotify 原生右键菜单」；文本可任意输入，前置图标仅限选择 Spotify 内置图标，右侧实时预览，默认折叠并可随时展开或收起
- **多套配置与一键还原**：侧边栏「配置」页面可保存多套自定义菜单参数、按名称切换或删除，并支持导入与导出 JSON 配置文件；「一键还原」恢复默认文本与图标，已保存的配置列表不受影响
- **自动适配 Spotify 更新**：检测到 Spotify 版本变化并覆盖注入文件后，重新安装会自动刷新备份、重新注入插件，无需手动清理旧备份
- **一键安装**：自动部署 Spicetify、写入插件脚本、注册扩展、注入 Spotify 并重新启动，无需手动运行多个脚本
- **一键卸载**：完整还原 Spotify 客户端，并移除 Spicetify 与循环锁定插件，随后重新启动 Spotify
- **全盘查找 Spotify**：未在默认位置检测到 Spotify 时，自动遍历所有硬盘寻找桌面版 `Spotify.exe` 并启用；若仍未找到，自动打开 Spotify 官方桌面版 `.exe` 安装包（`https://download.scdn.co/SpotifySetup.exe`）下载，不跳转 Microsoft Store
- **运行状态与日志**：检测 Spotify、Spicetify、插件与当前设置状态，安装/卸载过程显示实时步骤与日志
- **检查更新**：在「关于 → 关于软件」页面点击「检查更新」访问 GitHub 最新 Release；发现新版本时自动打开最新发布页面，已是最新版本时显示当前版本提示；Beta 版本会同时检查预发布版本并按语义化版本比较版本号
- **双版本发布**：
  - **简洁版 Lite**：单文件程序；本机没有 Spicetify 时，沿用原脚本逻辑从 Spicetify 官方 GitHub 仓库下载最新版再安装
  - **离线完整版 Offline Full**：内嵌完整的 Spicetify 2.46.7 官方 Windows x64 安装包，安装、卸载、备份与还原全程完全不联网
- **隐私友好**：无遥测、无账号系统、不上传任何数据；设置文件仅保存在本地 `%APPDATA%\SpotifyRepeatLock\settings.json`

## 下载与版本选择

前往 [Releases](https://github.com/CHTTSWIT/SpotifyRepeatLock/releases) 下载 `v2.3.0`：

| 版本 | 文件名 | Spicetify 来源 | 安装时是否需要联网 |
| --- | --- | --- | --- |
| 简洁版 Lite | `SpotifyRepeatLock-v2.3.0-Lite.7z` | 本机缺少时从 Spicetify 官方 GitHub 仓库下载 | 已安装 Spicetify 时不需要；否则需要联网下载 |
| 离线完整版 Offline Full | `SpotifyRepeatLock-v2.3.0-Offline-Full.7z` | 内嵌 Spicetify 2.46.7 官方 Windows x64 压缩包 | **完全不需要联网** |

两个版本都是自包含单文件程序（win-x64），无需另行安装 .NET 运行时。压缩包采用 7-Zip 最高压缩率（LZMA2）打包，可使用 7-Zip 或 Windows 11 自带功能解压；解压后运行 `SpotifyRepeatLock.exe` 即可。

## 使用方法

1. 解压下载的压缩包，运行 `SpotifyRepeatLock.exe`
2. 首次启动时选择界面语言：`SZH` 简体中文、`TZH` 繁體中文 或 `EN` English
3. 在「概览」查看运行状态，点击 **一键安装**：
   - 自动关闭 Spotify
   - 检测 Spicetify；缺少时按版本自动下载或解压离线内嵌安装包
   - 首次安装或 Spotify 版本更新后自动创建/刷新 Spotify 原始文件备份
   - 写入与当前设置对应的插件脚本并注册到 Spicetify
   - 注入 Spotify 并重新启动
4. 如需调整语言、底部控制栏二级菜单、菜单前置图标、自定义菜单文本与图标或 Spotify 原生右键菜单，在「功能」中修改后点击 **立即应用**（或回到「概览」点击 **应用设置**）；保存多套自定义参数请前往侧边栏「配置」页面
5. 如需彻底移除，点击 **一键卸载**：还原 Spotify 客户端，删除 Spicetify 运行环境、配置与本插件，并重新启动 Spotify
6. 在「关于 → 关于软件」页面点击 **检查更新** 可检查 GitHub 最新版本，有新版本时会自动打开最新发布页面

### 在 Spotify 中使用

- **原生右键菜单**：在任意歌曲、歌单、专辑或列表上点击右键 → 「播放方式锁定」→ 选择单曲循环或列表重复播放（可在「功能」中启用或关闭原生右键菜单）
- **底部控制栏菜单**：在播放控制栏的循环按钮上点击右键 → 「播放方式锁定」→ 选择单曲循环或列表重复播放；左键点击循环按钮仍按 Spotify 原生方式切换循环模式；可在「功能」中自定义是否显示前置图标，开启后还可自定义菜单文本与前置图标
- 菜单勾选标记表示对应锁定是否开启；每次切换都会显示 Spotify 原生通知

> 卸载会通过 Spicetify `restore` 还原 Spotify 客户端，并移除 `%LOCALAPPDATA%\spicetify` 与 `%APPDATA%\spicetify`。如果此前还安装了其他 Spicetify 自定义内容，也会一并被清理，这与原 `uninstall-spicetify.bat` 的行为一致。

## 系统要求

- Windows 10 / 11 x64
- Windows 桌面版 Spotify（已安装并登录过一次）
- 简洁版在缺少 Spicetify 时需要访问 GitHub；离线完整版安装与卸载均不需要网络
- 兼容保留原有四个 bat 脚本（`install-spicetify.bat`、`install.bat`、`uninstall.bat`、`uninstall-spicetify.bat`）

## 常见问题

**未检测到 Spotify 客户端**

软件会自动遍历所有硬盘查找 Windows 桌面版 Spotify；如果仍未找到，会自动打开 Spotify 官方桌面版 `.exe` 安装包下载链接（不是 Microsoft Store 版本）。安装并登录一次后，点击 **重新整理状态** 即可。

**安装失败怎么办**

软件会在「概览」的操作日志中显示具体步骤与错误信息。常见原因：Spotify 未完全退出、磁盘不可写，或简洁版下载 Spicetify 时网络不可用；离线完整版不会触发网络下载，可优先使用离线完整版重试。

**Spotify 更新后插件失效**

Spotify 客户端更新可能覆盖 Spicetify 注入的文件。重新打开软件，在「概览」点击 **一键安装**：v2.1.2 起会自动识别 Spotify 版本变化，刷新失效的旧备份并重新注入。

**底部控制栏右键没有二级菜单**

确认「功能」中的「底部控制栏二级菜单」已启用，并点击 **立即应用**，然后重新打开 Spotify。前置图标是否显示可在同一卡片的「控制栏菜单前置图标」中单独开关。

**自定义菜单没有显示在哪里设置**

在「功能」页中：底部控制栏卡片内开启「控制栏菜单前置图标」后，其下方会出现「自定义底部控制栏二级菜单」；原生右键卡片下方始终显示「自定义 Spotify 原生右键菜单」。两个面板默认折叠，点击「展开自定义」即可编辑文本、选择 Spotify 内置图标并查看实时预览。修改后点击 **立即应用** 写入 Spotify。

**多套配置保存后如何恢复默认**

在侧边栏「配置」页面保存、切换或删除配置；点击「一键还原」仅将当前生效的文本与图标恢复为默认值，不会删除配置列表中已保存的配置。点击「导出」可把当前配置与已保存的配置列表写入 JSON 文件；点击「导入」可从 JSON 文件恢复配置列表，同名配置会被覆盖，新配置会追加到列表。导入与导出的文件对话框默认自动打开系统「下载」文件夹。

**Spotify 原生右键没有二级菜单**

确认「功能」中的「Spotify 原生右键菜单」已启用，并点击 **立即应用**，然后重新打开 Spotify。

**检查更新失败怎么办**

「检查更新」需要访问 GitHub API。请检查网络连接或代理设置后重试；离线完整版的安装与卸载仍然完全不依赖网络。

**切换语言后 Spotify 内菜单还是旧语言**

切换语言只会保存设置并更新软件界面，请点击 **立即应用**（或 **应用设置**）写入 Spotify。

**离线完整版真的不联网吗**

离线完整版把 Spicetify 2.46.7 官方压缩包嵌入程序内部，安装与卸载路径只访问本地目录、进程与备份文件，不调用 GitHub API 或下载逻辑。软件中的 GitHub 链接只会在你主动点击时打开浏览器。

**为什么杀毒软件对单文件程序有提示**

程序是自包含的 .NET 8 单文件可执行文件，运行时会把少量原生组件释放到系统临时目录，这是 .NET 单文件打包的正常行为；本项目完全开源，可自行审查源码与构建脚本。

## 从源码构建

需要 [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)（Windows x64）与 [7-Zip](https://www.7-zip.org/)（命令行 `7z`）。仓库根目录提供构建脚本：

```powershell
.\build-release.ps1 -DotNet dotnet
```

脚本会：

1. 检查本地缓存 `build\spicetify-2.46.7-windows-x64.zip`；若不存在则从 Spicetify 官方 GitHub Releases 下载并校验 SHA-256
2. 分别发布 `BundleSpicetify=false`（简洁版）与 `BundleSpicetify=true`（离线完整版）的自包含单文件程序
3. 使用 7-Zip 最高压缩率（LZMA2）在 `dist\` 生成 `SpotifyRepeatLock-v2.3.0-Lite.7z` 与 `SpotifyRepeatLock-v2.3.0-Offline-Full.7z`

Spicetify 离线包来源为官方仓库发布页：<https://github.com/spicetify/cli/releases/tag/v2.46.7>，文件 SHA-256 为 `C5A723D31EAE529BA13F6922A7A027124238C7F3DA7EDD182A73EAB03C447E9E`。

## 目录结构

```
SpotifyRepeatLock/
├─ src/
│  └─ SpotifyRepeatLock.App/
│     ├─ App.xaml / App.xaml.cs
│     ├─ MainWindow.xaml / MainWindow.xaml.cs
│     ├─ Assets/                 # 应用图标
│     ├─ Services/
│     │  ├─ InstallerService.cs  # 一键安装/卸载、Spicetify 引导、注入与还原
│     │  ├─ Localization.cs      # SZH / TZH / EN 文案
│     │  ├─ MenuCatalog.cs       # 菜单自定义槽位、Spotify 内置图标与配置编解码
│     │  ├─ Models.cs            # 设置、路径、状态模型
│     │  ├─ SpotifyLocator.cs    # 全盘查找 Spotify 与官方桌面版安装包链接
│     │  └─ UpdateService.cs     # GitHub 最新 Release 检查与版本比较
│     └─ SpotifyRepeatLock.App.csproj
├─ extension/
│  └─ repeat-lock.js             # Spicetify 扩展源码
├─ assets/                       # 预览截图、语言切换图标、应用图标
├─ third_party/
│  └─ Spicetify-LICENSE.txt      # Spicetify LGPL-2.1 许可证副本
├─ build-release.ps1             # 简洁版与离线完整版构建脚本
├─ install-spicetify.bat         # 兼容保留的旧版脚本
├─ install.bat
├─ uninstall.bat
├─ uninstall-spicetify.bat
├─ LICENSE
├─ THIRD-PARTY-NOTICES.md
├─ README.md
└─ README.en.md
```

## 隐私与安全

- 扩展脚本完全在本地运行，不联网、不收集数据、不上传任何信息，也不读取账号凭证
- 软件不上传任何数据，不包含遥测或自动更新请求
- 简洁版仅在本机缺少 Spicetify 时访问 `api.github.com` 与 `github.com` 下载 Spicetify 官方发布包；离线完整版安装与卸载完全不联网
- 「检查更新」仅在你主动点击时访问 `api.github.com` 获取最新 Release 信息
- 未找到 Spotify 时仅在你于本机未检测到安装的情况下打开一次 Spotify 官方桌面版 `.exe` 安装包下载链接（`https://download.scdn.co/SpotifySetup.exe`）
- 软件侧边栏与「关于」页面的 GitHub 链接仅在你主动点击时用默认浏览器打开
- 所有设置保存在本地 `%APPDATA%\SpotifyRepeatLock\settings.json`

## 第三方组件与风险说明

- **Spicetify**：社区开源的第三方 Spotify 客户端定制工具，并非 Spotify 官方产品。官方仓库：<https://github.com/spicetify/cli>，官方发布页：<https://github.com/spicetify/cli/releases>。以上均为第三方项目在 GitHub 上的官方渠道，不是 Spotify 官方站点。使用第三方工具修改 Spotify 客户端可能违反 Spotify 的服务条款，并可能带来账号或客户端稳定性风险，请自行判断并承担使用风险。离线完整版内嵌的 Spicetify CLI 2.46.7 采用 LGPL-2.1 许可证，许可证副本见 `third_party/Spicetify-LICENSE.txt`。
- **Spotify** 是 Spotify AB 的商标，本项目与 Spotify AB 无任何关联。
- 已在 Windows 10、Spotify 1.3.14.3042 与 Spicetify 2.46.7 上验证，其他版本未逐一测试。Spicetify 2.46.7 的发布说明标注兼容范围到 Spotify 1.3.9，本版通过更新后的备份刷新流程在 1.3.14.3042 上实测可用；如 Spotify 后续再次更新覆盖注入文件，请在软件中重新点击 **一键安装**，或关注 Spicetify 官方更新。

## 许可

MIT，详见 [LICENSE](LICENSE)。