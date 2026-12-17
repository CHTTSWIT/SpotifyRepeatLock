using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using SpotifyRepeatLock.Services;
using WpfPath = System.Windows.Shapes.Path;

namespace SpotifyRepeatLock;

public partial class MainWindow : Window
{
    private sealed class MenuEditorGroup
    {
        public string Mode { get; init; } = "";
        public string[] Keys { get; init; } = Array.Empty<string>();
        public Border Panel { get; init; } = null!;
        public Button ExpandButton { get; init; } = null!;
        public StackPanel Body { get; init; } = null!;
        public TextBox[] TextBoxes { get; init; } = Array.Empty<TextBox>();
        public Button[] IconButtons { get; init; } = Array.Empty<Button>();
        public WpfPath[] IconPaths { get; init; } = Array.Empty<WpfPath>();
        public TextBlock[] IconLabels { get; init; } = Array.Empty<TextBlock>();
        public TextBlock[] RowLabels { get; init; } = Array.Empty<TextBlock>();
        public WpfPath[] PreviewIcons { get; init; } = Array.Empty<WpfPath>();
        public TextBlock[] PreviewTexts { get; init; } = Array.Empty<TextBlock>();
        public TextBlock PreviewTargetText { get; init; } = null!;
        public bool Expanded { get; set; }
    }

    private const string AppVersion = "v2.2.2";
    private static readonly string[] MenuControlKeys = { "controlTitle", "controlOne", "controlContext" };
    private static readonly string[] MenuNativeKeys = { "nativeTitle", "nativeOne", "nativeContext" };
    private readonly AppSettings _settings;
    private readonly DispatcherTimer _busyTimer;
    private readonly SolidColorBrush _greenBrush = new(Color.FromRgb(30, 215, 96));
    private readonly SolidColorBrush _blueBrush = new(Color.FromRgb(143, 215, 255));
    private readonly SolidColorBrush _amberBrush = new(Color.FromRgb(255, 184, 107));
    private readonly SolidColorBrush _mutedBrush = new(Color.FromRgb(78, 90, 104));
    private readonly SolidColorBrush _errorBrush = new(Color.FromRgb(255, 123, 123));
    private readonly SolidColorBrush _secondaryBrush = new(Color.FromRgb(154, 166, 178));
    private readonly MenuEditorGroup _controlEditor = null!;
    private readonly MenuEditorGroup _nativeEditor = null!;
    private readonly MenuEditorGroup[] _menuEditors = null!;
    private StatusInfo _status = new();
    private string _selectedOnboardLang = "";
    private bool _menuUiReady;
    private bool _suppressMenuEvents;
    private int _iconPickerGroup;
    private int _iconPickerRow;
    private bool _suppressEvents;
    private bool _busy;
    private bool _checkingUpdate;
    private bool _spotifySearching;
    private bool _spotifyDownloadOpened;
    private Task<string?>? _spotifySearchTask;
    private double _busyX = -180;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    private static bool OfflineEdition
    {
        get
        {
#if OFFLINE_EDITION
            return true;
#else
            return false;
#endif
        }
    }

    public MainWindow()
    {
        InitializeComponent();
        _controlEditor = new MenuEditorGroup
        {
            Mode = "control",
            Keys = MenuControlKeys,
            Panel = ControlCustomPanel,
            ExpandButton = ControlCustomExpandButton,
            Body = ControlCustomBody,
            TextBoxes = new[] { ControlTextTitle, ControlTextOne, ControlTextContext },
            IconButtons = new[] { ControlIconButtonTitle, ControlIconButtonOne, ControlIconButtonContext },
            IconPaths = new[] { ControlIconPathTitle, ControlIconPathOne, ControlIconPathContext },
            IconLabels = new[] { ControlIconLabelTitle, ControlIconLabelOne, ControlIconLabelContext },
            RowLabels = new[] { ControlRowTitleLabel, ControlRowOneLabel, ControlRowContextLabel },
            PreviewIcons = new[] { ControlPreviewRootIcon, ControlPreviewOneIcon, ControlPreviewContextIcon },
            PreviewTexts = new[] { ControlPreviewRootText, ControlPreviewOneText, ControlPreviewContextText },
            PreviewTargetText = ControlPreviewTargetText
        };
        _nativeEditor = new MenuEditorGroup
        {
            Mode = "native",
            Keys = MenuNativeKeys,
            Panel = NativeCustomPanel,
            ExpandButton = NativeCustomExpandButton,
            Body = NativeCustomBody,
            TextBoxes = new[] { NativeTextTitle, NativeTextOne, NativeTextContext },
            IconButtons = new[] { NativeIconButtonTitle, NativeIconButtonOne, NativeIconButtonContext },
            IconPaths = new[] { NativeIconPathTitle, NativeIconPathOne, NativeIconPathContext },
            IconLabels = new[] { NativeIconLabelTitle, NativeIconLabelOne, NativeIconLabelContext },
            RowLabels = new[] { NativeRowTitleLabel, NativeRowOneLabel, NativeRowContextLabel },
            PreviewIcons = new[] { NativePreviewRootIcon, NativePreviewOneIcon, NativePreviewContextIcon },
            PreviewTexts = new[] { NativePreviewRootText, NativePreviewOneText, NativePreviewContextText },
            PreviewTargetText = NativePreviewTargetText
        };
        _menuEditors = new[] { _controlEditor, _nativeEditor };
        _menuUiReady = true;
        _settings = SettingsStore.Load();
        SpotifyLocator.ApplyCached(_settings.SpotifyPath);
        L.Current = string.IsNullOrEmpty(_settings.Language) ? "SZH" : _settings.Language;
        _busyTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _busyTimer.Tick += BusyTimer_Tick;
        SourceInitialized += (_, _) => ApplyWindowTheme();
        Loaded += (_, _) => InitializeView();
    }

    private void ApplyWindowTheme()
    {
        try
        {
            IntPtr handle = new WindowInteropHelper(this).Handle;
            int dark = 1;
            DwmSetWindowAttribute(handle, 20, ref dark, sizeof(int));
            int corner = 2;
            DwmSetWindowAttribute(handle, 33, ref corner, sizeof(int));
        }
        catch
        {
        }
    }

    private void InitializeView()
    {
        if (string.IsNullOrEmpty(_settings.Language))
        {
            L.Current = "SZH";
            ShowOnboarding();
            ApplyLanguage();
            return;
        }
        L.Current = _settings.Language;
        ShowShell();
        ApplyLanguage();
        Navigate("overview");
        RefreshStatus();
        if (!_status.SpotifyInstalled) _ = EnsureSpotifyFoundAsync(true);
    }

    private void ShowOnboarding()
    {
        OnboardingGrid.Visibility = Visibility.Visible;
        ShellGrid.Visibility = Visibility.Collapsed;
        _selectedOnboardLang = "";
        _suppressEvents = true;
        OnboardSzh.IsChecked = false;
        OnboardTzh.IsChecked = false;
        OnboardEn.IsChecked = false;
        _suppressEvents = false;
        OnboardContinueButton.IsEnabled = false;
    }

    private void ShowShell()
    {
        OnboardingGrid.Visibility = Visibility.Collapsed;
        ShellGrid.Visibility = Visibility.Visible;
    }

    private void ApplyLanguage()
    {
        L.Current = string.IsNullOrEmpty(_settings.Language) ? "SZH" : _settings.Language;
        string editionKey = OfflineEdition ? "edition.full" : "edition.lite";
        string editionShortKey = OfflineEdition ? "edition.full.short" : "edition.lite.short";

        TitleEditionText.Text = L.T(editionKey);
        OnboardBadge.Text = L.T("onboard.badge");
        OnboardTitle.Text = L.T("onboard.title");
        OnboardSubtitle.Text = L.T("onboard.subtitle");
        OnboardContinueButton.Content = L.T("onboard.continue");
        OnboardFootnote.Text = L.T("onboard.footnote");

        BrandTagline.Text = L.T("brand.tagline");
        NavOverviewText.Text = L.T("nav.overview");
        NavFeaturesText.Text = L.T("nav.features");
        NavConfigText.Text = L.T("nav.config");
        NavAboutText.Text = L.T("nav.about");
        SidebarEditionText.Text = L.T(editionKey);
        SidebarEditionDesc.Text = L.T(editionShortKey);
        SidebarVersionText.Text = "SpotifyRepeatLock " + AppVersion;
        SidebarGithubButton.Content = L.T("about.repo") + " ↗";

        OverviewTitle.Text = L.T("overview.title");
        OverviewSubtitle.Text = L.T("overview.subtitle");
        SpotifyLabel.Text = L.T("status.spotify");
        SpicetifyLabel.Text = L.T("status.spicetify");
        ExtensionLabel.Text = L.T("status.extension");
        ConfigLabel.Text = L.T("status.config");
        RefreshButton.Content = L.T("action.refresh");
        UninstallButton.Content = L.T("action.uninstall");
        UninstallDesc.Text = L.T("action.uninstallDesc");
        LogTitle.Text = L.T("log.title");

        FeaturesTitle.Text = L.T("features.title");
        FeaturesSubtitle.Text = L.T("features.subtitle");
        FeaturesLanguageTitle.Text = L.T("features.language.title");
        FeaturesLanguageDesc.Text = L.T("features.language.desc");
        FeaturesControlTitle.Text = L.T("features.control.title");
        FeaturesControlDesc.Text = L.T("features.control.desc");
        FeaturesControlIconsTitle.Text = L.T("features.controlIcons.title");
        FeaturesControlIconsDesc.Text = L.T("features.controlIcons.desc");
        ControlCustomTitle.Text = L.T("features.custom.control.title");
        ControlCustomDesc.Text = L.T("features.custom.control.desc");
        ControlPreviewTitle.Text = L.T("features.custom.preview.title");
        NativeCustomTitle.Text = L.T("features.custom.native.title");
        NativeCustomDesc.Text = L.T("features.custom.native.desc");
        NativePreviewTitle.Text = L.T("features.custom.preview.title");
        ConfigTitle.Text = L.T("features.configPage.title");
        ConfigSubtitle.Text = L.T("features.configPage.subtitle");
        MenuProfilesTitle.Text = L.T("features.custom.profiles.title");
        MenuProfilesDesc.Text = L.T("features.custom.profiles.desc");
        MenuProfileNameLabel.Text = L.T("features.custom.profile.nameLabel");
        MenuResetButton.Content = L.T("features.custom.reset");
        MenuImportButton.Content = L.T("features.custom.import");
        MenuExportButton.Content = L.T("features.custom.export");
        MenuTransferStatus.Visibility = Visibility.Collapsed;
        MenuSaveProfileButton.Content = L.T("features.custom.save");
        MenuDeleteProfileButton.Content = L.T("features.custom.delete");
        MenuProfileNameHint.Text = L.T("features.custom.profile.placeholder");
        IconPickerTitle.Text = L.T("features.custom.picker.title");
        FeaturesNativeTitle.Text = L.T("features.native.title");
        FeaturesNativeDesc.Text = L.T("features.native.desc");
        LockOneTitle.Text = L.T("features.lockOne.title");
        LockOneDesc.Text = L.T("features.lockOne.desc");
        LockContextTitle.Text = L.T("features.lockContext.title");
        LockContextDesc.Text = L.T("features.lockContext.desc");
        ApplyNowButton.Content = L.T("features.applyNow");

        AboutTitle.Text = L.T("about.title");
        AboutSubtitle.Text = L.T("about.subtitle");
        AboutAppDesc.Text = L.T("about.desc");
        AboutVersionValue.Text = AppVersion;
        AboutEditionValue.Text = L.T(editionKey);
        AboutRepoButton.Content = L.T("about.repo");
        AboutReleasesButton.Content = L.T("about.releases");
        AboutCheckUpdateButton.Content = L.T(_checkingUpdate ? "about.checkingUpdate" : "about.checkUpdate");
        if (!_checkingUpdate) AboutUpdateStatusText.Visibility = Visibility.Collapsed;
        AboutNetworkTitle.Text = L.T("about.network.title");
        AboutNetworkText.Text = L.T(OfflineEdition ? "about.network.full" : "about.network.lite");
        AboutEditionCardTitle.Text = L.T(editionKey);
        AboutEditionCardText.Text = L.T(OfflineEdition ? "about.edition.full.desc" : "about.edition.lite.desc");
        AboutThirdTitle.Text = L.T("about.third.title");
        AboutThirdText.Text = L.T("about.third.desc");
        AboutLicenseText.Text = "MIT License · SpotifyRepeatLock " + AppVersion;

        _suppressEvents = true;
        SegSzh.IsChecked = _settings.Language == "SZH";
        SegTzh.IsChecked = _settings.Language == "TZH";
        SegEn.IsChecked = _settings.Language == "EN";
        ControlToggle.IsChecked = _settings.EnableControlMenu;
        ControlIconsToggle.IsChecked = _settings.EnableControlIcons;
        NativeToggle.IsChecked = _settings.EnableNativeMenu;
        _suppressEvents = false;
        ControlToggleState.Text = L.T(_settings.EnableControlMenu ? "state.onSentence" : "state.offSentence");
        ControlIconsToggleState.Text = L.T(_settings.EnableControlIcons ? "state.onSentence" : "state.offSentence");
        NativeToggleState.Text = L.T(_settings.EnableNativeMenu ? "state.onSentence" : "state.offSentence");
        UpdateActionTexts();
        SyncMenuCustomPanel();
    }

    private void RefreshStatus()
    {
        _status = InstallerService.GetStatus();
        string lang = InstallerService.NormalizeLanguage(_settings.Language);

        if (_status.SpotifyInstalled)
        {
            SpotifyStatus.Text = L.T("status.spotify.ok");
            bool customPath = !string.Equals(Path.GetFullPath(Paths.SpotifyExe), Path.GetFullPath(Paths.DefaultSpotifyExe), StringComparison.OrdinalIgnoreCase);
            SpotifyDetail.Text = L.T(customPath ? "status.spotify.foundDetail" : "status.spotify.okDetail");
            SpotifyDot.Fill = _greenBrush;
        }
        else if (_spotifySearching)
        {
            SpotifyStatus.Text = L.T("status.spotify.searching");
            SpotifyDetail.Text = L.T("status.spotify.searchingDetail");
            SpotifyDot.Fill = _amberBrush;
        }
        else
        {
            SpotifyStatus.Text = L.T("status.spotify.missing");
            SpotifyDetail.Text = L.T(_spotifyDownloadOpened ? "status.spotify.missingDownloadDetail" : "status.spotify.missingDetail");
            SpotifyDot.Fill = _errorBrush;
        }

        SpicetifyStatus.Text = L.T(_status.SpicetifyReady ? "status.spicetify.ok" : "status.spicetify.missing");
        SpicetifyDetail.Text = L.T(_status.SpicetifyReady ? "status.spicetify.okDetail" : "status.spicetify.missingDetail");
        SpicetifyDot.Fill = _status.SpicetifyReady ? _greenBrush : _amberBrush;

        ExtensionStatus.Text = L.T(_status.ExtensionInstalled ? "status.extension.ok" : "status.extension.missing");
        if (_status.ExtensionInstalled)
        {
            string installedLang = string.IsNullOrEmpty(_status.InstalledLanguage) ? lang : _status.InstalledLanguage;
            string control = L.T(_status.InstalledControlMenu == true ? "state.on" : _status.InstalledControlMenu == false ? "state.off" : "state.unknown");
            string icons = L.T(_status.InstalledControlIcons == true ? "state.on" : _status.InstalledControlIcons == false ? "state.off" : "state.unknown");
            string native = L.T(_status.InstalledNativeMenu == true ? "state.on" : _status.InstalledNativeMenu == false ? "state.off" : "state.unknown");
            ExtensionDetail.Text = L.F("status.extension.current", installedLang, control, icons, native);
            ExtensionDot.Fill = _greenBrush;
        }
        else
        {
            ExtensionDetail.Text = L.T("status.extension.missingDetail");
            ExtensionDot.Fill = _mutedBrush;
        }

        ConfigStatus.Text = L.LanguageDisplay(lang);
        string currentControl = L.T(_settings.EnableControlMenu ? "state.onSentence" : "state.offSentence");
        string currentIcons = L.T(_settings.EnableControlIcons ? "state.onSentence" : "state.offSentence");
        string currentNative = L.T(_settings.EnableNativeMenu ? "state.onSentence" : "state.offSentence");
        string configSuffix;
        string currentCustomHash = MenuCatalog.PayloadHash(_settings.MenuCustom, lang);
        bool pending = _status.ExtensionInstalled && (_status.InstalledLanguage != lang || _status.InstalledControlMenu != _settings.EnableControlMenu || _status.InstalledControlIcons != _settings.EnableControlIcons || _status.InstalledNativeMenu != _settings.EnableNativeMenu || !string.Equals(_status.InstalledCustomHash, currentCustomHash, StringComparison.OrdinalIgnoreCase));
        if (!_status.ExtensionInstalled)
        {
            configSuffix = L.T("status.config.notInstalled");
            ApplyHintText.Text = L.T("features.applyHint.notInstalled");
            ApplyNowButton.Visibility = Visibility.Collapsed;
        }
        else if (pending)
        {
            configSuffix = L.T("status.config.pending");
            ApplyHintText.Text = L.T("features.applyHint.pending");
            ApplyNowButton.Visibility = Visibility.Visible;
        }
        else
        {
            configSuffix = L.T("status.config.synced");
            ApplyHintText.Text = L.T("features.applyHint.synced");
            ApplyNowButton.Visibility = Visibility.Collapsed;
        }
        ConfigDetail.Text = L.F("status.config.summary", currentControl, currentIcons, currentNative) + " · " + configSuffix;
        ConfigDot.Fill = _blueBrush;

        UpdateActionTexts();
        UpdateControlsEnabled();
    }

    private void UpdateActionTexts()
    {
        bool installed = _status.ExtensionInstalled;
        ActionTitle.Text = L.T(installed ? "action.title.apply" : "action.title.install");
        ActionDesc.Text = L.T(installed ? "action.desc.apply" : "action.desc.install");
        InstallButton.Content = L.T(installed ? "action.title.apply" : "action.title.install");
        UninstallButton.Content = L.T("action.uninstall");
        ApplyNowButton.Content = L.T("features.applyNow");
    }

    private void UpdateControlsEnabled()
    {
        InstallButton.IsEnabled = !_busy;
        UninstallButton.IsEnabled = !_busy && _status.CanUninstall;
        RefreshButton.IsEnabled = !_busy;
        ApplyNowButton.IsEnabled = !_busy;
        SegSzh.IsEnabled = !_busy;
        SegTzh.IsEnabled = !_busy;
        SegEn.IsEnabled = !_busy;
        ControlToggle.IsEnabled = !_busy;
        ControlIconsToggle.IsEnabled = !_busy && _settings.EnableControlMenu;
        NativeToggle.IsEnabled = !_busy;
        ControlCustomPanel.IsEnabled = !_busy;
        NativeCustomPanel.IsEnabled = !_busy;
        ConfigPage.IsEnabled = !_busy;
        AboutCheckUpdateButton.IsEnabled = !_busy && !_checkingUpdate;
        UpdateProfileButtons();
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        if (busy)
        {
            OperationPanel.Visibility = Visibility.Visible;
            BusyTrack.Visibility = Visibility.Visible;
            OperationStatusText.Foreground = _secondaryBrush;
            OperationStatusText.Text = L.T("action.working");
            _busyX = -180;
            BusyTransform.X = _busyX;
            _busyTimer.Start();
        }
        else
        {
            _busyTimer.Stop();
            BusyTrack.Visibility = Visibility.Collapsed;
        }
        UpdateControlsEnabled();
    }

    private void BusyTimer_Tick(object? sender, EventArgs e)
    {
        if (!_busy) return;
        double width = BusyTrack.ActualWidth > 0 ? BusyTrack.ActualWidth : 620;
        _busyX += 9;
        if (_busyX > width) _busyX = -180;
        BusyTransform.X = _busyX;
    }

    private void Navigate(string page)
    {
        OverviewPage.Visibility = page == "overview" ? Visibility.Visible : Visibility.Collapsed;
        FeaturesPage.Visibility = page == "features" ? Visibility.Visible : Visibility.Collapsed;
        ConfigPage.Visibility = page == "config" ? Visibility.Visible : Visibility.Collapsed;
        AboutPage.Visibility = page == "about" ? Visibility.Visible : Visibility.Collapsed;
        _suppressEvents = true;
        NavOverview.IsChecked = page == "overview";
        NavFeatures.IsChecked = page == "features";
        NavConfig.IsChecked = page == "config";
        NavAbout.IsChecked = page == "about";
        _suppressEvents = false;
        PageScroll.ScrollToTop();
        if (page == "config") RebuildMenuProfileList();
        if (page == "overview") RefreshStatus();
    }

    private void OnboardLang_Checked(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents) return;
        if (sender is RadioButton button && button.Tag is string code)
        {
            _selectedOnboardLang = code;
            OnboardContinueButton.IsEnabled = true;
        }
    }

    private void OnboardContinue_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedOnboardLang != "SZH" && _selectedOnboardLang != "TZH" && _selectedOnboardLang != "EN") return;
        _settings.Language = _selectedOnboardLang;
        SettingsStore.Save(_settings);
        L.Current = _settings.Language;
        ShowShell();
        ApplyLanguage();
        Navigate("overview");
        RefreshStatus();
        if (!_status.SpotifyInstalled) _ = EnsureSpotifyFoundAsync(true);
    }

    private void Nav_Checked(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || OverviewPage == null) return;
        if (sender is RadioButton button && button.Tag is string page)
        {
            Navigate(page);
        }
    }

    private void FeatureLang_Checked(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _busy) return;
        if (sender is RadioButton button && button.Tag is string code)
        {
            if (code != "SZH" && code != "TZH" && code != "EN") return;
            if (_settings.Language == code) return;
            _settings.Language = code;
            SettingsStore.Save(_settings);
            L.Current = code;
            ApplyLanguage();
            RefreshStatus();
        }
    }

    private void ControlToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _busy) return;
        bool value = ControlToggle.IsChecked == true;
        if (_settings.EnableControlMenu == value) return;
        _settings.EnableControlMenu = value;
        SettingsStore.Save(_settings);
        ControlToggleState.Text = L.T(value ? "state.onSentence" : "state.offSentence");
        SyncMenuCustomPanel();
        RefreshStatus();
    }

    private void ControlIconsToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _busy) return;
        bool value = ControlIconsToggle.IsChecked == true;
        if (_settings.EnableControlIcons == value) return;
        _settings.EnableControlIcons = value;
        SettingsStore.Save(_settings);
        ControlIconsToggleState.Text = L.T(value ? "state.onSentence" : "state.offSentence");
        SyncMenuCustomPanel();
        RefreshStatus();
    }

    private void NativeToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _busy) return;
        bool value = NativeToggle.IsChecked == true;
        if (_settings.EnableNativeMenu == value) return;
        _settings.EnableNativeMenu = value;
        SettingsStore.Save(_settings);
        NativeToggleState.Text = L.T(value ? "state.onSentence" : "state.offSentence");
        SyncMenuCustomPanel();
        RefreshStatus();
    }

private void SyncMenuCustomPanel()
    {
        if (!_menuUiReady) return;
        bool showControl = _settings.EnableControlMenu && _settings.EnableControlIcons;
        if (!showControl) _controlEditor.Expanded = false;
        _controlEditor.Panel.Visibility = showControl ? Visibility.Visible : Visibility.Collapsed;
        UpdateMenuEditorExpansion(_controlEditor);
        if (showControl)
        {
            RefreshMenuEditor(_controlEditor);
            UpdateMenuPreview(_controlEditor);
        }
        bool showNative = _settings.EnableNativeMenu;
        if (!showNative) _nativeEditor.Expanded = false;
        _nativeEditor.Panel.Visibility = showNative ? Visibility.Visible : Visibility.Collapsed;
        UpdateMenuEditorExpansion(_nativeEditor);
        if (showNative)
        {
            RefreshMenuEditor(_nativeEditor);
            UpdateMenuPreview(_nativeEditor);
        }
        RebuildMenuProfileList();
    }

    private void UpdateMenuEditorExpansion(MenuEditorGroup group)
    {
        if (!_menuUiReady) return;
        group.Body.Visibility = group.Expanded ? Visibility.Visible : Visibility.Collapsed;
        group.ExpandButton.Content = L.T(group.Expanded ? "features.custom.collapse" : "features.custom.expand");
    }

    private void ToggleMenuEditor(MenuEditorGroup group)
    {
        if (_busy || !_menuUiReady) return;
        group.Expanded = !group.Expanded;
        UpdateMenuEditorExpansion(group);
        if (!group.Expanded) return;
        RefreshMenuEditor(group);
        UpdateMenuPreview(group);
    }

    private void ControlCustomExpandButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleMenuEditor(_controlEditor);
    }

    private void NativeCustomExpandButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleMenuEditor(_nativeEditor);
    }

    private void RefreshAllMenuEditors()
    {
        if (!_menuUiReady) return;
        foreach (var group in _menuEditors)
        {
            RefreshMenuEditor(group);
            UpdateMenuPreview(group);
        }
    }

    private void RefreshMenuEditor(MenuEditorGroup group)
    {
        if (!_menuUiReady) return;
        bool prev = _suppressMenuEvents;
        _suppressMenuEvents = true;
        for (int i = 0; i < group.Keys.Length; i++)
        {
            string key = group.Keys[i];
            group.RowLabels[i].Text = L.T(MenuCatalog.SlotUiKey(key));
            group.TextBoxes[i].Text = MenuCatalog.GetEffectiveText(_settings.MenuCustom, key, L.Current);
            UpdateMenuIconButton(group, i, MenuCatalog.GetEffectiveIcon(_settings.MenuCustom, key));
        }
        _suppressMenuEvents = prev;
    }

    private void UpdateMenuIconButton(MenuEditorGroup group, int index, string iconName)
    {
        group.IconPaths[index].Data = MenuCatalog.GetIconGeometry(iconName);
        group.IconLabels[index].Text = L.T(MenuCatalog.IconLabelKey(iconName));
        group.IconButtons[index].ToolTip = iconName;
    }

    private void UpdateMenuPreview(MenuEditorGroup group)
    {
        if (!_menuUiReady) return;
        var resolved = MenuCatalog.Resolve(_settings.MenuCustom, L.Current);
        string rootText;
        string oneText;
        string contextText;
        string rootIcon;
        string oneIcon;
        string contextIcon;
        if (group.Mode == "native")
        {
            rootText = resolved.NativeTitle;
            oneText = resolved.NativeOne;
            contextText = resolved.NativeContext;
            rootIcon = resolved.NativeTitleIcon;
            oneIcon = resolved.NativeOneIcon;
            contextIcon = resolved.NativeContextIcon;
        }
        else
        {
            rootText = resolved.ControlTitle;
            oneText = resolved.ControlOne;
            contextText = resolved.ControlContext;
            rootIcon = resolved.ControlTitleIcon;
            oneIcon = resolved.ControlOneIcon;
            contextIcon = resolved.ControlContextIcon;
        }
        group.PreviewTargetText.Text = L.T(group.Mode == "native" ? "features.custom.tab.native" : "features.custom.tab.control");
        group.PreviewTexts[0].Text = rootText;
        group.PreviewTexts[1].Text = oneText;
        group.PreviewTexts[2].Text = contextText;
        group.PreviewIcons[0].Data = MenuCatalog.GetIconGeometry(rootIcon);
        group.PreviewIcons[1].Data = MenuCatalog.GetIconGeometry(oneIcon);
        group.PreviewIcons[2].Data = MenuCatalog.GetIconGeometry(contextIcon);
    }

    private void RebuildMenuProfileList()
    {
        if (!_menuUiReady) return;
        bool prev = _suppressMenuEvents;
        _suppressMenuEvents = true;
        MenuProfileList.Items.Clear();
        MenuProfileList.Items.Add(CreateProfileListItem(L.T("features.custom.profiles.default"), L.T("features.custom.profiles.builtin"), null));
        int selectIndex = -1;
        for (int i = 0; i < _settings.MenuProfiles.Count; i++)
        {
            var profile = _settings.MenuProfiles[i];
            MenuProfileList.Items.Add(CreateProfileListItem(profile.Name, L.T("features.custom.profiles.custom"), profile));
            if (!string.IsNullOrEmpty(_settings.ActiveMenuProfile) && string.Equals(profile.Name, _settings.ActiveMenuProfile, StringComparison.Ordinal)) selectIndex = i + 1;
        }
        if (selectIndex < 0 && string.IsNullOrEmpty(_settings.ActiveMenuProfile) && !MenuCatalog.HasAnyOverrides(_settings.MenuCustom)) selectIndex = 0;
        MenuProfileList.SelectedIndex = selectIndex;
        _suppressMenuEvents = prev;
        UpdateProfileButtons();
    }

    private ListBoxItem CreateProfileListItem(string title, string tagText, MenuProfile? profile)
    {
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var name = new TextBlock
        {
            Text = title,
            Foreground = (Brush)FindResource("TextPrimaryBrush"),
            FontSize = 11.5,
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        var tag = new TextBlock
        {
            Text = tagText,
            Foreground = (Brush)FindResource("TextMutedBrush"),
            FontSize = 10,
            Margin = new Thickness(10, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetColumn(tag, 1);
        grid.Children.Add(name);
        grid.Children.Add(tag);
        var item = new ListBoxItem { Content = grid, Tag = profile };
        System.Windows.Automation.AutomationProperties.SetName(item, title);
        return item;
    }

    private void UpdateProfileButtons()
    {
        if (!_menuUiReady) return;
        bool isCustom = MenuProfileList.SelectedItem is ListBoxItem item && item.Tag is MenuProfile;
        MenuDeleteProfileButton.IsEnabled = !_busy && isCustom;
        MenuSaveProfileButton.IsEnabled = !_busy;
        MenuResetButton.IsEnabled = !_busy;
        MenuImportButton.IsEnabled = !_busy;
        MenuExportButton.IsEnabled = !_busy;
    }

    private void UpdateProfileNameHint()
    {
        if (MenuProfileNameHint == null) return;
        MenuProfileNameHint.Visibility = string.IsNullOrEmpty(MenuProfileNameBox.Text) ? Visibility.Visible : Visibility.Collapsed;
    }

    private void MarkMenuEdited()
    {
        _settings.ActiveMenuProfile = "";
        if (MenuProfileList.SelectedIndex != -1)
        {
            bool prev = _suppressMenuEvents;
            _suppressMenuEvents = true;
            MenuProfileList.SelectedIndex = -1;
            _suppressMenuEvents = prev;
        }
        SettingsStore.Save(_settings);
        UpdateProfileButtons();
        RefreshStatus();
    }

    private void MenuText_Changed(object sender, TextChangedEventArgs e)
    {
        if (_suppressMenuEvents || !_menuUiReady || !IsLoaded) return;
        if (sender is not TextBox box) return;
        foreach (var group in _menuEditors)
        {
            int index = Array.IndexOf(group.TextBoxes, box);
            if (index < 0) continue;
            string key = group.Keys[index];
            string value = box.Text ?? "";
            string stored = value == MenuCatalog.DefaultText(key, L.Current) ? "" : value;
            MenuCatalog.SetRawText(_settings.MenuCustom, key, stored);
            MarkMenuEdited();
            UpdateMenuPreview(group);
            return;
        }
    }

    private void MenuText_LostFocus(object sender, RoutedEventArgs e)
    {
        if (_suppressMenuEvents || !_menuUiReady || !IsLoaded) return;
        if (sender is not TextBox box) return;
        if (!string.IsNullOrWhiteSpace(box.Text)) return;
        foreach (var group in _menuEditors)
        {
            int index = Array.IndexOf(group.TextBoxes, box);
            if (index < 0) continue;
            string key = group.Keys[index];
            bool prev = _suppressMenuEvents;
            _suppressMenuEvents = true;
            box.Text = MenuCatalog.DefaultText(key, L.Current);
            _suppressMenuEvents = prev;
            MenuCatalog.SetRawText(_settings.MenuCustom, key, "");
            MarkMenuEdited();
            UpdateMenuPreview(group);
            return;
        }
    }

    private void MenuIconButton_Click(object sender, RoutedEventArgs e)
    {
        if (_busy || !_menuUiReady) return;
        if (sender is not Button button || button.Tag is not string tag || !int.TryParse(tag, out int row)) return;
        for (int g = 0; g < _menuEditors.Length; g++)
        {
            var group = _menuEditors[g];
            if (Array.IndexOf(group.IconButtons, button) < 0) continue;
            if (row < 0 || row >= group.Keys.Length) return;
            _iconPickerGroup = g;
            _iconPickerRow = row;
            string current = MenuCatalog.GetEffectiveIcon(_settings.MenuCustom, group.Keys[row]);
            BuildIconPicker(current);
            IconPickerPopup.PlacementTarget = button;
            IconPickerPopup.IsOpen = true;
            return;
        }
    }

    private void BuildIconPicker(string current)
    {
        IconPickerTitle.Text = L.T("features.custom.picker.title");
        IconPickerPanel.Children.Clear();
        foreach (var option in MenuCatalog.Icons)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            var icon = new WpfPath
            {
                Width = 16,
                Height = 16,
                Stretch = Stretch.Uniform,
                Fill = new SolidColorBrush(Color.FromRgb(244, 247, 250)),
                Data = MenuCatalog.GetIconGeometry(option.Name),
                VerticalAlignment = VerticalAlignment.Center
            };
            var labelText = L.T(option.LabelKey);
            var label = new TextBlock
            {
                Text = labelText,
                FontSize = 11.5,
                Foreground = (Brush)FindResource("TextPrimaryBrush"),
                Margin = new Thickness(8, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            row.Children.Add(icon);
            row.Children.Add(label);
            var button = new Button
            {
                Style = (Style)FindResource("IconPickerTile"),
                Content = row,
                Tag = option.Name,
                ToolTip = option.Name
            };
            System.Windows.Automation.AutomationProperties.SetName(button, labelText);
            if (option.Name == current)
            {
                button.Background = new SolidColorBrush(Color.FromRgb(22, 51, 34));
                button.BorderBrush = new SolidColorBrush(Color.FromRgb(30, 215, 96));
            }
            button.Click += IconPickerItem_Click;
            IconPickerPanel.Children.Add(button);
        }
    }

    private void IconPickerItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string iconName) return;
        IconPickerPopup.IsOpen = false;
        ApplyMenuIcon(iconName);
    }

    private void ApplyMenuIcon(string iconName)
    {
        if (_iconPickerGroup < 0 || _iconPickerGroup >= _menuEditors.Length) return;
        var group = _menuEditors[_iconPickerGroup];
        if (_iconPickerRow < 0 || _iconPickerRow >= group.Keys.Length) return;
        string key = group.Keys[_iconPickerRow];
        MenuCatalog.SetRawIcon(_settings.MenuCustom, key, iconName);
        MarkMenuEdited();
        UpdateMenuIconButton(group, _iconPickerRow, MenuCatalog.GetEffectiveIcon(_settings.MenuCustom, key));
        UpdateMenuPreview(group);
    }

    private void MenuProfileList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressMenuEvents || !_menuUiReady || !IsLoaded || _busy) return;
        if (MenuProfileList.SelectedItem is not ListBoxItem item) return;
        if (item.Tag is MenuProfile profile)
        {
            _settings.MenuCustom = profile.Config.Clone();
            _settings.ActiveMenuProfile = profile.Name;
            MenuProfileNameBox.Text = profile.Name;
        }
        else
        {
            _settings.MenuCustom = new MenuConfig();
            _settings.ActiveMenuProfile = "";
            MenuProfileNameBox.Text = "";
        }
        SettingsStore.Save(_settings);
        RefreshAllMenuEditors();
        UpdateProfileButtons();
        RefreshStatus();
    }

    private void MenuSaveProfileButton_Click(object sender, RoutedEventArgs e)
    {
        SaveMenuProfile();
    }

    private void SaveMenuProfile()
    {
        if (_busy || !_menuUiReady) return;
        string name = (MenuProfileNameBox.Text ?? "").Trim();
        if (string.IsNullOrEmpty(name))
        {
            int index = 1;
            while (_settings.MenuProfiles.Any(p => string.Equals(p.Name, L.F("features.custom.defaultName", index), StringComparison.OrdinalIgnoreCase))) index++;
            name = L.F("features.custom.defaultName", index);
        }
        var effective = MenuCatalog.Resolve(_settings.MenuCustom, L.Current);
        var existing = _settings.MenuProfiles.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            existing.Name = name;
            existing.Config = effective.Clone();
        }
        else
        {
            _settings.MenuProfiles.Add(new MenuProfile { Name = name, Config = effective.Clone() });
        }
        _settings.MenuCustom = effective.Clone();
        _settings.ActiveMenuProfile = name;
        MenuProfileNameBox.Text = name;
        SettingsStore.Save(_settings);
        RefreshAllMenuEditors();
        RebuildMenuProfileList();
        RefreshStatus();
    }

    private void MenuDeleteProfileButton_Click(object sender, RoutedEventArgs e)
    {
        if (_busy || !_menuUiReady) return;
        if (MenuProfileList.SelectedItem is not ListBoxItem item || item.Tag is not MenuProfile profile) return;
        _settings.MenuProfiles.RemoveAll(p => string.Equals(p.Name, profile.Name, StringComparison.OrdinalIgnoreCase));
        _settings.MenuCustom = new MenuConfig();
        _settings.ActiveMenuProfile = "";
        MenuProfileNameBox.Text = "";
        SettingsStore.Save(_settings);
        RefreshAllMenuEditors();
        RebuildMenuProfileList();
        RefreshStatus();
    }

    private void MenuResetButton_Click(object sender, RoutedEventArgs e)
    {
        if (_busy || !_menuUiReady) return;
        _settings.MenuCustom = new MenuConfig();
        _settings.ActiveMenuProfile = "";
        MenuProfileNameBox.Text = "";
        SettingsStore.Save(_settings);
        RefreshAllMenuEditors();
        RebuildMenuProfileList();
        RefreshStatus();
    }

    private void MenuImportButton_Click(object sender, RoutedEventArgs e)
    {
        if (_busy || !_menuUiReady) return;
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = L.T("features.custom.import.dialogTitle"),
            Filter = L.T("features.custom.fileFilter"),
            InitialDirectory = Paths.DownloadsDir,
            RestoreDirectory = true,
            CheckFileExists = true,
            Multiselect = false
        };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var info = new FileInfo(dialog.FileName);
            if (!info.Exists || info.Length > 1024 * 1024)
            {
                ShowMenuTransferStatus(L.T("features.custom.import.tooLarge"), true);
                return;
            }
            string json = File.ReadAllText(dialog.FileName, Encoding.UTF8);
            string fallback = L.T("features.custom.importedName");
            if (!MenuCatalog.TryParseProfilePackage(json, fallback, out var profiles, out var current))
            {
                ShowMenuTransferStatus(L.T("features.custom.import.invalid"), true);
                return;
            }
            if (profiles.Count == 0 && current != null)
            {
                profiles.Add(new MenuProfile { Name = fallback, Config = current.Clone() });
            }
            int added = 0;
            int updated = 0;
            bool activeImported = false;
            foreach (var profile in profiles)
            {
                string name = (profile.Name ?? "").Trim();
                if (string.IsNullOrEmpty(name)) name = fallback;
                var existing = _settings.MenuProfiles.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    bool wasActive = !string.IsNullOrEmpty(_settings.ActiveMenuProfile) && string.Equals(existing.Name, _settings.ActiveMenuProfile, StringComparison.OrdinalIgnoreCase);
                    existing.Name = name;
                    existing.Config = profile.Config.Clone();
                    updated++;
                    if (wasActive)
                    {
                        _settings.ActiveMenuProfile = name;
                        _settings.MenuCustom = existing.Config.Clone();
                        activeImported = true;
                    }
                }
                else
                {
                    _settings.MenuProfiles.Add(new MenuProfile { Name = name, Config = profile.Config.Clone() });
                    added++;
                }
            }
            SettingsStore.Save(_settings);
            if (activeImported) RefreshAllMenuEditors();
            RebuildMenuProfileList();
            RefreshStatus();
            ShowMenuTransferStatus(L.F("features.custom.import.success", added, updated), false);
        }
        catch (Exception ex)
        {
            ShowMenuTransferStatus(L.F("features.custom.import.failed", ex.Message), true);
        }
    }

    private void MenuExportButton_Click(object sender, RoutedEventArgs e)
    {
        if (_busy || !_menuUiReady) return;
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Title = L.T("features.custom.export.dialogTitle"),
            Filter = L.T("features.custom.fileFilter"),
            InitialDirectory = Paths.DownloadsDir,
            RestoreDirectory = true,
            FileName = $"SpotifyRepeatLock-Profiles-{DateTime.Now:yyyyMMdd-HHmm}.json",
            DefaultExt = ".json",
            AddExtension = true,
            OverwritePrompt = true
        };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            string json = MenuCatalog.ExportProfilePackage(_settings.MenuProfiles, _settings.MenuCustom, L.Current);
            File.WriteAllText(dialog.FileName, json, new UTF8Encoding(false));
            ShowMenuTransferStatus(L.F("features.custom.export.success", Path.GetFileName(dialog.FileName)), false);
        }
        catch (Exception ex)
        {
            ShowMenuTransferStatus(L.F("features.custom.export.failed", ex.Message), true);
        }
    }

    private void ShowMenuTransferStatus(string message, bool error)
    {
        MenuTransferStatus.Text = message;
        MenuTransferStatus.Foreground = error ? _errorBrush : _greenBrush;
        MenuTransferStatus.Visibility = Visibility.Visible;
    }

    private void MenuProfileNameBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateProfileNameHint();
    }

    private void MenuProfileNameBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            SaveMenuProfile();
        }
    }

    private Task<string?> EnsureSpotifyFoundAsync(bool openDownloadIfMissing)
    {
        if (SpotifyLocator.IsValidInstall(Paths.SpotifyExe))
        {
            _status = InstallerService.GetStatus();
            return Task.FromResult<string?>(Paths.SpotifyExe);
        }
        if (_spotifySearchTask != null && !_spotifySearchTask.IsCompleted) return _spotifySearchTask;
        _spotifySearchTask = RunSpotifySearchAsync(openDownloadIfMissing);
        return _spotifySearchTask;
    }

    private async Task<string?> RunSpotifySearchAsync(bool openDownloadIfMissing)
    {
        _spotifySearching = true;
        RefreshStatus();
        try
        {
            string? found = await SpotifyLocator.FindInstalledAsync();
            if (!string.IsNullOrEmpty(found))
            {
                Paths.SpotifyExe = found;
                _settings.SpotifyPath = found;
                SettingsStore.Save(_settings);
            }
            else if (openDownloadIfMissing)
            {
                OpenSpotifyInstallerDownload();
            }
            return found;
        }
        catch
        {
            if (openDownloadIfMissing) OpenSpotifyInstallerDownload();
            return null;
        }
        finally
        {
            _spotifySearching = false;
            RefreshStatus();
        }
    }

    private void OpenSpotifyInstallerDownload()
    {
        if (_spotifyDownloadOpened) return;
        _spotifyDownloadOpened = true;
        OpenUrl(SpotifyLocator.OfficialInstallerUrl);
    }

    private async void InstallButton_Click(object sender, RoutedEventArgs e)
    {
        if (_busy) return;
        if (!SpotifyLocator.IsValidInstall(Paths.SpotifyExe))
        {
            string? found;
            if (_spotifySearchTask != null && !_spotifySearchTask.IsCompleted)
            {
                found = await _spotifySearchTask;
            }
            else
            {
                found = SpotifyLocator.FindQuick();
                if (!string.IsNullOrEmpty(found))
                {
                    Paths.SpotifyExe = found;
                    _settings.SpotifyPath = found;
                    SettingsStore.Save(_settings);
                }
            }
            if (string.IsNullOrEmpty(found))
            {
                OpenSpotifyInstallerDownload();
                RefreshStatus();
                OperationPanel.Visibility = Visibility.Visible;
                OperationStatusText.Foreground = _errorBrush;
                OperationStatusText.Text = L.T("error.title") + " · " + L.T("error.spotify_missing_download");
                return;
            }
            RefreshStatus();
        }
        await RunOperationAsync(true);
    }

    private async void ApplyNowButton_Click(object sender, RoutedEventArgs e)
    {
        await RunOperationAsync(true);
    }

    private async void UninstallButton_Click(object sender, RoutedEventArgs e)
    {
        await RunOperationAsync(false);
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        if (_busy) return;
        RefreshStatus();
        if (!_status.SpotifyInstalled && !_spotifySearching)
        {
            await EnsureSpotifyFoundAsync(false);
        }
    }

    private async Task RunOperationAsync(bool install)
    {
        if (_busy) return;
        SetBusy(true);
        LogBox.Clear();
        OperationStatusText.Foreground = _secondaryBrush;
        OperationStatusText.Text = L.T("action.working");
        var progress = new Progress<ProgressUpdate>(update =>
        {
            if (!string.IsNullOrEmpty(update.StatusKey))
            {
                OperationStatusText.Text = L.T(update.StatusKey);
                if (update.StatusKey.StartsWith("done.", StringComparison.Ordinal))
                {
                    OperationStatusText.Foreground = _greenBrush;
                }
            }
            if (!string.IsNullOrEmpty(update.LogLine))
            {
                LogBox.AppendText(update.LogLine + Environment.NewLine);
                Dispatcher.BeginInvoke(new Action(() => LogBox.ScrollToEnd()), DispatcherPriority.Background);
            }
        });
        var snapshot = new AppSettings { Language = InstallerService.NormalizeLanguage(_settings.Language), EnableControlMenu = _settings.EnableControlMenu, EnableControlIcons = _settings.EnableControlIcons, EnableNativeMenu = _settings.EnableNativeMenu, MenuCustom = _settings.MenuCustom.Clone() };
        try
        {
            if (install)
            {
                await Task.Run(() => InstallerService.InstallAsync(snapshot, progress));
                OperationStatusText.Foreground = _greenBrush;
                OperationStatusText.Text = L.T("done.install");
            }
            else
            {
                await Task.Run(() => InstallerService.UninstallAsync(progress));
                OperationStatusText.Foreground = _greenBrush;
                OperationStatusText.Text = L.T("done.uninstall");
            }
            RefreshStatus();
        }
        catch (InstallerException ex)
        {
            OperationStatusText.Foreground = _errorBrush;
            OperationStatusText.Text = L.T("error.title") + " · " + L.T(ex.ErrorKey);
            if (!string.IsNullOrWhiteSpace(ex.Detail))
            {
                LogBox.AppendText("[error] " + ex.Detail + Environment.NewLine);
                LogBox.ScrollToEnd();
            }
            RefreshStatus();
        }
        catch (Exception ex)
        {
            OperationStatusText.Foreground = _errorBrush;
            OperationStatusText.Text = L.T("error.title") + " · " + L.T("error.generic");
            LogBox.AppendText("[error] " + ex.Message + Environment.NewLine);
            LogBox.ScrollToEnd();
            RefreshStatus();
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            ToggleMaximize();
            return;
        }
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            try
            {
                DragMove();
            }
            catch
            {
            }
        }
    }

    private void ToggleMaximize()
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    private void Window_StateChanged(object? sender, EventArgs e)
    {
        if (MaxButtonIcon == null) return;
        MaxButtonIcon.Text = WindowState == WindowState.Maximized ? "\uE923" : "\uE922";
    }

    private void MinButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaxButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleMaximize();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        if (_busy) return;
        Close();
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_busy)
        {
            e.Cancel = true;
            return;
        }
        _busyTimer.Stop();
    }

    private void AboutRepoButton_Click(object sender, RoutedEventArgs e)
    {
        OpenUrl("https://github.com/CHTTSWIT/SpotifyRepeatLock");
    }

    private void SidebarGithubButton_Click(object sender, RoutedEventArgs e)
    {
        OpenUrl("https://github.com/CHTTSWIT/SpotifyRepeatLock");
    }

    private void AboutReleasesButton_Click(object sender, RoutedEventArgs e)
    {
        OpenUrl("https://github.com/CHTTSWIT/SpotifyRepeatLock/releases");
    }

    private async void AboutCheckUpdateButton_Click(object sender, RoutedEventArgs e)
    {
        if (_checkingUpdate || _busy) return;
        _checkingUpdate = true;
        AboutCheckUpdateButton.Content = L.T("about.checkingUpdate");
        UpdateControlsEnabled();
        AboutUpdateStatusText.Visibility = Visibility.Visible;
        AboutUpdateStatusText.Foreground = _secondaryBrush;
        AboutUpdateStatusText.Text = L.T("about.update.checking");
        try
        {
            var result = await UpdateService.CheckLatestAsync();
            if (!result.Success)
            {
                AboutUpdateStatusText.Foreground = _errorBrush;
                AboutUpdateStatusText.Text = L.T("about.update.error");
                return;
            }
            if (UpdateService.IsNewer(result.LatestVersion, AppVersion))
            {
                AboutUpdateStatusText.Foreground = _greenBrush;
                AboutUpdateStatusText.Text = L.F("about.update.available", result.LatestVersion);
                OpenUrl(string.IsNullOrWhiteSpace(result.ReleaseUrl) ? "https://github.com/CHTTSWIT/SpotifyRepeatLock/releases/latest" : result.ReleaseUrl);
            }
            else
            {
                AboutUpdateStatusText.Foreground = _greenBrush;
                AboutUpdateStatusText.Text = L.F("about.update.latest", AppVersion);
            }
        }
        catch
        {
            AboutUpdateStatusText.Foreground = _errorBrush;
            AboutUpdateStatusText.Text = L.T("about.update.error");
        }
        finally
        {
            _checkingUpdate = false;
            AboutCheckUpdateButton.Content = L.T("about.checkUpdate");
            UpdateControlsEnabled();
        }
    }

    private void OpenUrl(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
        }
    }
}