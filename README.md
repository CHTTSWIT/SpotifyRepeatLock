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

现代化的 Windows 桌面工具, 用于锁定 Spotify 的单曲循环与列表循环状态. 软件集成循环锁定插件, Spicetify 部署与三语言配置, 支持一键安装和一键卸载.

> 项目仓库: <https://github.com/CHTTSWIT/SpotifyRepeatLock>

## 预览

| 概览 | 功能设置 |
| :---: | :---: |
| ![简体中文 - 概览](assets/screenshot-zh.png?v=7) | ![简体中文 - 功能设置](assets/screenshot-features-zh.png?v=7) |
| **配置方案** | **关于软件** |
| ![简体中文 - 配置方案](assets/screenshot-config-zh.png?v=7) | ![简体中文 - 关于软件](assets/screenshot-about-zh.png?v=7) |

在线功能展示: [SpotifyRepeatLock · 完整功能展示](https://chttswit.github.io/SpotifyRepeatLock/showcase.html?lang=zh&v=9)

## 主要修改与新增功能

### 外观与界面

- 主题支持深色, 浅色与跟随系统.
- 强调色独立设置, 提供色轮, 经典色盘, HSV / RGB / HEX 输入与常用颜色保存.
- 全部界面元素统一为直角边框与利落边线.
- 新增界面内容缩放: 50% / 75% / 85% / 95% / 100%, 仅缩放界面内容, 不改变窗口尺寸.
- 新增动画设置: 总开关, 动画速度, 页面切换效果与启动动画开关.
- 升级应用图标, 支持跟随强调色, 经典 Spotify 绿色或自定义颜色.
- 强调色, 应用图标, 界面缩放与动画统一采用总开关加可折叠二级菜单.
- 重构界面渲染与动画, 优化窗口尺寸变化, 页面切换与悬停性能.
- 界面重做为暖调石墨色阶与单一强调色体系: 主按钮改为浅色实体, 强调色只用于选中条, 开关与状态指示灯; 侧边栏改为紧凑导航栏加无边框底栏, 概览改为带指示灯的状态读数列表; 去除渐变表面, 氛围光晕与按钮高光, 全部界面元素统一为直角边框, 动画精简为短时过渡, 开场动画缩短为约 2 秒.
- 移除自定义主题色与效果预览, 精简界面与设置项.
- 改用原生不透明窗口并移除窗口阴影与发光特效, 单文件启用压缩并裁剪多余语言资源, 安装包更小, 界面渲染与动画更流畅.
- 侧边栏与关于页面提供项目 GitHub 链接.

### 循环锁定与菜单

- 单曲循环锁定与列表循环锁定互斥, 同一时间只能开启一个.
- 锁定开启后, 无论切歌, 快速切歌, 切换歌单, 播放环境变化或被界面重置, 始终保持所选循环模式.
- Spotify 原生右键菜单与底部播放控制栏循环按钮二级菜单均可切换或关闭锁定.
- 支持自定义两类菜单的文案与 Spotify 内置前置图标, 并提供实时预览.
- 新增多套配置方案, 支持保存, 切换, 删除, 导入与导出 JSON 配置, 以及一键还原默认文案与图标; 配置页面提供立即应用按钮, 切换方案后可直接写入 Spotify.

### 安装与语言

- 一键安装: 自动部署 Spicetify, 写入插件脚本, 注册扩展, 注入 Spotify 并重启客户端.
- 一键卸载: 还原 Spotify 客户端, 移除 Spicetify 环境与循环锁定插件.
- 自动适配 Spotify 版本更新, 重新安装时刷新备份并注入插件.
- 支持全盘查找桌面版 Spotify, 未找到时打开官方桌面版安装包下载链接.
- 支持简体中文, 繁体中文与 English 三种语言, 软件界面与 Spotify 内菜单同步切换.
- 新增运行状态检测, 实时操作日志与 GitHub Release 检查更新.

### 版本与隐私

- 提供简洁版 Lite 与离线完整版 Offline Full 两种发布版本.
- 无遥测, 无账号系统, 不上传用户数据, 设置仅保存在本地 `%APPDATA%\SpotifyRepeatLock\settings.json`.

## 下载与版本选择

前往 [Releases](https://github.com/CHTTSWIT/SpotifyRepeatLock/releases) 下载 `v2.4.1`:

| 版本 | 文件名 | Spicetify 来源 | 安装时是否需要联网 |
| --- | --- | --- | --- |
| 简洁版 Lite | `SpotifyRepeatLock-v2.4.1-Lite.7z` | 本机缺少时从 Spicetify 官方 GitHub 仓库下载 | 已安装 Spicetify 时不需要; 否则需要联网下载 |
| 离线完整版 Offline Full | `SpotifyRepeatLock-v2.4.1-Offline-Full.7z` | 内嵌 Spicetify 2.46.7 官方 Windows x64 压缩包 | 完全不需要联网 |

两个版本均为自包含单文件程序 (`win-x64`), 无需单独安装 .NET 运行时. 压缩包使用 7-Zip LZMA2 最高压缩率打包, 解压后运行 `SpotifyRepeatLock.exe`.

## 使用方法

1. 解压下载的压缩包并运行 `SpotifyRepeatLock.exe`.
2. 首次启动时选择界面语言: `SZH` 简体中文, `TZH` 繁體中文 或 `EN` English.
3. 在"概览"查看运行状态并点击"一键安装":
   - 自动关闭 Spotify.
   - 检测 Spicetify, 缺少时按版本下载安装或解压离线内嵌包.
   - 首次安装或 Spotify 版本更新后创建或刷新原始文件备份.
   - 写入当前设置对应的插件脚本并注册到 Spicetify.
   - 注入 Spotify 并重新启动客户端.
4. 在"功能"中调整语言, 菜单, 前置图标, 自定义文案, 主题, 缩放与动画, 然后点击"立即应用".
5. 在"配置"页面保存, 切换, 删除, 导入或导出多套配置方案, 设置变更后可直接点击"立即应用"写入 Spotify.
6. 如需彻底移除, 点击"一键卸载"还原 Spotify 客户端并移除 Spicetify 与本插件.

### 在 Spotify 中使用

- 原生右键菜单: 在歌曲, 歌单, 专辑或任意列表上右键, 打开"播放方式锁定"二级菜单.
- 底部控制栏菜单: 在播放控制栏的循环按钮上右键, 打开"播放方式锁定"二级菜单.
- 菜单勾选标记表示对应锁定是否开启, 每次切换显示 Spotify 原生通知.

> 卸载会通过 Spicetify `restore` 还原客户端, 并清理 `%LOCALAPPDATA%\spicetify` 与 `%APPDATA%\spicetify`. 已安装的其他 Spicetify 自定义内容也会一并清理.

## 系统要求

- Windows 10 / 11 x64.
- Windows 桌面版 Spotify, 需已安装并登录过一次.
- 便捷版在缺少 Spicetify 时需要访问 GitHub; 离线完整版安装与卸载不需要网络.
- 兼容保留原版 `install-spicetify.bat`, `install.bat`, `uninstall.bat`, `uninstall-spicetify.bat`.

## 从源码构建

需要 [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (Windows x64) 与 [7-Zip](https://www.7-zip.org/) (`7z` 命令). 在仓库根目录运行:

```powershell
.\build-release.ps1 -DotNet dotnet
```

构建脚本会检查或下载 `build\spicetify-2.46.7-windows-x64.zip`, 发布 Lite 与 Offline Full 两个自包含单文件版本, 并在 `dist\` 生成对应压缩包.

Spicetify 离线包来源: <https://github.com/spicetify/cli/releases/tag/v2.46.7>. SHA-256: `C5A723D31EAE529BA13F6922A7A027124238C7F3DA7EDD182A73EAB03C447E9E`.

## 隐私与安全

- 扩展脚本完全在本地运行, 不联网, 不收集数据, 不上传信息, 不读取账号凭证.
- 软件不包含遥测与自动更新请求.
- 便捷版仅在本机缺少 Spicetify 时访问 `api.github.com` 与 `github.com` 下载官方发布包; 离线完整版安装与卸载全程不联网.
- 检查更新仅在用户主动点击时访问 `api.github.com`.
- 未检测到 Spotify 时仅打开官方桌面版安装包下载链接 `https://download.scdn.co/SpotifySetup.exe`.
- 所有设置保存在本地 `%APPDATA%\SpotifyRepeatLock\settings.json`.

## 第三方组件与风险说明

- **Spicetify**: 社区开源第三方 Spotify 客户端定制工具, 并非 Spotify 官方产品. 官方仓库: <https://github.com/spicetify/cli>, 官方发布页: <https://github.com/spicetify/cli/releases>. 使用第三方工具修改 Spotify 客户端可能违反 Spotify 服务条款, 并可能带来账号或客户端稳定性风险, 请自行判断并承担使用风险. 离线完整版内嵌的 Spicetify CLI 2.46.7 采用 LGPL-2.1 许可证, 副本见 `third_party/Spicetify-LICENSE.txt`.
- **Spotify** 是 Spotify AB 的商标, 本项目与 Spotify AB 无任何关联.
- 已在 Windows 10, Spotify 1.3.14.3042 与 Spicetify 2.46.7 上验证.

## 许可

MIT, 详见 [LICENSE](LICENSE).