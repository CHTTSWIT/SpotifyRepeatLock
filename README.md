# SpotifyRepeatLock

<p align="center">
  <a href="#中文"><img src="assets/lang-zh.svg" alt="中文" height="30"></a>
  <a href="#english"><img src="assets/lang-en.svg" alt="English" height="30"></a>
</p>

## 中文

让 Windows 桌面版 Spotify 的「单曲循环」像国内音乐软件一样，切歌后依然保持。

Spotify 原生的单曲循环会在切换到下一首或切换播放列表时自动取消。这个项目是一个轻量的 Spicetify 扩展，会记住你选择的循环模式，并在切歌后恢复它；同时在 Spotify 原生右键菜单和底部播放控制栏的循环按钮上都提供两级菜单，让你自己决定要锁定哪种循环模式。

### 功能

- 修复开启单曲循环后，切换歌曲或播放列表导致单曲循环被重置的问题
- 可选锁定循环播放：切换歌曲或播放列表后仍保持列表循环
- Spotify 原生右键菜单：一级菜单「循环模式锁定」，二级菜单「锁定单曲循环」「锁定循环播放」
- 底部播放控制栏：在循环按钮上点击右键，打开与原生菜单风格一致的两级菜单；菜单不显示前置图标，选项文案不含「锁定」字样，左键仍保持 Spotify 原生循环切换
- 菜单使用 Spotify 原生图标、原生勾选标记与原生通知提示，不引入额外窗口
- 两个锁定选项可独立勾选，也可同时开启
- 手动点击播放栏的循环按钮改变模式或关闭后，扩展会尊重你的操作，不会强制改回
- 安装时可选 **SZH 简体中文**、**TZH 繁體中文**、**EN English** 三种界面语言，菜单与提示所用词汇取自 Spotify 官方本地化术语
- 安装时可单独选择是否启用底部控制栏二级菜单
- 设置保存在 Spotify 本地存储中，重启 Spotify 后继续生效
- 四个独立脚本：插件安装、插件卸载、Spicetify 安装、Spicetify 卸载互不混杂

### 使用

#### 原生右键菜单

1. 在 Spotify 任意歌曲、歌单或专辑条目上点击右键
2. 找到一级菜单「循环模式锁定」并展开二级菜单
3. 按需要勾选：
   - **锁定单曲循环**（默认开启）：在单曲循环模式下切歌或切换播放列表后，仍保持单曲循环
   - **锁定循环播放**（默认关闭）：在列表循环模式下切歌或切换播放列表后，仍保持列表循环

#### 底部控制栏二级菜单

1. 在底部播放控制栏的循环按钮上点击右键
2. 一级菜单显示「循环模式」，展开二级菜单
3. 按需要选择「单曲循环」或「循环播放」

控制栏菜单不显示前置图标，文案中也不含「锁定」二字；右侧勾选标记表示对应锁定当前是否启用。左键点击循环按钮仍然是 Spotify 原生的循环模式切换，不会被扩展拦截。两个锁定选项可以同时勾选；取消勾选即可关闭对应锁定。每次切换选项都会出现 Spotify 原生提示。

### 环境要求

- Windows 10 / 11
- 官方 Windows 桌面版 Spotify（已安装并登录）
- 首次安装 Spicetify 时需要能访问 GitHub
- 安装脚本会短暂关闭并重新启动 Spotify

### 安装

按顺序双击运行两个脚本即可：

1. `install-spicetify.bat`
   - 检查本机是否已有 Spicetify
   - 若没有，则通过 GitHub 官方仓库下载 Spicetify CLI 到 `%LOCALAPPDATA%\spicetify`
   - 关闭 Spotify 并创建原始文件备份到 `%APPDATA%\spicetify\Backup`
2. `install.bat`
   - 首先选择安装语言：`SZH` 简体中文、`TZH` 繁體中文、`EN` English，并再次确认选择
   - 随后选择是否启用底部播放控制栏的二级菜单（`Y` 启用 / `N` 禁用）
   - 按所选语言写入扩展文件到 `%APPDATA%\spicetify\Extensions`
   - 写入 Spicetify 扩展配置
   - 应用修改并重新启动 Spotify

选择语言时，脚本会先用简体中文、繁體中文、English 三种语言同时显示询问；确认后，插件内的菜单和通知会使用你所选择的语言显示。之后如需更改语言或开关控制栏二级菜单，重新运行 `install.bat` 即可。

> 如果当前命令行具有管理员权限，脚本会自动为 Spicetify 加上 `--bypass-admin`，无需手动处理。

### 卸载

- `uninstall.bat`：只卸载本插件，保留 Spicetify 运行环境。会从 Spicetify 配置和界面注入文件中移除 `repeat-lock.js`，重新应用并启动 Spotify。
- `uninstall-spicetify.bat`：执行 `spicetify restore` 还原 Spotify 客户端，然后删除 `%LOCALAPPDATA%\spicetify` 与 `%APPDATA%\spicetify`，本插件也会一并移除；之后 Spotify 回到官方原始状态。

四个脚本都不会安装系统服务、写入注册表或创建开机启动项。

### 常见问题

**右键菜单里没有「循环模式锁定」或底部控制栏菜单里没有「循环模式」？**

确认已运行过 `install.bat`，并彻底退出后重新打开 Spotify。如果安装时把底部控制栏二级菜单选成了 `N`，重新运行 `install.bat` 并选择 `Y` 即可启用。如果 Spotify 自动更新覆盖了注入文件，重新运行一次 `install.bat` 即可恢复。

**安装时报错「尚未初始化 Spicetify 备份」？**

请先运行 `install-spicetify.bat`，完成后再运行 `install.bat`。

**安装或应用失败？**

脚本会在 `%TEMP%` 下生成对应日志：

- `spotify-repeat-lock-spicetify-install.log`
- `spotify-repeat-lock-install.log`
- `spotify-repeat-lock-uninstall.log`
- `spotify-repeat-lock-spicetify-uninstall.log`

**Spotify 更新后插件失效？**

Spotify 更新客户端后，Spicetify 的界面注入可能被覆盖。先运行 `uninstall-spicetify.bat`，再依次运行 `install-spicetify.bat` 和 `install.bat` 即可重新建立备份与注入。

**bat 脚本中文乱码？**

脚本文件按 GBK 编码和 CRLF 换行保存，并已通过 `.gitattributes` 标记为二进制，避免 Git 自动转换。请勿用编辑器将其另存为 UTF-8。

**从源码更新扩展后怎么生效？**

把更新后的文件覆盖 `extension\repeat-lock.js`，再运行一次 `install.bat`。

### 更新日志

#### v1.1.1（2026-12-17）

- 底部播放控制栏二级菜单移除选项前置图标
- 底部播放控制栏菜单文案移除「锁定」字样：一级菜单改为「循环模式」，二级菜单改为「单曲循环」「循环播放」
- 保留右侧展开箭头与勾选标记，原生右键菜单文案保持不变
- README 增加中文与 English 切换按钮，更新日志按语言分区

#### v1.1.0（2026-12-17）

- 新增底部播放控制栏循环按钮的右键二级锁定菜单，菜单尺寸、颜色、圆角、勾选标记和悬停样式均对齐 Spotify 原生菜单
- 底部控制栏二级菜单支持独立开关；安装 `install.bat` 时会单独询问是否启用
- 安装脚本新增 `SZH` 简体中文、`TZH` 繁體中文、`EN` English 三种语言选择，并增加二次确认，确认提示同时显示三种语言
- 扩展界面支持三种语言，菜单标题、锁定选项与通知文案采用 Spotify 官方本地化术语
- 简体中文选项文案「锁定列表循环」统一为「锁定循环播放」，与 Spotify 官方简体中文术语保持一致
- 改进安装脚本交互输入的兼容性，修复部分环境下标准输入被 `chcp` 消耗导致反复提示输入无效的问题

#### v1.0.0

- 首个版本：修复切歌或切换播放列表后单曲循环被取消的问题
- 提供 Spotify 原生右键菜单「循环模式锁定」及两个独立锁定选项
- 提供四个独立的安装与卸载 bat 脚本

### 隐私与安全

- `extension/repeat-lock.js` 完全在本地运行，不联网、不收集数据、不上传任何信息，也不读取账号凭证
- 脚本只读写 Spotify 与 Spicetify 的本地目录和配置
- 整个项目唯一的联网行为：`install-spicetify.bat` 通过 GitHub API 查询 `spicetify/cli` 最新版本，并从 GitHub Releases 下载 Windows 压缩包

### 第三方组件与风险说明

- **Spicetify**：社区开源的第三方 Spotify 客户端定制工具，并非 Spotify 官方产品。官方仓库为 <https://github.com/spicetify/cli>，官方发布页为 <https://github.com/spicetify/cli/releases>，两者均为第三方项目在 GitHub 上的官方渠道，不是 Spotify 官方站点。使用第三方工具修改 Spotify 客户端可能违反 Spotify 的服务条款，并可能带来账号或客户端稳定性风险，请自行判断并承担使用风险。`uninstall-spicetify.bat` 会通过 Spicetify 自带备份还原客户端文件。
- **Spotify** 是 Spotify AB 的商标，本项目与 Spotify AB 无任何关联。
- 本项目已在 Windows 10/11、Spotify 1.3.13 与 Spicetify 2.46.7 上验证，其他版本未逐一测试。

### 目录结构

```
SpotifyRepeatLock/
├── assets/
│   ├── lang-zh.svg
│   └── lang-en.svg
├── extension/
│   └── repeat-lock.js
├── install-spicetify.bat
├── install.bat
├── uninstall.bat
├── uninstall-spicetify.bat
├── LICENSE
├── README.md
├── .gitignore
└── .gitattributes
```

### 许可

MIT，详见 [LICENSE](LICENSE)。

---

## English

Keep Spotify's repeat-one mode active on Windows desktop like mainstream music apps after tracks or playlists change.

Spotify's native repeat-one mode is automatically canceled when you switch to another track or playlist. SpotifyRepeatLock is a lightweight Spicetify extension that remembers your chosen repeat mode and restores it after track changes. It provides two-level menus in both Spotify's native context menu and on the repeat button in the bottom playback bar, so you can decide which repeat mode should be locked.

### Features

- Fixes repeat-one being reset after changing tracks or playlists
- Optional lock for repeat mode: keeps playlist repeat active after changing tracks or playlists
- Spotify native context menu: top-level "Repeat mode lock" with "Lock repeat one" and "Lock repeat"
- Bottom playback bar: right-click the repeat button to open a two-level menu matching Spotify's native style; the menu has no leading icons and no "Lock" wording, and left-click still cycles native repeat modes
- Menus use Spotify native icons, check marks, and notifications with no extra window
- The two lock options can be toggled independently or enabled together
- Manually changing repeat mode with the playback bar button is respected and is not force-reverted
- Installer supports **SZH Simplified Chinese**, **TZH Traditional Chinese**, and **EN English** interface languages, using Spotify official localization terminology
- Installer separately asks whether to enable the bottom bar two-level menu
- Settings are stored in Spotify local storage and persist across restarts
- Four standalone scripts keep plugin install/uninstall and Spicetify install/uninstall separate

### Usage

#### Native Context Menu

1. Right-click any track, playlist, or album item in Spotify
2. Open the "Repeat mode lock" submenu
3. Toggle as needed:
   - **Lock repeat one** (enabled by default): keeps repeat-one after changing tracks or playlists
   - **Lock repeat** (disabled by default): keeps playlist repeat after changing tracks or playlists

#### Bottom Playback Bar Menu

1. Right-click the repeat button in the bottom playback bar
2. Open the "Repeat mode" submenu
3. Choose "Repeat one" or "Repeat" as needed

The bottom bar menu has no leading icons and no "Lock" wording; the check mark on the right indicates whether the corresponding lock is enabled. Left-clicking the repeat button still cycles Spotify's native repeat modes. Both lock options can be enabled together; clear a check mark to disable it. Every change shows a native Spotify notification.

### Requirements

- Windows 10 / 11
- Official Spotify for Windows desktop client (installed and signed in)
- GitHub access is required for the first Spicetify installation
- The installer briefly closes and restarts Spotify

### Installation

Run the two scripts in order:

1. `install-spicetify.bat`
   - Checks whether Spicetify is already installed
   - If missing, downloads Spicetify CLI from the official GitHub repository to `%LOCALAPPDATA%\spicetify`
   - Closes Spotify and creates a backup of original files in `%APPDATA%\spicetify\Backup`
2. `install.bat`
   - Select the install language: `SZH` Simplified Chinese, `TZH` Traditional Chinese, or `EN` English, then confirm the selection
   - Choose whether to enable the bottom playback bar two-level menu (`Y` enable / `N` disable)
   - Write the extension file to `%APPDATA%\spicetify\Extensions` in the selected language
   - Update the Spicetify extension configuration
   - Apply changes and restart Spotify

During language selection, the script asks in Simplified Chinese, Traditional Chinese, and English at the same time; after confirmation, extension menus and notifications use the selected language. To change the language or toggle the bottom bar menu later, run `install.bat` again.

> If the current command prompt has administrator rights, the script automatically adds `--bypass-admin` for Spicetify.

### Uninstall

- `uninstall.bat`: removes only this plugin while keeping the Spicetify environment. It removes `repeat-lock.js` from Spicetify configuration and injected UI files, reapplies, and restarts Spotify.
- `uninstall-spicetify.bat`: runs `spicetify restore` to restore the Spotify client, then removes `%LOCALAPPDATA%\spicetify` and `%APPDATA%\spicetify`, which also removes this plugin and returns Spotify to its official state.

None of the four scripts installs services, writes registry entries, or creates startup items.

### FAQ

**The context menu is missing "Repeat mode lock" or the bottom bar menu is missing "Repeat mode".**

Make sure `install.bat` has been run and fully quit and reopen Spotify. If the bottom bar two-level menu was set to `N` during installation, run `install.bat` again and choose `Y`. If a Spotify update overwrote injected files, run `install.bat` again to restore them.

**Installation reports that the Spicetify backup has not been initialized.**

Run `install-spicetify.bat` first, then run `install.bat`.

**Installation or apply failed.**

The scripts write logs under `%TEMP%`:

- `spotify-repeat-lock-spicetify-install.log`
- `spotify-repeat-lock-install.log`
- `spotify-repeat-lock-uninstall.log`
- `spotify-repeat-lock-spicetify-uninstall.log`

**The extension stops working after a Spotify update.**

A Spotify client update may overwrite Spicetify injected files. Run `uninstall-spicetify.bat`, then run `install-spicetify.bat` and `install.bat` again to recreate the backup and injection.

**Chinese text in the bat scripts is garbled.**

The scripts are saved as GBK with CRLF line endings and marked as binary in `.gitattributes` so Git does not convert them. Do not re-save them as UTF-8.

**How do I apply source changes?**

Replace `extension\repeat-lock.js` with the updated file and run `install.bat` again.

### Changelog

#### v1.1.1 (2026-12-17)

- Removed leading icons from bottom playback bar submenu items
- Removed the word "Lock" from bottom playback bar menu labels: the top-level menu is now "Repeat mode" with submenu items "Repeat one" and "Repeat"
- Kept the right-side expand arrow and check mark; native context menu labels remain unchanged
- Added Chinese and English switch buttons to the README and separated changelogs by language

#### v1.1.0 (2026-12-17)

- Added a right-click two-level lock menu on the repeat button in the bottom playback bar, matching Spotify native menu sizing, colors, border radius, check marks, and hover styles
- Added an independent switch for the bottom bar two-level menu, asked during `install.bat`
- Added `SZH` Simplified Chinese, `TZH` Traditional Chinese, and `EN` English language selection to the installer with a second confirmation step showing all three languages
- Added three-language support to extension menus, lock options, and notifications using Spotify official localization terminology
- Unified the Simplified Chinese option label to the Spotify official repeat terminology
- Improved installer compatibility with redirected standard input to avoid repeated invalid-input prompts caused by `chcp` consuming input in some environments

#### v1.0.0

- Initial release: fixes repeat-one being canceled after changing tracks or playlists
- Added the Spotify native context menu "Repeat mode lock" with two independent lock options
- Added four standalone install and uninstall batch scripts

### Privacy and Security

- `extension/repeat-lock.js` runs entirely locally, makes no network requests, collects no data, uploads nothing, and never reads account credentials
- Scripts only read and write local Spotify and Spicetify directories and configuration
- The only network activity in the project: `install-spicetify.bat` checks the latest `spicetify/cli` release through the GitHub API and downloads the Windows archive from GitHub Releases

### Third-party Components and Risk Notice

- **Spicetify**: a community open-source third-party Spotify customization tool, not an official Spotify product. Its official repository is <https://github.com/spicetify/cli> and its official release page is <https://github.com/spicetify/cli/releases>; both are official channels of the third-party project on GitHub, not official Spotify sites. Modifying the Spotify client with third-party tools may violate Spotify's Terms of Service and may introduce account or client stability risks. Use at your own discretion and risk. `uninstall-spicetify.bat` restores client files using Spicetify's built-in backup.
- **Spotify** is a trademark of Spotify AB. This project is not affiliated with Spotify AB.
- Verified on Windows 10/11, Spotify 1.3.13, and Spicetify 2.46.7; other versions have not been individually tested.

### Project Structure

```
SpotifyRepeatLock/
├── assets/
│   ├── lang-zh.svg
│   └── lang-en.svg
├── extension/
│   └── repeat-lock.js
├── install-spicetify.bat
├── install.bat
├── uninstall.bat
├── uninstall-spicetify.bat
├── LICENSE
├── README.md
├── .gitignore
└── .gitattributes
```

### License

MIT, see [LICENSE](LICENSE).