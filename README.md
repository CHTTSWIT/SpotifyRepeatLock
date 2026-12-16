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
> 下载与更新日志：<https://github.com/CHTTSWIT/SpotifyRepeatLock/releases>

## 预览

![简体中文主界面](assets/screenshot-zh.png)

![简体中文功能设置](assets/screenshot-features-zh.png)

## 功能特性

- **现代桌面软件**：WPF 深色界面，圆角卡片、侧边导航、状态卡片与实时操作日志；侧边栏与「关于」页面均提供项目 GitHub 链接
- **三种语言**：首次启动时选择 `SZH` 简体中文、`TZH` 繁體中文 或 `EN` English；之后可在「功能」中即时切换，软件界面与 Spotify 内菜单同步生效
- **循环模式锁定**：
  - 单曲循环锁定（默认开启）：切歌或被界面重置后自动恢复单曲循环
  - 循环播放锁定（可按需开启）：切换歌单或播放环境后保持列表循环
- **Spotify 原生右键菜单**：在歌曲、歌单、专辑或任意列表上右键，打开「循环模式锁定」二级菜单，两种锁定可独立开关；可在「功能」中单独启用或关闭
- **底部控制栏二级菜单**：在播放控制栏的循环按钮上右键打开；选项不带前置图标与「锁定」字样，保留展开箭头和勾选标记，与原版 Spotify 菜单风格一致；可在「功能」中单独启用或关闭
- **一键安装**：自动部署 Spicetify、写入插件脚本、注册扩展、注入 Spotify 并重新启动，无需手动运行多个脚本
- **一键卸载**：完整还原 Spotify 客户端，并移除 Spicetify 与循环锁定插件，随后重新启动 Spotify
- **全盘查找 Spotify**：未在默认位置检测到 Spotify 时，自动遍历所有硬盘寻找桌面版 `Spotify.exe` 并启用；若仍未找到，自动打开 Spotify 官方桌面版 `.exe` 安装包（`https://download.scdn.co/SpotifySetup.exe`）下载，不跳转 Microsoft Store
- **运行状态与日志**：检测 Spotify、Spicetify、插件与当前设置状态，安装/卸载过程显示实时步骤与日志
- **检查更新**：在「关于」页面点击「检查更新」访问 GitHub 最新 Release；发现新版本时自动打开最新发布页面，已是最新版本时显示当前版本提示
- **双版本发布**：
  - **简洁版 Lite**：单文件程序；本机没有 Spicetify 时，沿用原脚本逻辑从 Spicetify 官方 GitHub 仓库下载最新版再安装
  - **离线完整版 Offline Full**：内嵌完整的 Spicetify 2.46.7 官方 Windows x64 安装包，安装、卸载、备份与还原全程完全不联网
- **隐私友好**：无遥测、无账号系统、不上传任何数据；设置文件仅保存在本地 `%APPDATA%\SpotifyRepeatLock\settings.json`

## 下载与版本选择

前往 [Releases](https://github.com/CHTTSWIT/SpotifyRepeatLock/releases) 下载 `v2.1.0`：

| 版本 | 文件名 | Spicetify 来源 | 安装时是否需要联网 |
| --- | --- | --- | --- |
| 简洁版 Lite | `SpotifyRepeatLock-v2.1.0-Lite.zip` | 本机缺少时从 Spicetify 官方 GitHub 仓库下载 | 已安装 Spicetify 时不需要；否则需要联网下载 |
| 离线完整版 Offline Full | `SpotifyRepeatLock-v2.1.0-Offline-Full.zip` | 内嵌 Spicetify 2.46.7 官方 Windows x64 压缩包 | **完全不需要联网** |

两个版本都是自包含单文件程序（win-x64），无需另行安装 .NET 运行时。解压后运行 `SpotifyRepeatLock.exe` 即可。

## 使用方法

1. 解压下载的压缩包，运行 `SpotifyRepeatLock.exe`
2. 首次启动时选择界面语言：`SZH` 简体中文、`TZH` 繁體中文 或 `EN` English
3. 在「概览」查看运行状态，点击 **一键安装**：
   - 自动关闭 Spotify
   - 检测 Spicetify；缺少时按版本自动下载或解压离线内嵌安装包
   - 首次安装自动创建 Spotify 原始文件备份
   - 写入与当前设置对应的插件脚本并注册到 Spicetify
   - 注入 Spotify 并重新启动
4. 如需调整语言、底部控制栏二级菜单或 Spotify 原生右键菜单，在「功能」中修改后点击 **立即应用**（或回到「概览」点击 **应用设置**）
5. 如需彻底移除，点击 **一键卸载**：还原 Spotify 客户端，删除 Spicetify 运行环境、配置与本插件，并重新启动 Spotify
6. 在「关于」页面点击 **检查更新** 可检查 GitHub 最新版本，有新版本时会自动打开最新发布页面

### 在 Spotify 中使用

- **原生右键菜单**：在任意歌曲、歌单、专辑或列表上点击右键 → 「循环模式锁定」→ 选择锁定单曲循环或锁定循环播放（可在「功能」中启用或关闭原生右键菜单）
- **底部控制栏菜单**：在播放控制栏的循环按钮上点击右键 → 「循环模式」→ 选择单曲循环或循环播放；左键点击循环按钮仍按 Spotify 原生方式切换循环模式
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

Spotify 客户端更新可能覆盖 Spicetify 注入的文件。重新打开软件，在「概览」点击 **应用设置**（或 **一键安装**）即可重新注入。

**底部控制栏右键没有二级菜单**

确认「功能」中的「底部控制栏二级菜单」已启用，并点击 **立即应用**，然后重新打开 Spotify。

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

需要 [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)（Windows x64）。仓库根目录提供构建脚本：

```powershell
.\build-release.ps1 -DotNet dotnet
```

脚本会：

1. 检查本地缓存 `build\spicetify-2.46.7-windows-x64.zip`；若不存在则从 Spicetify 官方 GitHub Releases 下载并校验 SHA-256
2. 分别发布 `BundleSpicetify=false`（简洁版）与 `BundleSpicetify=true`（离线完整版）的自包含单文件程序
3. 在 `dist\` 生成 `SpotifyRepeatLock-v2.1.0-Lite.zip` 与 `SpotifyRepeatLock-v2.1.0-Offline-Full.zip`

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
- 已在 Windows 10、Spotify 1.3.13 与 Spicetify 2.46.7 上验证，其他版本未逐一测试。

## 更新日志

### v2.1.0（2026-12-17）

- 「Spotify 原生右键菜单」由始终启用改为「功能」页面中的独立开关，可按需启用或关闭，并同步写入插件脚本
- 「关于」页面新增「检查更新」按钮：访问 GitHub 最新 Release，发现新版本时自动打开最新发布页面，否则显示当前已是最新版本
- 未检测到 Spotify 时自动遍历所有硬盘寻找桌面版 Spotify（支持非默认安装路径并自动配置 Spicetify 的路径）
- 若全盘仍未找到 Spotify，自动打开 Spotify 官方桌面版 `.exe` 安装包下载链接，不使用 Microsoft Store 版本
- 状态卡片显示原生右键菜单的启用状态，以及全盘查找与官方下载引导状态（SZH / TZH / EN 三语）
- 简洁版与离线完整版同步更新，版本号升级至 v2.1.0

### v2.0.0（2026-12-17）

- 新增现代化 WPF 桌面软件，整合此前全部循环锁定功能与安装、卸载流程
- 首次启动提供语言选择界面，支持 `SZH` 简体中文、`TZH` 繁體中文、`EN` English 三种语言
- 软件界面支持三语即时切换，并与 Spotify 内插件菜单语言保持同步
- 新增「功能设置」页面：可配置插件语言、开关底部控制栏二级菜单，并查看两种锁定行为说明
- 新增「概览」状态面板：显示 Spotify、Spicetify、插件与当前设置状态
- 简化安装与卸载：一键自动安装本体扩展与 Spicetify，一键还原 Spotify 并移除 Spicetify 与扩展
- 新增实时操作进度与日志，自动清理 Spicetify 输出中的 ANSI 颜色控制字符
- 软件侧边栏与「关于」页面均添加项目 GitHub 链接与 Releases 链接
- Release 提供简洁版与离线完整版：简洁版按需从官方仓库下载 Spicetify，离线完整版内嵌 Spicetify 2.46.7 完整压缩包，安装与卸载全程无需联网
- README 改为 `README.md` 与 `README.en.md` 独立双语文件，顶部使用国旗图标按钮切换，更新日志按语言分开

### v1.1.1（2026-12-17）

- 底部播放控制栏二级菜单移除选项前置图标
- 底部播放控制栏菜单文案移除「锁定」字样：一级菜单改为「循环模式」，二级菜单改为「单曲循环」「循环播放」
- 保留右侧展开箭头与勾选标记，原生右键菜单文案保持不变
- README 增加中文与 English 切换按钮，更新日志按语言分区

### v1.1.0（2026-12-17）

- 新增底部播放控制栏循环按钮的右键二级锁定菜单，菜单尺寸、颜色、圆角、勾选标记和悬停样式均对齐 Spotify 原生菜单
- 底部控制栏二级菜单支持独立开关；安装 `install.bat` 时会单独询问是否启用
- 安装脚本新增 `SZH` 简体中文、`TZH` 繁體中文、`EN` English 三种语言选择，并增加二次确认，确认提示同时显示三种语言
- 扩展界面支持三种语言，菜单标题、锁定选项与通知文案采用 Spotify 官方本地化术语
- 简体中文选项文案「锁定列表循环」统一为「锁定循环播放」，与 Spotify 官方简体中文术语保持一致
- 改进安装脚本交互输入的兼容性，修复部分环境下标准输入被 `chcp` 消耗导致反复提示输入无效的问题

### v1.0.0

- 首个版本：修复切歌或切换播放列表后单曲循环被取消的问题
- 提供 Spotify 原生右键菜单「循环模式锁定」及两个独立锁定选项
- 提供四个独立的安装与卸载 bat 脚本

## 许可

MIT，详见 [LICENSE](LICENSE)。