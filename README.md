# SpotifyRepeatLock

让 Windows 桌面版 Spotify 的「单曲循环」像国内音乐软件一样，切歌后依然保持。

Spotify 原生的单曲循环会在切换到下一首或切换播放列表时自动取消。这个项目是一个轻量的 Spicetify 扩展，会记住你选择的循环模式，并在切歌后恢复它；同时在 Spotify 原生右键菜单和底部播放控制栏的循环按钮上都提供与原生风格一致的两级菜单，让你自己决定要锁定哪种循环模式。

## 功能

- 修复开启单曲循环后，切换歌曲或播放列表导致单曲循环被重置的问题
- 可选锁定循环播放：切换歌曲或播放列表后仍保持列表循环
- Spotify 原生右键菜单：一级菜单「循环模式锁定」，二级菜单「锁定单曲循环」「锁定循环播放」
- 底部播放控制栏：在循环按钮上点击右键，打开与原生菜单风格一致的二级锁定菜单；左键仍保持 Spotify 原生循环切换
- 菜单使用 Spotify 原生图标、原生勾选标记与原生通知提示，不引入额外窗口
- 两个锁定选项可独立勾选，也可同时开启
- 手动点击播放栏的循环按钮改变模式或关闭后，扩展会尊重你的操作，不会强制改回
- 安装时可选 **SZH 简体中文**、**TZH 繁體中文**、**EN English** 三种界面语言，菜单与提示所用词汇取自 Spotify 官方本地化术语
- 安装时可单独选择是否启用底部控制栏二级菜单
- 设置保存在 Spotify 本地存储中，重启 Spotify 后继续生效
- 四个独立脚本：插件安装、插件卸载、Spicetify 安装、Spicetify 卸载互不混杂

## 使用

### 原生右键菜单

1. 在 Spotify 任意歌曲、歌单或专辑条目上点击右键
2. 找到一级菜单「循环模式锁定」并展开二级菜单
3. 按需要勾选：
   - **锁定单曲循环**（默认开启）：在单曲循环模式下切歌或切换播放列表后，仍保持单曲循环
   - **锁定循环播放**（默认关闭）：在列表循环模式下切歌或切换播放列表后，仍保持列表循环

### 底部控制栏二级菜单

1. 在底部播放控制栏的循环按钮上点击右键
2. 在「循环模式锁定」菜单中展开二级菜单
3. 勾选或取消对应的锁定选项

左键点击循环按钮仍然是 Spotify 原生的循环模式切换，不会被扩展拦截。两个锁定选项可以同时勾选；取消勾选即可关闭对应锁定。每次切换选项都会出现 Spotify 原生提示。

## 环境要求

- Windows 10 / 11
- 官方 Windows 桌面版 Spotify（已安装并登录）
- 首次安装 Spicetify 时需要能访问 GitHub
- 安装脚本会短暂关闭并重新启动 Spotify

## 安装

按顺序双击运行两个脚本即可：

1. `install-spicetify.bat`
   - 检查本机是否已有 Spicetify
   - 若没有，则通过 GitHub 官方仓库下载 Spicetify CLI 到 `%LOCALAPPDATA%\spicetify`
   - 关闭 Spotify 并创建原始文件备份到 `%APPDATA%\spicetify\Backup`
2. `install.bat`
   - 首先选择安装语言：`SZH` 简体中文、`TZH` 繁體中文、`EN` English，并再次确认选择
   - 随后选择是否启用底部播放控制栏的二级锁定菜单（`Y` 启用 / `N` 禁用）
   - 按所选语言写入扩展文件到 `%APPDATA%\spicetify\Extensions`
   - 写入 Spicetify 扩展配置
   - 应用修改并重新启动 Spotify

选择语言时，脚本会先用简体中文、繁體中文、English 三种语言同时显示询问；确认后，插件内的菜单和通知会使用你所选择的语言显示。之后如需更改语言或开关控制栏二级菜单，重新运行 `install.bat` 即可。

> 如果当前命令行具有管理员权限，脚本会自动为 Spicetify 加上 `--bypass-admin`，无需手动处理。

## 卸载

- `uninstall.bat`：只卸载本插件，保留 Spicetify 运行环境。会从 Spicetify 配置和界面注入文件中移除 `repeat-lock.js`，重新应用并启动 Spotify。
- `uninstall-spicetify.bat`：执行 `spicetify restore` 还原 Spotify 客户端，然后删除 `%LOCALAPPDATA%\spicetify` 与 `%APPDATA%\spicetify`，本插件也会一并移除；之后 Spotify 回到官方原始状态。

四个脚本都不会安装系统服务、写入注册表或创建开机启动项。

## 常见问题

**右键菜单或底部控制栏菜单里没有「循环模式锁定」？**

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

## 更新日志

### v1.1.0（2026-12-17）

- 新增底部播放控制栏循环按钮的右键二级锁定菜单，菜单尺寸、颜色、圆角、图标、勾选标记和悬停样式均对齐 Spotify 原生菜单
- 底部控制栏二级菜单支持独立开关；安装 `install.bat` 时会单独询问是否启用
- 安装脚本新增 `SZH` 简体中文、`TZH` 繁體中文、`EN` English 三种语言选择，并增加二次确认，确认提示同时显示三种语言
- 扩展界面支持三种语言，菜单标题、锁定选项与通知文案采用 Spotify 官方本地化术语
- 简体中文选项文案「锁定列表循环」统一为「锁定循环播放」，与 Spotify 官方简体中文术语保持一致
- 改进安装脚本交互输入的兼容性，修复部分环境下标准输入被 `chcp` 消耗导致反复提示输入无效的问题

### v1.0.0

- 首个版本：修复切歌或切换播放列表后单曲循环被取消的问题
- 提供 Spotify 原生右键菜单「循环模式锁定」及两个独立锁定选项
- 提供四个独立的安装与卸载 bat 脚本

## 隐私与安全

- `extension/repeat-lock.js` 完全在本地运行，不联网、不收集数据、不上传任何信息，也不读取账号凭证
- 脚本只读写 Spotify 与 Spicetify 的本地目录和配置
- 整个项目唯一的联网行为：`install-spicetify.bat` 通过 GitHub API 查询 `spicetify/cli` 最新版本，并从 GitHub Releases 下载 Windows 压缩包

## 第三方组件与风险说明

- **Spicetify**：社区开源的第三方 Spotify 客户端定制工具，并非 Spotify 官方产品。官方仓库为 <https://github.com/spicetify/cli>，官方发布页为 <https://github.com/spicetify/cli/releases>，两者均为第三方项目在 GitHub 上的官方渠道，不是 Spotify 官方站点。使用第三方工具修改 Spotify 客户端可能违反 Spotify 的服务条款，并可能带来账号或客户端稳定性风险，请自行判断并承担使用风险。`uninstall-spicetify.bat` 会通过 Spicetify 自带备份还原客户端文件。
- **Spotify** 是 Spotify AB 的商标，本项目与 Spotify AB 无任何关联。
- 本项目已在 Windows 10/11、Spotify 1.3.13 与 Spicetify 2.46.7 上验证，其他版本未逐一测试。

## 目录结构

```
SpotifyRepeatLock/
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

## 许可

MIT，详见 [LICENSE](LICENSE)。