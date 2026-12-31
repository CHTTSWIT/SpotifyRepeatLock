namespace SpotifyRepeatLock.Services;

public static class L
{
    public static string Current { get; set; } = "SZH";

    private static readonly Dictionary<string, string> Szh = new();
    private static readonly Dictionary<string, string> Tzh = new();
    private static readonly Dictionary<string, string> En = new();

    static L()
    {
        Add("brand.tagline", "循环模式锁定", "重複播放模式鎖定", "Repeat Mode Lock");
        Add("edition.lite", "简洁版", "簡潔版", "Lite");
        Add("edition.full", "离线完整版", "離線完整版", "Offline Full");
        Add("edition.lite.short", "简洁版 · 按需下载 Spicetify", "簡潔版 · 視需要下載 Spicetify", "Lite · Downloads Spicetify on demand");
        Add("edition.full.short", "离线完整版 · 内嵌 Spicetify", "離線完整版 · 內嵌 Spicetify", "Offline Full · Bundled Spicetify");

        Add("onboard.badge", "首次启动", "首次啟動", "FIRST RUN");
        Add("onboard.title", "选择界面语言", "選擇介面語言", "Choose your language");
        Add("onboard.subtitle", "选择后，软件界面与 Spotify 内菜单都会使用该语言。稍后可在「功能」中随时更改。", "選擇後，軟體介面與 Spotify 內選單都會使用該語言。稍後可在「功能」中隨時更改。", "The app interface and Spotify menus will use this language. You can change it anytime in Features.");
        Add("onboard.continue", "继续", "繼續", "Continue");
        Add("onboard.footnote", "本地运行 · 无需注册 · 不上传任何数据", "本地執行 · 無需註冊 · 不上傳任何資料", "Runs locally · No account required · No data uploaded");
        Add("lang.SZH.name", "简体中文", "简体中文", "简体中文");
        Add("lang.SZH.desc", "Simplified Chinese", "Simplified Chinese", "Simplified Chinese");
        Add("lang.TZH.name", "繁體中文", "繁體中文", "繁體中文");
        Add("lang.TZH.desc", "Traditional Chinese", "Traditional Chinese", "Traditional Chinese");
        Add("lang.EN.name", "English", "English", "English");
        Add("lang.EN.desc", "English", "English", "English");

        Add("nav.overview", "概览", "概覽", "Overview");
        Add("nav.features", "功能", "功能", "Features");
        Add("nav.config", "配置", "配置", "Profiles");
        Add("nav.about", "关于", "關於", "About");

        Add("overview.title", "让循环模式保持你的选择", "讓重複播放模式保持你的選擇", "Keep your repeat mode exactly how you set it");
        Add("overview.subtitle", "一键安装单曲循环与列表循环锁定插件，自动部署 Spicetify，并在切换歌曲或歌单后保持循环状态。", "一鍵安裝單首重複播放與重複播放鎖定外掛，自動部署 Spicetify，並在切換歌曲或播放清單後保持重複播放狀態。", "Install the repeat one and repeat lock extension in one click. Spicetify is configured automatically and your repeat mode stays put across track or playlist changes.");
        Add("status.spotify", "Spotify 客户端", "Spotify 用戶端", "Spotify client");
        Add("status.spotify.ok", "已检测到", "已偵測到", "Detected");
        Add("status.spotify.missing", "未检测到", "未偵測到", "Not detected");
        Add("status.spotify.searching", "正在查找…", "正在尋找…", "Searching…");
        Add("status.spotify.okDetail", "Windows 桌面版 Spotify 可正常使用", "Windows 桌面版 Spotify 可正常使用", "Spotify for Windows is ready");
        Add("status.spotify.foundDetail", "已在其他磁盘位置找到 Windows 桌面版 Spotify", "已在其他磁碟位置找到 Windows 桌面版 Spotify", "Spotify for Windows was found on another drive");
        Add("status.spotify.missingDetail", "请先安装 Windows 桌面版 Spotify", "請先安裝 Windows 桌面版 Spotify", "Install Spotify for Windows first");
        Add("status.spotify.missingDownloadDetail", "未找到 Spotify，已打开官方桌面版 .exe 安装包下载", "找不到 Spotify，已開啟官方桌面版 .exe 安裝包下載", "Spotify was not found. The official desktop .exe installer download was opened.");
        Add("status.spotify.searchingDetail", "正在遍历所有硬盘查找 Spotify.exe", "正在遍歷所有硬碟尋找 Spotify.exe", "Scanning all drives for Spotify.exe");
        Add("step.spotify.search", "正在遍历所有硬盘查找 Spotify…", "正在遍歷所有硬碟尋找 Spotify…", "Scanning all drives for Spotify…");
        Add("status.spicetify", "Spicetify 运行环境", "Spicetify 執行環境", "Spicetify runtime");
        Add("status.spicetify.ok", "已就绪", "已就緒", "Ready");
        Add("status.spicetify.missing", "未安装", "未安裝", "Not installed");
        Add("status.spicetify.okDetail", "运行环境已准备完成", "執行環境已準備完成", "Runtime environment is ready");
        Add("status.spicetify.missingDetail", "安装时会自动部署", "安裝時會自動部署", "Configured automatically during install");
        Add("status.extension", "循环锁定插件", "重複播放鎖定外掛", "Repeat lock extension");
        Add("status.extension.ok", "已安装", "已安裝", "Installed");
        Add("status.extension.missing", "未安装", "未安裝", "Not installed");
        Add("status.extension.current", "语言 {0} · 控制栏菜单{1} · 前置图标{2} · 原生右键菜单{3}", "語言 {0} · 控制列選單{1} · 前置圖示{2} · 原生右鍵選單{3}", "Language {0} · Playback bar menu {1} · Leading icons {2} · Native context menu {3}");
        Add("status.extension.missingDetail", "安装后会出现在 Spotify 菜单中", "安裝後會出現在 Spotify 選單中", "Appears in Spotify menus after install");
        Add("status.config", "当前设置", "目前設定", "Current settings");
        Add("status.config.summary", "控制栏菜单{0} · 前置图标{1} · 原生右键菜单{2}", "控制列選單{0} · 前置圖示{1} · 原生右鍵選單{2}", "Playback bar menu {0} · Leading icons {1} · Native context menu {2}");
        Add("status.config.pending", "已安装版本与当前设置不一致，请应用设置", "已安裝版本與目前設定不一致，請套用設定", "Installed copy differs from current settings — apply settings");
        Add("status.config.synced", "与已安装版本一致", "與已安裝版本一致", "Matches the installed copy");
        Add("status.config.notInstalled", "将在安装时生效", "將在安裝時生效", "Applies when installed");
        Add("state.on", "已启用", "已啟用", "on");
        Add("state.off", "已关闭", "已關閉", "off");
        Add("state.onSentence", "已启用", "已啟用", "enabled");
        Add("state.offSentence", "已关闭", "已關閉", "disabled");
        Add("state.unknown", "未设置", "未設定", "unset");

        Add("action.title.install", "一键安装", "一鍵安裝", "One-click install");
        Add("action.title.apply", "应用设置", "套用設定", "Apply settings");
        Add("action.desc.install", "自动安装 Spicetify、写入插件脚本并注入 Spotify，全程无需手动操作。", "自動安裝 Spicetify、寫入外掛指令碼並注入 Spotify，全程無需手動操作。", "Automatically installs Spicetify, writes the extension script and injects it into Spotify.");
        Add("action.desc.apply", "使用当前语言、控制栏菜单、前置图标与原生右键菜单设置重新写入插件并应用到 Spotify。", "使用目前語言、控制列選單、前置圖示與原生右鍵選單設定重新寫入外掛並套用到 Spotify。", "Rewrites the extension with your current language, playback bar menu, leading icon and native context menu settings, then applies it to Spotify.");
        Add("action.uninstall", "一键卸载", "一鍵卸載", "One-click uninstall");
        Add("action.uninstallDesc", "完整卸载：还原 Spotify 客户端，并移除 Spicetify 与循环锁定插件。", "完整卸載：還原 Spotify 用戶端，並移除 Spicetify 與重複播放鎖定外掛。", "Full uninstall: restores the Spotify client and removes Spicetify and the repeat lock extension.");
        Add("action.refresh", "刷新状态", "重新整理狀態", "Refresh");
        Add("action.working", "正在处理…", "正在處理…", "Working…");
        Add("action.busyHint", "请稍候，正在更新 Spotify 与 Spicetify。", "請稍候，正在更新 Spotify 與 Spicetify。", "Please wait while Spotify and Spicetify are being updated.");
        Add("log.title", "操作日志", "操作記錄", "Activity log");

        Add("step.precheck", "正在检查运行环境…", "正在檢查執行環境…", "Checking environment…");
        Add("step.closing", "正在关闭 Spotify…", "正在關閉 Spotify…", "Closing Spotify…");
        Add("step.spicetify.check", "正在检查 Spicetify…", "正在檢查 Spicetify…", "Checking Spicetify…");
        Add("step.spicetify.bundled", "正在解压离线内嵌的 Spicetify 组件…", "正在解壓縮離線內嵌的 Spicetify 元件…", "Extracting bundled Spicetify…");
        Add("step.spicetify.download", "正在从 GitHub 官方仓库下载 Spicetify…", "正在從 GitHub 官方儲存庫下載 Spicetify…", "Downloading Spicetify from the official GitHub repository…");
        Add("step.backup", "正在初始化 Spotify 原始备份…", "正在初始化 Spotify 原始備份…", "Creating the original Spotify backup…");
        Add("step.write", "正在写入插件脚本…", "正在寫入外掛指令碼…", "Writing the extension script…");
        Add("step.config", "正在注册扩展配置…", "正在註冊擴充功能設定…", "Registering the extension…");
        Add("step.apply", "正在应用到 Spotify…", "正在套用到 Spotify…", "Applying to Spotify…");
        Add("step.verify", "正在验证注入结果…", "正在驗證注入結果…", "Verifying the injection…");
        Add("step.start", "正在启动 Spotify…", "正在啟動 Spotify…", "Starting Spotify…");
        Add("done.install", "安装完成，Spotify 已重新启动。", "安裝完成，Spotify 已重新啟動。", "Installation complete. Spotify has been restarted.");
        Add("done.uninstall", "卸载完成，Spotify 已还原并重新启动。", "卸載完成，Spotify 已還原並重新啟動。", "Uninstall complete. Spotify has been restored and restarted.");
        Add("unstep.closing", "正在关闭 Spotify…", "正在關閉 Spotify…", "Closing Spotify…");
        Add("unstep.restore", "正在还原 Spotify 客户端…", "正在還原 Spotify 用戶端…", "Restoring Spotify…");
        Add("unstep.cleanup", "正在清理 Spicetify 与插件文件…", "正在清理 Spicetify 與外掛檔案…", "Removing Spicetify and extension files…");
        Add("unstep.start", "正在启动 Spotify…", "正在啟動 Spotify…", "Starting Spotify…");

        Add("error.title", "操作失败", "操作失敗", "Operation failed");
        Add("error.generic", "发生未知错误，请查看下方日志。", "發生未知錯誤，請查看下方記錄。", "An unexpected error occurred. Check the log below.");
        Add("error.spotify_missing", "未检测到 Windows 桌面版 Spotify，请先安装并登录一次。", "未偵測到 Windows 桌面版 Spotify，請先安裝並登入一次。", "Spotify for Windows was not found. Install it and sign in once first.");
        Add("error.spotify_missing_download", "未找到 Windows 桌面版 Spotify，已打开官方 .exe 安装包下载，安装后请点击重新检查。", "找不到 Windows 桌面版 Spotify，已開啟官方 .exe 安裝包下載，安裝後請點擊重新檢查。", "Spotify for Windows was not found. The official .exe installer download was opened; install it, then check again.");
        Add("error.spicetify_download", "下载或解压 Spicetify 失败，请检查网络后重试；离线完整版不会触发下载。", "下載或解壓縮 Spicetify 失敗，請檢查網路後重試；離線完整版不會觸發下載。", "Failed to download or extract Spicetify. Check your connection and try again; Offline Full never downloads.");
        Add("error.offline_bundle", "离线完整版缺少内嵌 Spicetify 组件，请重新下载离线完整版。", "離線完整版缺少內嵌 Spicetify 元件，請重新下載離線完整版。", "The Offline Full edition is missing its bundled Spicetify package. Download it again.");
        Add("error.backup", "创建 Spotify 备份失败，请确认 Spotify 已关闭后重试。", "建立 Spotify 備份失敗，請確認 Spotify 已關閉後重試。", "Failed to create the Spotify backup. Close Spotify and try again.");
        Add("error.extension", "写入插件脚本失败，请确认磁盘可写后重试。", "寫入外掛指令碼失敗，請確認磁碟可寫入後重試。", "Failed to write the extension script. Check that the disk is writable.");
        Add("error.config", "注册 Spicetify 扩展配置失败。", "註冊 Spicetify 擴充功能設定失敗。", "Failed to register the Spicetify extension configuration.");
        Add("error.apply", "应用插件到 Spotify 失败，请确认 Spotify 已关闭后重试。", "將外掛套用到 Spotify 失敗，請確認 Spotify 已關閉後重試。", "Failed to apply the extension to Spotify. Close Spotify and try again.");
        Add("error.inject", "未检测到 Spotify 中的插件文件，应用可能未完成。", "未偵測到 Spotify 中的外掛檔案，套用可能未完成。", "The injected extension file was not found in Spotify.");

        Add("features.title", "功能设置", "功能設定", "Feature settings");
        Add("features.subtitle", "配置 Spotify 内的插件语言、底部控制栏二级菜单、菜单前置图标、Spotify 原生右键菜单与循环锁定行为。开启前置图标后可自定义菜单文本与图标，还能保存多套配置。所有更改都会即时保存。", "設定 Spotify 內的外掛語言、底部控制列二級選單、選單前置圖示、Spotify 原生右鍵選單與重複播放鎖定行為。開啟前置圖示後可自訂選單文字與圖示，還能儲存多套設定。所有變更都會即時儲存。", "Configure the extension language, playback bar secondary menu, leading icons, Spotify native context menu and repeat lock behavior. When leading icons are enabled, you can customize menu text and icons and save multiple presets. Everything saves instantly.");
        Add("features.language.title", "插件语言", "外掛語言", "Extension language");
        Add("features.language.desc", "同时控制本软件界面与 Spotify 内菜单的语言，切换后界面即时更新。", "同時控制本軟體介面與 Spotify 內選單的語言，切換後介面即時更新。", "Controls both the app interface and Spotify menus. The interface updates instantly.");
        Add("features.control.title", "底部控制栏二级菜单", "底部播放控制列二級選單", "Playback bar secondary menu");
        Add("features.control.desc", "在底部播放控制栏的循环按钮上右键打开二级菜单。选项不带“锁定”字样，保留展开箭头和勾选标记，并可自定义是否显示前置图标，风格与 Spotify 原生菜单一致。", "在底部播放控制列的循環按鈕上按右鍵開啟二級選單。選項不帶「鎖定」字樣，保留展開箭頭和勾選標記，並可自訂是否顯示前置圖示，風格與 Spotify 原生選單一致。", "Right-click the repeat button in the playback bar to open a secondary menu. Options omit “Lock” wording and keep the chevron and check mark, with an optional leading icon toggle in Spotify’s native style.");
        Add("features.controlIcons.title", "控制栏菜单前置图标", "控制列選單前置圖示", "Playback bar menu leading icons");
        Add("features.controlIcons.desc", "为底部控制栏二级菜单显示前置图标；开启后会在下方显示自定义二级菜单，可修改所有扩展菜单项的前置图标与文本。关闭时保持无图标的简洁原生风格。", "為底部播放控制列二級選單顯示前置圖示；開啟後會在下方顯示自訂二級選單，可修改所有外掛選單項目的前置圖示與文字。關閉時保持無圖示的簡潔原生風格。", "Show leading icons in the playback bar secondary menu. When enabled, the custom secondary-menu panel appears below so you can edit the icon and text of every extension menu item. Turn off for the clean icon-free native look.");
        Add("features.custom.control.title", "自定义底部控制栏二级菜单", "自訂底部控制列二級選單", "Customize playback bar submenu");
        Add("features.custom.control.desc", "自定义底部控制栏二级菜单的前置图标与文本，并在右侧实时预览。文本可自由输入，图标仅限 Spotify 内置图标。", "自訂底部控制列二級選單的前置圖示與文字，並在右側即時預覽。文字可自由輸入，圖示僅限 Spotify 內建圖示。", "Customize the leading icons and text of the playback bar submenu with a live preview. Enter any text you like; icons are limited to built-in Spotify icons.");
        Add("features.custom.native.title", "自定义原生右键菜单", "自訂原生右鍵選單", "Customize native context menu");
        Add("features.custom.native.desc", "自定义原生右键菜单的前置图标与文本，并在右侧实时预览。文本可自由输入，图标仅限 Spotify 内置图标。", "自訂原生右鍵選單的前置圖示與文字，並在右側即時預覽。文字可自由輸入，圖示僅限 Spotify 內建圖示。", "Customize the leading icons and text of the native context menu with a live preview. Enter any text you like; icons are limited to built-in Spotify icons.");
        Add("features.configPage.title", "配置", "配置", "Profiles");
        Add("features.configPage.subtitle", "保存多套自定义参数配置，随时切换或一键还原。每个功能的参数可在「功能」页对应选项下方展开编辑。", "儲存多套自訂參數設定，隨時切換或一鍵還原。每個功能的參數可在「功能」頁對應選項下方展開編輯。", "Save multiple custom parameter profiles and switch or reset anytime. Expand a feature's options on the Features page to edit its parameters.");
        Add("features.custom.profile.nameLabel", "配置名称", "設定名稱", "Configuration name");
        Add("features.custom.title", "自定义二级菜单", "自訂二級選單", "Customize secondary menus");
        Add("features.custom.desc", "自定义所有扩展菜单项的前置图标与文本，并在右侧实时预览。文本可自由输入，图标仅限 Spotify 内置图标。", "自訂所有外掛選單項目的前置圖示與文字，並在右側即時預覽。文字可自由輸入，圖示僅限 Spotify 內建圖示。", "Customize leading icons and text for every extension menu item with a live preview. Enter any text you like; icons are limited to built-in Spotify icons.");
        Add("features.custom.tab.control", "底部控制栏", "底部控制列", "Playback bar");
        Add("features.custom.tab.native", "原生右键菜单", "原生右鍵選單", "Native menu");
        Add("features.custom.row.title", "主菜单标题", "主選單標題", "Menu title");
        Add("features.custom.row.one", "单曲循环项", "單曲循環項", "Repeat one item");
        Add("features.custom.row.context", "列表重复播放项", "列表重複播放項", "Repeat list item");
        Add("features.custom.preview.title", "实时预览", "即時預覽", "Live preview");
        Add("features.custom.profiles.title", "配置列表", "設定清單", "Configuration list");
        Add("features.custom.profiles.desc", "保存多套自定义配置，点击即可切换；一键还原会恢复默认文本与图标，支持导入与导出配置列表。", "儲存多套自訂設定，點擊即可切換；一鍵還原會恢復預設文字與圖示，支援匯入與匯出設定清單。", "Save multiple custom configurations and click to switch. Reset restores the default text and icons. Import and export are supported.");
        Add("features.custom.profiles.default", "默认配置", "預設設定", "Default configuration");
        Add("features.custom.profiles.builtin", "内置", "內建", "Built-in");
        Add("features.custom.profiles.custom", "自定义", "自訂", "Custom");
        Add("features.custom.profile.placeholder", "配置名称（可留空）", "設定名稱（可留空）", "Configuration name (optional)");
        Add("features.custom.expand", "展开自定义 ▾", "展開自訂 ▾", "Expand ▾");
        Add("features.custom.collapse", "收起自定义 ▴", "收起自訂 ▴", "Collapse ▴");
        Add("features.custom.save", "保存配置", "儲存設定", "Save");
        Add("features.custom.delete", "删除", "刪除", "Delete");
        Add("features.custom.reset", "一键还原", "一鍵還原", "Reset");
        Add("features.custom.import", "导入", "匯入", "Import");
        Add("features.custom.export", "导出", "匯出", "Export");
        Add("features.custom.import.dialogTitle", "选择要导入的配置文件", "選擇要匯入的設定檔", "Choose a configuration file to import");
        Add("features.custom.export.dialogTitle", "导出配置列表", "匯出設定清單", "Export configuration list");
        Add("features.custom.fileFilter", "SpotifyRepeatLock 配置文件 (*.json)|*.json|所有文件 (*.*)|*.*", "SpotifyRepeatLock 設定檔 (*.json)|*.json|所有檔案 (*.*)|*.*", "SpotifyRepeatLock configuration (*.json)|*.json|All files (*.*)|*.*");
        Add("features.custom.importedName", "导入的配置", "匯入的設定", "Imported configuration");
        Add("features.custom.import.success", "导入成功：新增 {0} 套配置，覆盖 {1} 套配置。", "匯入成功：新增 {0} 套設定，覆蓋 {1} 套設定。", "Imported successfully: {0} new and {1} updated profiles.");
        Add("features.custom.import.invalid", "导入失败：文件不是有效的 SpotifyRepeatLock 配置。", "匯入失敗：檔案不是有效的 SpotifyRepeatLock 設定。", "Import failed: this is not a valid SpotifyRepeatLock configuration file.");
        Add("features.custom.import.tooLarge", "导入失败：配置文件过大。", "匯入失敗：設定檔過大。", "Import failed: the configuration file is too large.");
        Add("features.custom.import.failed", "导入失败：{0}", "匯入失敗：{0}", "Import failed: {0}");
        Add("features.custom.export.success", "已导出配置到 {0}。", "已將設定匯出至 {0}。", "Exported configurations to {0}.");
        Add("features.custom.export.failed", "导出失败：{0}", "匯出失敗：{0}", "Export failed: {0}");
        Add("features.custom.defaultName", "自定义配置 {0}", "自訂設定 {0}", "Custom configuration {0}");
        Add("features.custom.picker.title", "选择 Spotify 内置图标", "選擇 Spotify 內建圖示", "Choose a built-in Spotify icon");
        Add("icon.repeat", "循环", "重複播放", "Repeat");
        Add("icon.repeatOnce", "单曲循环", "單曲循環", "Repeat one");
        Add("icon.locked", "锁定", "鎖定", "Lock");
        Add("icon.shuffle", "随机播放", "隨機播放", "Shuffle");
        Add("icon.play", "播放", "播放", "Play");
        Add("icon.pause", "暂停", "暫停", "Pause");
        Add("icon.skipForward", "下一首", "下一首", "Next");
        Add("icon.skipBack", "上一首", "上一首", "Previous");
        Add("icon.heart", "喜欢", "喜歡", "Like");
        Add("icon.heartActive", "已喜欢", "已喜歡", "Liked");
        Add("icon.queue", "播放队列", "播放佇列", "Queue");
        Add("icon.lyrics", "歌词", "歌詞", "Lyrics");
        Add("icon.search", "搜索", "搜尋", "Search");
        Add("icon.library", "音乐库", "音樂庫", "Library");
        Add("icon.playlist", "播放列表", "播放清單", "Playlist");
        Add("icon.radio", "电台", "電台", "Radio");
        Add("icon.download", "下载", "下載", "Download");
        Add("icon.downloaded", "已下载", "已下載", "Downloaded");
        Add("icon.volume", "音量", "音量", "Volume");
        Add("icon.follow", "关注", "追蹤", "Follow");
        Add("icon.create", "添加", "新增", "Add");
        Add("icon.edit", "编辑", "編輯", "Edit");
        Add("icon.more", "更多", "更多", "More");
        Add("icon.check", "勾选", "勾選", "Check");
        Add("features.native.title", "Spotify 原生右键菜单", "Spotify 原生右鍵選單", "Spotify native context menu");
        Add("features.native.desc", "在歌曲、歌单、专辑或任意列表上点击右键，打开“播放方式锁定”二级菜单，随时开启或关闭两种锁定。可按需启用或关闭。", "在歌曲、播放清單、專輯或任意清單上按右鍵，開啟「播放方式鎖定」二級選單，隨時開啟或關閉兩種鎖定。可依需求啟用或關閉。", "Right-click any track, playlist, album or list to open the Playback mode lock submenu and switch either lock on or off. Can be enabled or disabled as needed.");
        Add("features.lockOne.title", "锁定单曲循环", "鎖定單首重複播放", "Lock repeat one");
        Add("features.lockOne.desc", "开启后始终保持单曲循环，与锁定循环播放互斥。默认开启。", "開啟後始終保持單首重複播放，與鎖定重複播放互斥。預設開啟。", "Always keeps repeat one active; exclusive with the other lock. Enabled by default.");
        Add("features.lockContext.title", "锁定循环播放", "鎖定重複播放", "Lock repeat");
        Add("features.lockContext.desc", "开启后始终保持列表循环，与锁定单曲循环互斥。可按需开启。", "開啟後始終保持重複播放，與鎖定單首重複播放互斥。可依需求開啟。", "Always keeps repeat list active; exclusive with the other lock. Optional.");
        Add("features.applyHint.notInstalled", "更改已保存，将在首次安装时写入 Spotify。", "更改已儲存，將在首次安裝時寫入 Spotify。", "Changes are saved and will be written to Spotify when you install.");
        Add("features.applyHint.synced", "当前设置已与 Spotify 中安装的插件同步。", "目前設定已與 Spotify 中安裝的外掛同步。", "Current settings match the installed extension.");
        Add("features.applyHint.pending", "设置已修改但尚未写入 Spotify。", "設定已修改但尚未寫入 Spotify。", "Settings changed but not yet applied to Spotify.");
        Add("features.applyNow", "立即应用", "立即套用", "Apply now");

        Add("about.title", "关于", "關於", "About");
        Add("about.subtitle", "现代化、本地运行、无数据上传的 Spotify 循环模式锁定工具。", "現代化、本地執行、無資料上傳的 Spotify 重複播放模式鎖定工具。", "A modern, local-first Spotify repeat mode lock utility with no data collection.");
        Add("about.desc", "SpotifyRepeatLock 把循环模式锁定插件、Spicetify 部署与三语配置整合到一个简洁的桌面软件中。在 Spotify 原生右键菜单或底部控制栏循环按钮的右键菜单中，通过「播放方式锁定」即可选择单曲循环或列表循环。", "SpotifyRepeatLock 把重複播放模式鎖定外掛、Spicetify 部署與三語設定整合到一個簡潔的桌面軟體中。在 Spotify 原生右鍵選單或底部控制列循環按鈕的右鍵選單中，透過「播放方式鎖定」即可選擇單曲循環或列表重複播放。", "SpotifyRepeatLock brings the repeat lock extension, Spicetify setup and trilingual configuration into one clean desktop app. Use the Playback mode lock menu in Spotify’s native context menu or by right-clicking the playback bar repeat button to choose Repeat one or Repeat list.");
        Add("about.repo", "GitHub 仓库", "GitHub 儲存庫", "GitHub repository");
        Add("about.releases", "下载与更新日志", "下載與更新記錄", "Downloads & changelog");
        Add("about.version", "版本", "版本", "Version");
        Add("about.edition", "版本类型", "版本類型", "Edition");
        Add("about.checkUpdate", "检查更新", "檢查更新", "Check for updates");
        Add("about.checkingUpdate", "正在检查更新…", "正在檢查更新…", "Checking for updates…");
        Add("about.update.checking", "正在检查最新版本…", "正在檢查最新版本…", "Checking the latest version…");
        Add("about.update.latest", "当前已是最新版本 {0}。", "目前已是最新版本 {0}。", "You are on the latest version {0}.");
        Add("about.update.available", "发现新版本 {0}，正在为你打开最新发布页面…", "發現新版本 {0}，正在為你開啟最新發布頁面…", "New version {0} is available. Opening the latest release page…");
        Add("about.update.error", "检查更新失败，请检查网络连接后重试。", "檢查更新失敗，請檢查網路連線後重試。", "Could not check for updates. Check your connection and try again.");
        Add("about.network.title", "网络与隐私", "網路與隱私", "Network & privacy");
        Add("about.network.lite", "简洁版仅在本机缺少 Spicetify 时，从 Spicetify 官方 GitHub 仓库下载运行环境；「检查更新」仅在你点击时访问 GitHub API。软件本身不上传任何数据，也不包含遥测。", "簡潔版僅在本機缺少 Spicetify 時，從 Spicetify 官方 GitHub 儲存庫下載執行環境；「檢查更新」僅在你點擊時存取 GitHub API。軟體本身不上傳任何資料，也不包含遙測。", "The Lite edition only downloads Spicetify from its official GitHub repository when it is missing locally. Check for updates contacts the GitHub API only when you click it. The app uploads no data and contains no telemetry.");
        Add("about.network.full", "离线完整版已内嵌完整的 Spicetify 2.46.7 安装包，安装与卸载过程完全不联网；「检查更新」仅在你点击时访问 GitHub API。软件本身不上传任何数据，也不包含遥测。", "離線完整版已內嵌完整的 Spicetify 2.46.7 安裝包，安裝與卸載過程完全不聯網；「檢查更新」僅在你點擊時存取 GitHub API。軟體本身不上傳任何資料，也不包含遙測。", "The Offline Full edition embeds the complete Spicetify 2.46.7 package, so installation and uninstallation require no internet at all. Check for updates contacts the GitHub API only when you click it. The app uploads no data and contains no telemetry.");
        Add("about.third.title", "第三方声明", "第三方聲明", "Third-party notice");
        Add("about.third.desc", "Spicetify 是社区开源工具，并非 Spotify 官方产品；修改 Spotify 客户端可能违反其服务条款，使用风险自负。卸载功能会通过 Spicetify 还原客户端文件。Spotify 是 Spotify AB 的商标，本项目与其无任何关联。", "Spicetify 是社群開源工具，並非 Spotify 官方產品；修改 Spotify 用戶端可能違反其服務條款，使用風險自負。卸載功能會透過 Spicetify 還原用戶端檔案。Spotify 是 Spotify AB 的商標，本專案與其無任何關聯。", "Spicetify is a community open-source tool and is not an official Spotify product. Modifying the Spotify client may violate its Terms of Service; use at your own risk. Uninstall restores client files through Spicetify. Spotify is a trademark of Spotify AB, and this project is not affiliated with Spotify.");
        Add("about.license", "基于 MIT 许可证开源", "以 MIT 授權條款開源", "Open source under the MIT License");
        Add("about.edition.lite.desc", "小巧单文件，缺少 Spicetify 时自动从官方 GitHub 仓库下载。", "輕巧單一檔案，缺少 Spicetify 時自動從官方 GitHub 儲存庫下載。", "Compact single file. Fetches Spicetify from the official GitHub repository when missing.");
        Add("about.edition.full.desc", "内嵌完整 Spicetify 安装包，不联网也能完成安装。", "內嵌完整 Spicetify 安裝包，不聯網也能完成安裝。", "Embeds the full Spicetify package so installation works completely offline.");

        Add("nav.about.home", "关于软件", "關於軟體", "About the app");
        Add("nav.about.theme", "主题", "主題", "Theme");
        Add("nav.about.color", "颜色", "顏色", "Colors");
        Add("nav.about.animation", "动画", "動畫", "Animations");

        Add("theme.title", "主题", "主題", "Theme");
        Add("theme.subtitle", "主题是软件的整体颜色。可在浅色、深色与跟随系统之间切换，或选择整套主题色彩、在下方单独自定义主题颜色；也可开启窗口边缘圆角并调整圆润度。强调色请在「颜色」页单独设置。", "主題是軟體的整體顏色。可在淺色、深色與跟隨系統之間切換，或選擇整套主題色彩、在下方單獨自訂主題顏色；也可開啟視窗邊緣圓角並調整圓潤度。強調色請在「顏色」頁單獨設定。", "Theme means the overall color of the app. Switch between Light, Dark and System, or choose a full theme color and customize your own theme color below. You can also enable window edge rounding and tune it. Accent colors are configured separately on the Colors page.");
        Add("theme.mode.title", "标准主题", "標準主題", "Standard theme");
        Add("theme.mode.desc", "选择深色、浅色，或让界面跟随 Windows 系统外观自动切换；套用自定义主题色时会自动取消这里的选项。", "選擇深色、淺色，或讓介面跟隨 Windows 系統外觀自動切換；套用自訂主題色時會自動取消這裡的選項。", "Choose dark, light, or let the app follow your Windows appearance. Applying a custom theme color clears these options automatically.");
        Add("theme.mode.dark", "深色", "深色", "Dark");
        Add("theme.mode.darkDesc", "经典墨黑底色与鲜明强调色", "經典墨黑底色與鮮明強調色", "Classic ink-black base with vivid accents");
        Add("theme.mode.light", "浅色", "淺色", "Light");
        Add("theme.mode.lightDesc", "清爽明亮的日间界面", "清爽明亮的日間介面", "Clean and bright daytime interface");
        Add("theme.mode.system", "跟随系统", "跟隨系統", "System");
        Add("theme.mode.systemDesc", "随 Windows 外观设置自动切换", "隨 Windows 外觀設定自動切換", "Follows your Windows appearance setting");
        Add("theme.preset.title", "精选主题色彩", "精選主題色彩", "Curated theme colors");
        Add("theme.preset.desc", "点选喜爱的整体界面颜色，背景、卡片、边框与侧边栏会一起变化；选择后会自动切换为自定义主题并取消浅色／深色。", "點選喜愛的整體介面顏色，背景、卡片、邊框與側邊欄會一起變化；選擇後會自動切換為自訂主題並取消淺色／深色。", "Pick an overall interface color and the background, cards, borders and sidebar shift together. Choosing one switches to a custom theme and clears Light and Dark.");
        Add("theme.preview.title", "效果预览", "效果預覽", "Live preview");
        Add("theme.preview.desc", "以下控件会实时反映当前主题、主题色与强调色。", "以下控制項會即時反映目前主題、主題色與強調色。", "These controls reflect the current theme, theme color and accent color in real time.");
        Add("theme.preview.sample", "一键锁定", "一鍵鎖定", "Lock now");
        Add("theme.preview.tag", "SpotifyRepeatLock", "SpotifyRepeatLock", "SpotifyRepeatLock");
        Add("theme.mode.customShort", "自定义主题", "自訂主題", "Custom");
        Add("theme.color.midnight", "午夜蓝", "午夜藍", "Midnight");
        Add("theme.color.forest", "森林绿", "森林綠", "Forest");
        Add("theme.color.plum", "紫晶", "紫晶", "Plum");
        Add("theme.color.ember", "焦糖橙", "焦糖橙", "Ember");
        Add("theme.color.rose", "樱花粉", "櫻花粉", "Blossom");
        Add("theme.color.sand", "暖沙金", "暖沙金", "Sand");
        Add("theme.custom.title", "自定义主题颜色", "自訂主題顏色", "Custom theme color");
        Add("theme.custom.desc", "主题颜色在这里单独设置，与「颜色」页的强调色互不影响。开启总开关后展开二级菜单，即可使用调色轮盘或自定义调色盘；套用后会自动关闭标准主题，关闭本开关则恢复标准主题。", "主題顏色在這裡單獨設定，與「顏色」頁的強調色互不影響。開啟總開關後展開二級選單，即可使用調色輪盤或自訂調色盤；套用後會自動關閉標準主題，關閉本開關則恢復標準主題。", "Theme color is configured separately here and does not affect the accent color on the Colors page. Turn on the master switch and open the secondary menu to use the color wheel or custom palette; applying a color turns off the standard theme, and turning the switch off restores it.");
        Add("theme.custom.statusCustom", "当前主题色 {0}", "目前主題色 {0}", "Active theme color {0}");
        Add("theme.custom.statusStandard", "自定义主题已关闭，当前使用标准主题；开启上方总开关即可展开自定义。", "自訂主題已關閉，目前使用標準主題；開啟上方總開關即可展開自訂。", "Custom theme is off and the standard theme is active. Turn on the master switch above to customize.");
        Add("theme.custom.paletteTitle", "主题色预设色板", "主題色預設色板", "Theme color palette");
        Add("theme.custom.paletteDesc", "点击任意色块立即套用为主题色。", "點擊任意色塊立即套用為主題色。", "Click any swatch to apply it as the theme color.");
        Add("theme.custom.savedTitle", "已保存的主题颜色", "已儲存的主題顏色", "Saved theme colors");
        Add("theme.custom.savedEmpty", "还没有保存的主题色。在上面选好颜色后点击「保存颜色」即可收藏。", "還沒有儲存的主題色。在上面選好顏色後點擊「儲存顏色」即可收藏。", "No saved theme colors yet. Pick a color above and click Save color.");
        Add("theme.icon.title", "应用图标", "應用圖示", "App icon");
        Add("theme.icon.desc", "采用 Spotify 原生圆形标志，完全对齐官方桌面图标的比例与倾角，并在右上角叠加小型单曲循环徽标；去除白边、杂色与光晕，以清晰矢量绘制。开启总开关后展开二级菜单，可选择跟随主题色、跟随强调色、经典绿色或自定义颜色，标题栏、侧边栏、关于页与任务栏同步更新；启动画面仅居中显示无徽标、无外框的原生 Spotify 图标。", "採用 Spotify 原生圓形標誌，完全對齊官方桌面圖示的比例與傾角，並在右上角疊加小型單曲循環徽標；去除白邊、雜色與光暈，以清晰向量繪製。開啟總開關後展開二級選單，可選擇跟隨主題色、跟隨強調色、經典綠色或自訂顏色，標題列、側邊欄、關於頁與工作列同步更新；啟動畫面僅居中顯示無徽標、無外框的原生 Spotify 圖示。", "Uses the native Spotify circular mark matched exactly to the official desktop icon's proportions and angle, with a small repeat-one badge at the top-right, rendered as crisp vector art with no white edges, stray colors, or halos. Turn on the master switch and open the secondary menu to follow the theme color, accent color, classic green, or a custom color; the title bar, sidebar, About page, and taskbar update together, while the splash screen shows only the clean, centered native Spotify mark with no badge or outer frame.");
        Add("theme.icon.theme", "跟随主题色", "跟隨主題色", "Follow theme");
        Add("theme.icon.accent", "跟随强调色", "跟隨強調色", "Follow accent");
        Add("theme.icon.brand", "经典绿色", "經典綠色", "Classic green");
        Add("theme.icon.custom", "自定义颜色", "自訂顏色", "Custom color");
        Add("theme.icon.customApplied", "已套用自定义图标颜色 {0}。", "已套用自訂圖示顏色 {0}。", "Custom icon color {0} applied.");
        Add("theme.scale.title", "界面缩放", "介面縮放", "Interface scale");
        Add("theme.scale.desc", "开启总开关并展开二级菜单后，可在 50%、75%、85%、95%、100% 五档之间切换；仅缩放软件内容，窗口本身尺寸保持不变，关闭总开关则恢复 100%，设置自动保存。", "開啟總開關並展開二級選單後，可在 50%、75%、85%、95%、100% 五檔之間切換；僅縮放軟體內容，視窗本身尺寸保持不變，關閉總開關則恢復 100%，設定自動儲存。", "Turn on the master switch and open the secondary menu to pick from 50%, 75%, 85%, 95% or 100%. Only the app content scales while the window itself keeps its size; turning the switch off restores 100%. The setting is saved automatically.");
        Add("theme.corner.title", "边角圆润度", "邊角圓潤度", "Corner roundness");
        Add("theme.corner.desc", "调整软件窗口外边缘的圆角，外缘不额外显示描边。开启窗口边缘圆角后，可在下方二级菜单中进一步选择是否让卡片圆角同步启用。", "調整軟體視窗邊緣的圓角，外緣不額外顯示描邊。開啟視窗邊緣圓角後，可在下方二級選單中進一步選擇是否讓卡片圓角同步啟用。", "Adjust the outer edge corners of the app window without an extra outline around the edge. Once window edge rounding is on, open the secondary menu below to optionally enable card rounding too.");
        Add("theme.corner.sharp", "利落", "俐落", "Sharp");
        Add("theme.corner.round", "圆润", "圓潤", "Round");
        Add("theme.corner.menuTitle", "卡片圆角", "卡片圓角", "Card corners");
        Add("theme.corner.cardTitle", "启用卡片圆角", "啟用卡片圓角", "Enable card rounding");
        Add("theme.corner.cardDesc", "开启后卡片、按钮、输入框与侧边栏会跟随窗口边角圆润度一起变化；关闭窗口边缘圆角时会自动停用。", "開啟後卡片、按鈕、輸入框與側邊欄會跟隨視窗邊角圓潤度一起變化；關閉視窗邊緣圓角時會自動停用。", "When enabled, cards, buttons, inputs and the sidebar follow the window roundness. Turning off window edge rounding disables this automatically.");
        Add("theme.corner.preview", "窗口圆角预览", "視窗圓角預覽", "Window corner preview");
        Add("theme.corner.previewHint", "窗口外边缘圆角会即时生效；开启卡片圆角后，内部控件也会同步变化。", "視窗邊緣圓角會即時生效；開啟卡片圓角後，內部控制項也會同步變化。", "Window edge rounding applies instantly; with card rounding on, inner controls follow too.");
        Add("theme.corner.previewButton", "示例按钮", "範例按鈕", "Sample button");

        Add("color.title", "颜色自定义", "顏色自訂", "Custom colors");
        Add("color.subtitle", "单独自定义界面强调色，与「主题」页的主题颜色分开设置。开启总开关并展开二级菜单后，可从预设色板选择，或使用调色轮盘、自定义调色盘与十六进制颜色；关闭总开关则恢复默认强调色。", "單獨自訂介面強調色，與「主題」頁的主題顏色分開設定。開啟總開關並展開二級選單後，可從預設色板選擇，或使用調色輪盤、自訂調色盤與十六進位顏色；關閉總開關則恢復預設強調色。", "Customize the interface accent color separately from the theme color on the Theme page. Turn on the master switch and open the secondary menu to pick from the palette or use the color wheel, custom palette and hex values; turning it off restores the default accent.");
        Add("color.current", "当前强调色", "目前強調色", "Current accent color");
        Add("color.palette.title", "预设色板", "預設色板", "Preset palette");
        Add("color.palette.desc", "点击任意色块立即应用。", "點擊任意色塊立即套用。", "Click any swatch to apply it instantly.");
        Add("color.custom.title", "自定义颜色", "自訂顏色", "Custom color");
        Add("color.custom.desc", "输入 6 位十六进制颜色值，例如 #3B82F6，然后点击应用或在输入框中按回车。", "輸入 6 位十六進位顏色值，例如 #3B82F6，然後點擊套用或在輸入框中按 Enter。", "Enter a 6-digit hex color such as #3B82F6, then click Apply or press Enter.");
        Add("color.placeholder", "输入 #RRGGBB", "輸入 #RRGGBB", "Enter #RRGGBB");
        Add("color.apply", "应用颜色", "套用顏色", "Apply color");
        Add("color.reset", "恢复默认", "恢復預設", "Reset to default");
        Add("color.invalid", "颜色格式无效，请输入类似 #1ED760 的 6 位十六进制颜色。", "顏色格式無效，請輸入類似 #1ED760 的 6 位十六進位顏色。", "Invalid color. Enter a 6-digit hex value such as #1ED760.");
        Add("color.applied", "已应用颜色 {0}。", "已套用顏色 {0}。", "Applied color {0}.");
        Add("color.resetDone", "已恢复默认强调色 {0}。", "已恢復預設強調色 {0}。", "Restored the default accent color {0}.");
        Add("color.followPreset", "已应用主题配色「{0}」。", "已套用主題配色「{0}」。", "Applied theme color “{0}”.");
        Add("color.customName", "自定义颜色", "自訂顏色", "Custom color");

        Add("accent.green", "经典绿", "經典綠", "Classic Green");
        Add("accent.teal", "青碧", "青碧", "Teal");
        Add("accent.sky", "天空蓝", "天空藍", "Sky");
        Add("accent.blue", "海洋蓝", "海洋藍", "Ocean Blue");
        Add("accent.indigo", "靛蓝", "靛藍", "Indigo");
        Add("accent.violet", "紫罗兰", "紫羅蘭", "Violet");
        Add("accent.magenta", "洋红", "洋紅", "Magenta");
        Add("accent.pink", "樱花粉", "櫻花粉", "Pink");
        Add("accent.rose", "玫瑰红", "玫瑰紅", "Rose");
        Add("accent.red", "绯红", "緋紅", "Red");
        Add("accent.orange", "落日橙", "落日橙", "Sunset Orange");
        Add("accent.amber", "琥珀金", "琥珀金", "Amber");
        Add("accent.yellow", "柠檬黄", "檸檬黃", "Lemon");
        Add("accent.lime", "青柠", "青檸", "Lime");
        Add("accent.slate", "石墨灰", "石墨灰", "Graphite");

        Add("anim.title", "动画效果", "動畫效果", "Animations");
        Add("anim.subtitle", "控制界面的过渡与动效。关闭后页面与折叠面板将立即切换，不再播放过渡动画。", "控制介面的過渡與動效。關閉後頁面與折疊面板將立即切換，不再播放過渡動畫。", "Control interface transitions and motion. When turned off, pages and collapsible panels switch instantly without transition animations.");
        Add("anim.toggle.title", "启用动画效果", "啟用動畫效果", "Enable animations");
        Add("anim.toggle.desc", "关闭后页面与折叠面板立即切换，不再播放过渡动画；开启总开关后可展开二级菜单，调整速度与页面切换效果。", "關閉後頁面與折疊面板立即切換，不再播放過渡動畫；開啟總開關後可展開二級選單，調整速度與頁面切換效果。", "When off, pages and collapsible panels switch instantly with no transition animations. Turn the master switch on to open the secondary menu and adjust speed and page transitions.");
        Add("anim.speed.title", "动画速度", "動畫速度", "Animation speed");
        Add("anim.speed.desc", "调整页面切换等过渡效果的持续时间。", "調整頁面切換等過渡效果的持續時間。", "Adjust how long page transitions and other motion effects last.");
        Add("anim.speed.slow", "慢", "慢", "Slow");
        Add("anim.speed.normal", "标准", "標準", "Standard");
        Add("anim.speed.fast", "快", "快", "Fast");
        Add("anim.transition.title", "页面切换效果", "頁面切換效果", "Page transition");
        Add("anim.transition.desc", "选择切换侧边栏页面时的入场动画。", "選擇切換側邊欄頁面時的入場動畫。", "Choose the entrance animation when switching sidebar pages.");
        Add("anim.transition.slide", "滑动", "滑動", "Slide");
        Add("anim.transition.fade", "淡入", "淡入", "Fade");
        Add("anim.transition.zoom", "缩放", "縮放", "Zoom");
        Add("anim.transition.none", "无", "無", "None");
        Add("anim.startup.title", "启动动画", "啟動動畫", "Startup animation");
        Add("anim.startup.desc", "启动软件时播放约 2 秒的开场动画，居中显示图标与名称，点击或按任意键可跳过。", "啟動軟體時播放約 2 秒的開場動畫，居中顯示圖示與名稱，點擊或按任意鍵可跳過。", "Plays a roughly 2-second intro with the mark and name centered on launch. Click or press any key to skip.");

        Add("color.wheel.title", "调色轮盘", "調色輪盤", "Color wheel");
        Add("color.wheel.desc", "拖动圆盘选择色相与饱和度，再用明度滑块调整明暗。", "拖動圓盤選擇色相與飽和度，再用明度滑桿調整明暗。", "Drag the wheel to pick hue and saturation, then adjust brightness with the slider.");
        Add("color.wheel.brightness", "明度", "明度", "Brightness");
        Add("color.wheel.hint", "选好颜色后点击下方「应用颜色」应用到界面，或点击「保存颜色」存入已保存色板。", "選好顏色後點擊下方「套用顏色」套用到介面，或點擊「儲存顏色」存入已儲存色板。", "Pick a color, then click Apply color below to use it, or Save color to keep it in your saved palette.");
        Add("color.picker.title", "取色方式", "取色方式", "Picker style");
        Add("color.picker.wheel", "轮盘", "輪盤", "Wheel");
        Add("color.picker.classic", "自定义调色盘", "自訂調色盤", "Custom palette");
        Add("color.classic.title", "自定义调色盘", "自訂調色盤", "Custom palette");
        Add("color.classic.desc", "拖动色谱方块选择色调与饱和度，再用右侧竖条调整明度；也可以直接输入 HSV 或 RGB 数值。", "拖動色譜方塊選擇色調與飽和度，再用右側豎條調整明度；也可以直接輸入 HSV 或 RGB 數值。", "Drag the spectrum square to pick hue and saturation, then use the bar on the right for brightness; you can also type HSV or RGB values directly.");
        Add("color.classic.hue", "色调", "色調", "Hue");
        Add("color.classic.sat", "饱和度", "飽和度", "Sat");
        Add("color.classic.val", "明度", "明度", "Val");
        Add("color.classic.red", "红", "紅", "R");
        Add("color.classic.green", "绿", "綠", "G");
        Add("color.classic.blue", "蓝", "藍", "B");
        Add("color.classic.preview", "当前选择", "目前選擇", "Current pick");
        Add("color.classic.add", "添加到已保存颜色", "加入已儲存顏色", "Add to saved colors");
        Add("color.saved.title", "已保存的颜色", "已儲存的顏色", "Saved colors");
        Add("color.saved.desc", "点击色块立即应用；右键色块可将其移除。", "點擊色塊立即套用；右鍵色塊可將其移除。", "Click a swatch to apply it; right-click a swatch to remove it.");
        Add("color.saved.empty", "还没有保存的颜色。在「自定义颜色」中选好颜色后点击「保存颜色」即可收藏。", "還沒有儲存的顏色。在「自訂顏色」中選好顏色後點擊「儲存顏色」即可收藏。", "No saved colors yet. Pick a color under Custom color and click Save color.");
        Add("color.save", "保存颜色", "儲存顏色", "Save color");
        Add("color.savedDone", "已保存颜色 {0}。", "已儲存顏色 {0}。", "Saved color {0}.");
        Add("color.savedExists", "该颜色已在已保存列表中。", "該顏色已在已儲存列表中。", "This color is already saved.");
        Add("color.savedRemoved", "已移除颜色 {0}。", "已移除顏色 {0}。", "Removed color {0}.");
        Add("color.savedMax", "最多保存 24 个颜色，请先右键移除部分颜色。", "最多儲存 24 個顏色，請先右鍵移除部分顏色。", "You can save up to 24 colors. Remove one first.");
        Add("color.target.label", "自定义目标", "自訂目標", "Editing");
        Add("color.target.accent", "强调色", "強調色", "Accent");
        Add("color.target.theme", "主题色", "主題色", "Theme");
        Add("color.subtitle.theme", "自定义软件整体主题色：背景、卡片、边框与侧边栏会一起变化；套用后会切换为自定义主题并自动取消浅色、深色与跟随系统。", "自訂軟體整體主題色：背景、卡片、邊框與側邊欄會一起變化；套用後會切換為自訂主題並自動取消淺色、深色與跟隨系統。", "Customize the overall theme color. Background, cards, borders and the sidebar change together, and applying it switches to a custom theme, clearing Light, Dark and System.");
        Add("color.current.theme", "当前主题色", "目前主題色", "Current theme color");
        Add("color.palette.desc.theme", "点击任意色块立即套用为主题色。", "點擊任意色塊立即套用為主題色。", "Click any swatch to apply it as the theme color.");
        Add("color.custom.title.theme", "自定义主题色", "自訂主題色", "Custom theme color");
        Add("color.custom.desc.theme", "输入 6 位十六进制颜色值，例如 #1E3A8A，然后点击套用或在输入框中按回车；套用后会自动取消标准主题。", "輸入 6 位十六進位顏色值，例如 #1E3A8A，然後點擊套用或在輸入框中按 Enter；套用後會自動取消標準主題。", "Enter a 6-digit hex color such as #1E3A8A, then click Apply or press Enter. Applying it clears the standard theme.");
        Add("color.theme.customName", "自定义主题色", "自訂主題色", "Custom theme color");
        Add("color.theme.applied", "已套用主题色 {0}，并已自动取消浅色／深色标准主题。", "已套用主題色 {0}，並已自動取消淺色／深色標準主題。", "Applied theme color {0} and cleared the standard theme.");
        Add("color.theme.resetDone", "已恢复默认主题色 {0}。", "已恢復預設主題色 {0}。", "Restored the default theme color {0}.");
        Add("color.saved.title.theme", "已保存的主题颜色", "已儲存的主題顏色", "Saved theme colors");
        Add("color.saved.desc.theme", "点击色块立即套用为主题色；右键色块可将其移除。", "點擊色塊立即套用為主題色；右鍵色塊可將其移除。", "Click a swatch to apply it as the theme color; right-click to remove it.");
        Add("color.saved.empty.theme", "还没有保存的主题色。选好颜色后点击「保存颜色」即可收藏。", "還沒有儲存的主題色。選好顏色後點擊「儲存顏色」即可收藏。", "No saved theme colors yet. Pick a color and click Save color.");
    }

    private static void Add(string key, string szh, string tzh, string en)
    {
        Szh[key] = szh;
        Tzh[key] = tzh;
        En[key] = en;
    }

    public static string T(string key)
    {
        Dictionary<string, string> map = Current == "TZH" ? Tzh : Current == "EN" ? En : Szh;
        if (map.TryGetValue(key, out var value)) return value;
        if (En.TryGetValue(key, out var fallback)) return fallback;
        return key;
    }

    public static string F(string key, params object[] args)
    {
        return string.Format(T(key), args);
    }

    public static string LanguageDisplay(string code)
    {
        return code == "TZH" ? "TZH 繁體中文" : code == "EN" ? "EN English" : "SZH 简体中文";
    }
}