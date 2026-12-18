using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using SpotifyRepeatLock.Controls;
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

    private const string AppVersion = "v2.3.0-beta.5";
    private static readonly string[] MenuControlKeys = { "controlTitle", "controlOne", "controlContext" };
    private static readonly string[] MenuNativeKeys = { "nativeTitle", "nativeOne", "nativeContext" };
    private readonly AppSettings _settings;
    private readonly DispatcherTimer _busyTimer;
    private Brush _greenBrush => ThemeService.Brush("AccentTextBrush");
    private Brush _blueBrush => ThemeService.Brush("InfoBrush");
    private Brush _amberBrush => ThemeService.Brush("WarningBrush");
    private Brush _mutedBrush => ThemeService.Brush("TextMutedBrush");
    private Brush _errorBrush => ThemeService.Brush("DangerBrush");
    private Brush _secondaryBrush => ThemeService.Brush("TextSecondaryBrush");
    private readonly List<Button> _themePresetButtons = new();
    private readonly List<Button> _colorSwatchButtons = new();
    private readonly List<Button> _savedColorButtons = new();
    private readonly List<Button> _savedThemeColorButtons = new();
    private readonly List<Button> _themeColorSwatchButtons = new();
    private string _currentPage = "overview";
    private bool _cardHoverHooked;
    private bool _systemEventsHooked;
    private bool _aboutExpanded;
    private bool _wheelSynced;
    private bool _wheelHooked;
    private bool _classicSynced;
    private bool _themeWheelSynced;
    private bool _themeWheelHooked;
    private bool _themeClassicSynced;
    private bool _cardCornerExpanded;
    private bool _customThemeExpanded;
    private bool _appIconExpanded;
    private bool _cornerExpanded;
    private bool _uiScaleExpanded;
    private bool _accentExpanded;
    private bool _animationExpanded;
    private bool _iconWheelSynced;
    private bool _iconWheelHooked;
    private bool _iconColorSynced;
    private string _iconEditingHex = ThemeService.DefaultAccent;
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
    private double _uiScale = 1.0;
    private double _baseWindowWidth = 1140;
    private double _baseWindowHeight = 720;
    private bool _uiScaleApplying;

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
        ThemeService.Apply(_settings);
        ThemeService.ThemeChanged += OnThemeChanged;
        ApplyUiScale(_settings.UiScaleEnabled ? _settings.UiScale : 1.0, false);
        UpdateWindowIcon();
        try
        {
            Microsoft.Win32.SystemEvents.UserPreferenceChanged += OnSystemPreferenceChanged;
            _systemEventsHooked = true;
        }
        catch
        {
        }
        Closed += (_, _) =>
        {
            ThemeService.ThemeChanged -= OnThemeChanged;
            if (_systemEventsHooked)
            {
                try
                {
                    Microsoft.Win32.SystemEvents.UserPreferenceChanged -= OnSystemPreferenceChanged;
                }
                catch
                {
                }
            }
        };
        SpotifyLocator.ApplyCached(_settings.SpotifyPath);
        L.Current = string.IsNullOrEmpty(_settings.Language) ? "SZH" : _settings.Language;
        _busyTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _busyTimer.Tick += BusyTimer_Tick;
        SourceInitialized += (_, _) => ApplyWindowTheme();
        SizeChanged += (_, _) => UpdateWindowShape();
        RootGrid.SizeChanged += (_, _) => UpdateWindowShape();
        Loaded += (_, _) =>
        {
            UpdateWindowShape();
            InitializeView();
        };
    }

    private void ApplyWindowTheme()
    {
        try
        {
            IntPtr handle = new WindowInteropHelper(this).Handle;
            int dark = ThemeService.IsLight ? 0 : 1;
            DwmSetWindowAttribute(handle, 20, ref dark, sizeof(int));
        }
        catch
        {
        }
        UpdateWindowShape();
    }

    private static double NormalizeUiScale(double scale)
    {
        double[] scales = { 0.5, 0.75, 0.85, 1.0, 1.25 };
        if (double.IsNaN(scale) || double.IsInfinity(scale)) return 1.0;
        return scales.OrderBy(s => Math.Abs(s - scale)).First();
    }

    private void ApplyUiScale(double scale, bool captureBase)
    {
        scale = NormalizeUiScale(scale);
        if (captureBase && !_uiScaleApplying && _uiScale > 0 && WindowState == WindowState.Normal && ActualWidth > 0 && ActualHeight > 0)
        {
            _baseWindowWidth = Math.Max(1040, ActualWidth / _uiScale);
            _baseWindowHeight = Math.Max(720, ActualHeight / _uiScale);
        }
        _uiScaleApplying = true;
        try
        {
            _uiScale = scale;
            MinWidth = 1040 * scale;
            MinHeight = 720 * scale;
            WindowFrame.LayoutTransform = new ScaleTransform(scale, scale);
            if (WindowState == WindowState.Normal)
            {
                Width = _baseWindowWidth * scale;
                Height = _baseWindowHeight * scale;
                if (!double.IsNaN(Left) && !double.IsNaN(Top))
                {
                    Rect wa = SystemParameters.WorkArea;
                    if (Left < wa.Left) Left = wa.Left;
                    if (Top < wa.Top) Top = wa.Top;
                    if (Left + Width > wa.Right) Left = Math.Max(wa.Left, wa.Right - Width);
                    if (Top + Height > wa.Bottom) Top = Math.Max(wa.Top, wa.Bottom - Height);
                }
            }
        }
        finally
        {
            _uiScaleApplying = false;
        }
        UpdateWindowShape();
    }

    private void UpdateWindowShape()
    {
        if (WindowFrame == null || WindowSurface == null || WindowShadow == null || RootGrid == null) return;
        bool maximized = WindowState == WindowState.Maximized;
        WindowFrame.Margin = new Thickness(maximized ? 0 : 12);
        WindowShadow.Visibility = maximized ? Visibility.Collapsed : Visibility.Visible;
        int radius = !maximized && _settings != null && _settings.WindowCornerEnabled
            ? Math.Clamp(_settings.CornerRadius, ThemeService.MinCornerRadius, ThemeService.MaxCornerRadius)
            : 0;
        WindowSurface.CornerRadius = new CornerRadius(radius);
        WindowShadow.CornerRadius = new CornerRadius(radius);
        WindowSurface.BorderThickness = maximized ? new Thickness(0) : new Thickness(1);
        double w = RootGrid.ActualWidth;
        double h = RootGrid.ActualHeight;
        if (radius > 0 && w > 0 && h > 0)
        {
            double inner = Math.Max(0, radius - 1);
            RootGrid.Clip = new RectangleGeometry(new Rect(0, 0, w, h), inner, inner);
        }
        else
        {
            RootGrid.Clip = null;
        }
    }

    private void UpdateWindowIcon()
    {
        try
        {
            const int size = 64;
            var icon = new BrandIcon { Width = size, Height = size };
            icon.Measure(new Size(size, size));
            icon.Arrange(new Rect(0, 0, size, size));
            icon.UpdateLayout();
            var bitmap = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(icon);
            bitmap.Freeze();
            Icon = bitmap;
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
        EnsureAppearanceUi();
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
        SidebarVersionText.Text = AppVersion;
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

        NavAboutHomeText.Text = L.T("nav.about.home");
        NavAboutThemeText.Text = L.T("nav.about.theme");
        NavAboutColorText.Text = L.T("nav.about.color");
        NavAboutAnimationText.Text = L.T("nav.about.animation");

        ThemeTitle.Text = L.T("theme.title");
        ThemeSubtitle.Text = L.T("theme.subtitle");
        ThemeModeTitle.Text = L.T("theme.mode.title");
        ThemeModeDesc.Text = L.T("theme.mode.desc");
        ThemeDarkTitle.Text = L.T("theme.mode.dark");
        ThemeDarkDesc.Text = L.T("theme.mode.darkDesc");
        ThemeLightTitle.Text = L.T("theme.mode.light");
        ThemeLightDesc.Text = L.T("theme.mode.lightDesc");
        ThemeSystemTitle.Text = L.T("theme.mode.system");
        ThemeSystemDesc.Text = L.T("theme.mode.systemDesc");
        ThemePresetTitle.Text = L.T("theme.preset.title");
        ThemePresetDesc.Text = L.T("theme.preset.desc");
        ThemePreviewTitle.Text = L.T("theme.preview.title");
        ThemePreviewDesc.Text = L.T("theme.preview.desc");
        ThemePreviewButtonText.Text = L.T("theme.preview.sample");
        ThemePreviewTagText.Text = L.T("theme.preview.tag");
        ThemeCustomTitle.Text = L.T("theme.custom.title");
        ThemeCustomDesc.Text = L.T("theme.custom.desc");
        ThemePickPreviewLabel.Text = L.T("color.classic.preview");
        ThemePickModeWheel.Content = L.T("color.picker.wheel");
        ThemePickModeClassic.Content = L.T("color.picker.classic");
        ThemeBrightnessLabel.Text = L.T("color.wheel.brightness");
        ThemeWheelHint.Text = L.T("color.wheel.hint");
        System.Windows.Automation.AutomationProperties.SetName(ThemeWheel, L.T("color.wheel.title"));
        System.Windows.Automation.AutomationProperties.SetHelpText(ThemeWheel, L.T("color.wheel.desc"));
        System.Windows.Automation.AutomationProperties.SetName(ThemeSpectrum, L.T("color.classic.title"));
        System.Windows.Automation.AutomationProperties.SetHelpText(ThemeSpectrum, L.T("color.classic.desc"));
        ThemePickHueLabel.Text = L.T("color.classic.hue");
        ThemePickSatLabel.Text = L.T("color.classic.sat");
        ThemePickValLabel.Text = L.T("color.classic.val");
        ThemePickRedLabel.Text = L.T("color.classic.red");
        ThemePickGreenLabel.Text = L.T("color.classic.green");
        ThemePickBlueLabel.Text = L.T("color.classic.blue");
        ThemePickClassicApply.Content = L.T("color.apply");
        ThemePickClassicAdd.Content = L.T("color.classic.add");
        ThemeHexBox.ToolTip = L.T("color.placeholder");
        ThemeApplyButton.Content = L.T("color.apply");
        ThemeSaveButton.Content = L.T("color.save");
        ThemeResetButton.Content = L.T("color.reset");
        ThemeColorStatusText.Visibility = Visibility.Collapsed;
        ThemePaletteTitle.Text = L.T("theme.custom.paletteTitle");
        ThemePaletteDesc.Text = L.T("theme.custom.paletteDesc");
        ThemeCustomSavedTitle.Text = L.T("theme.custom.savedTitle");
        ThemeCustomSavedDesc.Text = L.T("color.saved.desc.theme");
        ThemeCustomSavedEmpty.Text = L.T("theme.custom.savedEmpty");
        AppIconTitle.Text = L.T("theme.icon.title");
        AppIconDesc.Text = L.T("theme.icon.desc");
        AppIconModeTheme.Content = L.T("theme.icon.theme");
        AppIconModeAccent.Content = L.T("theme.icon.accent");
        AppIconModeBrand.Content = L.T("theme.icon.brand");
        AppIconModeCustom.Content = L.T("theme.icon.custom");
        IconBrightnessLabel.Text = L.T("color.wheel.brightness");
        IconColorApplyButton.Content = L.T("color.apply");
        System.Windows.Automation.AutomationProperties.SetName(AppIconCustomToggle, L.T("theme.icon.title"));
        System.Windows.Automation.AutomationProperties.SetName(AppIconExpandButton, L.T("theme.icon.title"));
        System.Windows.Automation.AutomationProperties.SetName(CustomThemeToggle, L.T("theme.custom.title"));
        System.Windows.Automation.AutomationProperties.SetName(CustomThemeExpandButton, L.T("theme.custom.title"));
        System.Windows.Automation.AutomationProperties.SetName(WindowCornerToggle, L.T("theme.corner.title"));
        System.Windows.Automation.AutomationProperties.SetName(CornerExpandButton, L.T("theme.corner.title"));
        System.Windows.Automation.AutomationProperties.SetName(UiScaleToggle, L.T("theme.scale.title"));
        System.Windows.Automation.AutomationProperties.SetName(UiScaleExpandButton, L.T("theme.scale.title"));
        UiScale50.Content = "50%";
        UiScale75.Content = "75%";
        UiScale85.Content = "85%";
        UiScale100.Content = "100%";
        UiScale125.Content = "125%";
        UiScaleTitle.Text = L.T("theme.scale.title");
        UiScaleDesc.Text = L.T("theme.scale.desc");
        ThemeCornerTitle.Text = L.T("theme.corner.title");
        ThemeCornerDesc.Text = L.T("theme.corner.desc");
        ThemeCornerSharp.Text = L.T("theme.corner.sharp");
        ThemeCornerRound.Text = L.T("theme.corner.round");
        ThemeCornerPreviewText.Text = L.T("theme.corner.preview");
        ThemeCornerPreviewHint.Text = L.T("theme.corner.previewHint");
        ThemeCornerPreviewButtonText.Text = L.T("theme.corner.previewButton");
        ThemeCornerValue.Text = _settings.CornerRadius + " px";
        CardCornerMenuTitle.Text = L.T("theme.corner.menuTitle");
        CardCornerToggleTitle.Text = L.T("theme.corner.cardTitle");
        CardCornerToggleDesc.Text = L.T("theme.corner.cardDesc");
        System.Windows.Automation.AutomationProperties.SetName(WindowCornerToggle, L.T("theme.corner.title"));
        System.Windows.Automation.AutomationProperties.SetName(CardCornerExpandButton, L.T("theme.corner.menuTitle"));
        System.Windows.Automation.AutomationProperties.SetName(CardCornerToggle, L.T("theme.corner.cardTitle"));

        ColorTitle.Text = L.T("color.title");
        ColorSubtitle.Text = L.T("color.subtitle");
        ColorPreviewLabel.Text = L.T("color.current");
        ColorPaletteTitle.Text = L.T("color.palette.title");
        ColorPaletteDesc.Text = L.T("color.palette.desc");
        ColorCustomTitle.Text = L.T("color.custom.title");
        ColorCustomDesc.Text = L.T("color.custom.desc");
        ColorApplyButton.Content = L.T("color.apply");
        ColorSaveButton.Content = L.T("color.save");
        ColorResetButton.Content = L.T("color.reset");
        if (ColorHexBox != null) ColorHexBox.ToolTip = L.T("color.placeholder");
        ColorModeWheel.Content = L.T("color.picker.wheel");
        ColorModeClassic.Content = L.T("color.picker.classic");
        ColorWheelTitle.Text = L.T("color.wheel.title");
        ColorPickerModeTitle.Text = L.T("color.picker.title");
        System.Windows.Automation.AutomationProperties.SetName(AccentCustomToggle, L.T("color.title"));
        System.Windows.Automation.AutomationProperties.SetName(AccentExpandButton, L.T("color.title"));
        ColorWheelDesc.Text = L.T("color.wheel.desc");
        ColorBrightnessLabel.Text = L.T("color.wheel.brightness");
        ColorWheelHint.Text = L.T("color.wheel.hint");
        System.Windows.Automation.AutomationProperties.SetName(Wheel, L.T("color.wheel.title"));
        System.Windows.Automation.AutomationProperties.SetHelpText(Wheel, L.T("color.wheel.desc"));
        System.Windows.Automation.AutomationProperties.SetName(Spectrum, L.T("color.classic.title"));
        System.Windows.Automation.AutomationProperties.SetHelpText(Spectrum, L.T("color.classic.desc"));
        ClassicHueLabel.Text = L.T("color.classic.hue");
        ClassicSatLabel.Text = L.T("color.classic.sat");
        ClassicValLabel.Text = L.T("color.classic.val");
        ClassicRedLabel.Text = L.T("color.classic.red");
        ClassicGreenLabel.Text = L.T("color.classic.green");
        ClassicBlueLabel.Text = L.T("color.classic.blue");
        ClassicPreviewCaption.Text = L.T("color.classic.preview");
        ClassicApplyButton.Content = L.T("color.apply");
        ClassicAddButton.Content = L.T("color.classic.add");
        ColorSavedTitle.Text = L.T("color.saved.title");
        ColorSavedDesc.Text = L.T("color.saved.desc");
        ColorSavedEmpty.Text = L.T("color.saved.empty");
        ColorStatusText.Visibility = Visibility.Collapsed;
        BuildThemePresetButtons();
        BuildColorSwatches();
        BuildThemeColorSwatches();
        BuildThemeCustomSavedButtons();
        BuildSavedColorButtons();

        AnimationTitle.Text = L.T("anim.title");
        AnimationSubtitle.Text = L.T("anim.subtitle");
        AnimationToggleTitle.Text = L.T("anim.toggle.title");
        AnimationToggleDesc.Text = L.T("anim.toggle.desc");
        System.Windows.Automation.AutomationProperties.SetName(AnimationExpandButton, L.T("anim.title"));
        AnimationSpeedTitle.Text = L.T("anim.speed.title");
        AnimationSpeedDesc.Text = L.T("anim.speed.desc");
        AnimationTransitionTitle.Text = L.T("anim.transition.title");
        AnimationTransitionDesc.Text = L.T("anim.transition.desc");
        AnimSpeedSlow.Content = L.T("anim.speed.slow");
        AnimSpeedNormal.Content = L.T("anim.speed.normal");
        AnimSpeedFast.Content = L.T("anim.speed.fast");
        AnimTransSlide.Content = L.T("anim.transition.slide");
        AnimTransFade.Content = L.T("anim.transition.fade");
        AnimTransZoom.Content = L.T("anim.transition.zoom");
        AnimTransNone.Content = L.T("anim.transition.none");
        AnimationStartupTitle.Text = L.T("anim.startup.title");
        AnimationStartupDesc.Text = L.T("anim.startup.desc");

        SyncAppearanceUi();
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
        if (page is not ("overview" or "features" or "config" or "about" or "theme" or "color" or "animation")) page = "overview";
        bool isAbout = page is "about" or "theme" or "color" or "animation";
        string previous = _currentPage;
        OverviewPage.Visibility = page == "overview" ? Visibility.Visible : Visibility.Collapsed;
        FeaturesPage.Visibility = page == "features" ? Visibility.Visible : Visibility.Collapsed;
        ConfigPage.Visibility = page == "config" ? Visibility.Visible : Visibility.Collapsed;
        AboutPage.Visibility = page == "about" ? Visibility.Visible : Visibility.Collapsed;
        ThemePage.Visibility = page == "theme" ? Visibility.Visible : Visibility.Collapsed;
        ColorPage.Visibility = page == "color" ? Visibility.Visible : Visibility.Collapsed;
        AnimationPage.Visibility = page == "animation" ? Visibility.Visible : Visibility.Collapsed;
        _suppressEvents = true;
        NavOverview.IsChecked = page == "overview";
        NavFeatures.IsChecked = page == "features";
        NavConfig.IsChecked = page == "config";
        NavAbout.IsChecked = isAbout;
        NavAboutHome.IsChecked = page == "about";
        NavAboutTheme.IsChecked = page == "theme";
        NavAboutColor.IsChecked = page == "color";
        NavAboutAnimation.IsChecked = page == "animation";
        _suppressEvents = false;
        _currentPage = page;
        SetAboutExpanded(isAbout, IsLoaded);
        PageScroll.ScrollToTop();
        if (page == "config") RebuildMenuProfileList();
        if (page == "overview") RefreshStatus();
        if (page == "color") UpdateColorPreview();
        if (page == "theme") UpdateThemeSelection();
        if (page == "animation") SyncAppearanceUi();
        if (previous != page && IsLoaded && ShellGrid.Visibility == Visibility.Visible)
        {
            PlayPageTransition(GetPageElement(page));
        }
    }

    private FrameworkElement GetPageElement(string page) => page switch
    {
        "features" => FeaturesPage,
        "config" => ConfigPage,
        "about" => AboutPage,
        "theme" => ThemePage,
        "color" => ColorPage,
        "animation" => AnimationPage,
        _ => OverviewPage
    };

    private void SubNav_Checked(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || OverviewPage == null) return;
        if (sender is RadioButton button && button.Tag is string page)
        {
            Navigate(page);
        }
    }

    private void NavAbout_Click(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents) return;
        SetAboutExpanded(true, true);
        if (_currentPage != "about") Navigate("about");
    }

    private void SetAboutExpanded(bool expanded, bool animate)
    {
        if (AboutSubNav == null) return;
        if (_aboutExpanded == expanded)
        {
            if (expanded && AboutSubNav.Visibility != Visibility.Visible)
            {
                AboutSubNav.Visibility = Visibility.Visible;
                AboutSubNav.Opacity = 1;
                AboutSubTransform.Y = 0;
                AboutSubNav.BeginAnimation(OpacityProperty, null);
                AboutSubTransform.BeginAnimation(TranslateTransform.YProperty, null);
            }
            return;
        }
        _aboutExpanded = expanded;
        bool play = animate && _settings.AnimationsEnabled;
        if (expanded)
        {
            AboutSubNav.Visibility = Visibility.Visible;
            AboutSubNav.BeginAnimation(OpacityProperty, null);
            AboutSubTransform.BeginAnimation(TranslateTransform.YProperty, null);
            if (play)
            {
                var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
                double ms = AnimDurationMs(240);
                var fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(ms)) { EasingFunction = ease };
                var slide = new DoubleAnimation(-6, 0, TimeSpan.FromMilliseconds(ms)) { EasingFunction = ease };
                AboutSubNav.BeginAnimation(OpacityProperty, fade);
                AboutSubTransform.BeginAnimation(TranslateTransform.YProperty, slide);
            }
            else
            {
                AboutSubNav.Opacity = 1;
                AboutSubTransform.Y = 0;
            }
        }
        else
        {
            AboutSubNav.BeginAnimation(OpacityProperty, null);
            AboutSubTransform.BeginAnimation(TranslateTransform.YProperty, null);
            if (play && AboutSubNav.Visibility == Visibility.Visible)
            {
                var ease = new CubicEase { EasingMode = EasingMode.EaseIn };
                double ms = Math.Max(120, AnimDurationMs(160));
                var fade = new DoubleAnimation(AboutSubNav.Opacity, 0, TimeSpan.FromMilliseconds(ms)) { EasingFunction = ease };
                fade.Completed += (_, _) =>
                {
                    if (_aboutExpanded) return;
                    AboutSubNav.BeginAnimation(OpacityProperty, null);
                    AboutSubNav.Opacity = 0;
                    AboutSubNav.Visibility = Visibility.Collapsed;
                    AboutSubTransform.BeginAnimation(TranslateTransform.YProperty, null);
                    AboutSubTransform.Y = -6;
                };
                AboutSubNav.BeginAnimation(OpacityProperty, fade);
                AboutSubTransform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, -6, TimeSpan.FromMilliseconds(ms)) { EasingFunction = ease });
            }
            else
            {
                AboutSubNav.Opacity = 0;
                AboutSubNav.Visibility = Visibility.Collapsed;
                AboutSubTransform.Y = -6;
            }
        }
        AnimateAboutChevron(expanded ? 0 : -90, play);
    }

    private void AnimateAboutChevron(double angle, bool animate)
    {
        if (NavAboutChevronRotate == null) return;
        double from = NavAboutChevronRotate.Angle;
        NavAboutChevronRotate.BeginAnimation(RotateTransform.AngleProperty, null);
        NavAboutChevronRotate.Angle = from;
        if (!animate || Math.Abs(from - angle) < 0.01)
        {
            NavAboutChevronRotate.Angle = angle;
            return;
        }
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        NavAboutChevronRotate.BeginAnimation(RotateTransform.AngleProperty,
            new DoubleAnimation(from, angle, TimeSpan.FromMilliseconds(AnimDurationMs(200))) { EasingFunction = ease });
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
            FontSize = 11.5,
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        name.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimaryBrush");
        var tag = new TextBlock
        {
            Text = tagText,
            FontSize = 10,
            Margin = new Thickness(10, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        };
        tag.SetResourceReference(TextBlock.ForegroundProperty, "TextMutedBrush");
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
                Data = MenuCatalog.GetIconGeometry(option.Name),
                VerticalAlignment = VerticalAlignment.Center
            };
            icon.SetResourceReference(WpfPath.FillProperty, "TextPrimaryBrush");
            var labelText = L.T(option.LabelKey);
            var label = new TextBlock
            {
                Text = labelText,
                FontSize = 11.5,
                Margin = new Thickness(8, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            label.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimaryBrush");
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
                button.SetResourceReference(Control.BackgroundProperty, "AccentSoftBrush");
                button.SetResourceReference(Control.BorderBrushProperty, "AccentBrush");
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
        if (MaxButtonIcon != null) MaxButtonIcon.Text = WindowState == WindowState.Maximized ? "\uE923" : "\uE922";
        UpdateWindowShape();
        Dispatcher.BeginInvoke(new Action(UpdateWindowShape), DispatcherPriority.Loaded);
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
            var result = await UpdateService.CheckLatestAsync(AppVersion.Contains('-'));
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

private Style? _cardBorderStyle;

    private void EnsureAppearanceUi()
    {
        if (!_cardHoverHooked)
        {
            _cardBorderStyle = TryFindResource("CardBorder") as Style;
            EventManager.RegisterClassHandler(typeof(Border), UIElement.MouseEnterEvent, new MouseEventHandler(Card_MouseEnter));
            EventManager.RegisterClassHandler(typeof(Border), UIElement.MouseLeaveEvent, new MouseEventHandler(Card_MouseLeave));
            _cardHoverHooked = true;
        }
        if (_themePresetButtons.Count == 0) BuildThemePresetButtons();
        if (_colorSwatchButtons.Count == 0) BuildColorSwatches();
        if (_themeColorSwatchButtons.Count == 0) BuildThemeColorSwatches();
        if (!_wheelHooked)
        {
            Wheel.ColorChanged += Wheel_ColorChanged;
            _wheelHooked = true;
        }
        if (!_themeWheelHooked)
        {
            ThemeWheel.ColorChanged += ThemeWheel_ColorChanged;
            _themeWheelHooked = true;
        }
        if (!_iconWheelHooked)
        {
            IconWheel.ColorChanged += IconWheel_ColorChanged;
            _iconWheelHooked = true;
        }
        BuildThemeCustomSavedButtons();
        BuildSavedColorButtons();
        SyncAppearanceUi();
        if (_settings.AnimationsEnabled) StartGlowAnimation();
        UpdateWindowShape();
    }

    private string CurrentPickerMode => _settings.ColorPickerMode == "classic" ? "classic" : "wheel";
    private string CurrentThemePickerMode => _settings.ThemePickerMode == "classic" ? "classic" : "wheel";

    private string CurrentThemeEditingHex() => ThemeService.NormalizeHex(_settings.CustomThemeColor) ?? ThemeColorPresets.DefaultHex;

    private string AccentDisplayName(string hex)
    {
        var accent = AccentPresets.Find(hex);
        return string.Equals(accent.Hex, hex, StringComparison.OrdinalIgnoreCase) ? L.T(accent.NameKey) : L.T("color.customName");
    }

    private string ThemeDisplayName(string hex)
    {
        var themePreset = ThemeColorPresets.Find(hex);
        return themePreset != null ? L.T(themePreset.NameKey) : L.T("color.theme.customName");
    }

    private void BuildThemePresetButtons()
    {
        ThemePresetPanel.Children.Clear();
        _themePresetButtons.Clear();
        foreach (var preset in ThemeColorPresets.Curated)
        {
            Color presetColor = ThemeService.Parse(preset.Hex);
            var gradient = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1)
            };
            gradient.GradientStops.Add(new GradientStop(ThemeService.Blend(presetColor, Colors.White, 0.26), 0));
            gradient.GradientStops.Add(new GradientStop(presetColor, 0.46));
            gradient.GradientStops.Add(new GradientStop(ThemeService.Blend(presetColor, Colors.Black, 0.34), 1));
            gradient.Freeze();
            var dot = new Border
            {
                Width = 32,
                Height = 30,
                CornerRadius = new CornerRadius(9),
                Background = gradient,
                BorderBrush = new SolidColorBrush(ThemeService.Blend(presetColor, Colors.White, 0.35)),
                BorderThickness = new Thickness(1),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 9, 0),
                Child = new Border
                {
                    Width = 10,
                    Height = 10,
                    CornerRadius = new CornerRadius(3),
                    Background = new SolidColorBrush(Color.FromArgb(200, 255, 255, 255)),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(4, 4, 0, 0)
                }
            };
            var name = new TextBlock
            {
                Text = L.T(preset.NameKey),
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            name.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimaryBrush");
            var hex = new TextBlock
            {
                Text = preset.Hex,
                FontSize = 10,
                FontFamily = new FontFamily("Consolas, Microsoft YaHei UI"),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(8, 1, 0, 0)
            };
            hex.SetResourceReference(TextBlock.ForegroundProperty, "TextMutedBrush");
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            row.Children.Add(dot);
            row.Children.Add(name);
            row.Children.Add(hex);
            var button = new Button
            {
                Style = (Style)FindResource("PresetButton"),
                Content = row,
                Uid = preset.Hex,
                MinWidth = 178
            };
            System.Windows.Automation.AutomationProperties.SetName(button, L.T(preset.NameKey));
            button.Click += ThemePreset_Click;
            ThemePresetPanel.Children.Add(button);
            _themePresetButtons.Add(button);
        }
    }

    private void BuildThemeCustomSavedButtons()
    {
        if (ThemeCustomSavedPanel == null) return;
        ThemeCustomSavedPanel.Children.Clear();
        _savedThemeColorButtons.Clear();
        var colors = _settings.SavedThemeColors ?? new List<string>();
        foreach (string hex in colors)
        {
            var button = new Button
            {
                Style = (Style)FindResource("SwatchButton"),
                Background = new SolidColorBrush(ThemeService.Parse(hex)),
                Uid = hex,
                ToolTip = hex + "  ·  " + L.T("color.saved.desc.theme")
            };
            System.Windows.Automation.AutomationProperties.SetName(button, hex);
            button.Click += ThemeSavedColor_Click;
            button.MouseRightButtonUp += ThemeSavedColor_RightClick;
            ThemeCustomSavedPanel.Children.Add(button);
            _savedThemeColorButtons.Add(button);
        }
        if (ThemeCustomSavedEmpty != null)
        {
            ThemeCustomSavedEmpty.Visibility = colors.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        ThemeCustomSavedPanel.Visibility = colors.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        UpdateThemeSelection();
    }

    private void BuildThemeColorSwatches()
    {
        if (ThemeColorSwatchPanel == null) return;
        ThemeColorSwatchPanel.Children.Clear();
        _themeColorSwatchButtons.Clear();
        foreach (var preset in AccentPresets.All)
        {
            string name = L.T(preset.NameKey);
            var button = new Button
            {
                Style = (Style)FindResource("SwatchButton"),
                Background = new SolidColorBrush(ThemeService.Parse(preset.Hex)),
                Uid = preset.Hex,
                ToolTip = name + " · " + preset.Hex
            };
            System.Windows.Automation.AutomationProperties.SetName(button, name);
            button.Click += ThemeColorSwatch_Click;
            ThemeColorSwatchPanel.Children.Add(button);
            _themeColorSwatchButtons.Add(button);
        }
    }

    private void BuildColorSwatches()
    {
        ColorSwatchPanel.Children.Clear();
        _colorSwatchButtons.Clear();
        foreach (var preset in AccentPresets.All)
        {
            string name = L.T(preset.NameKey);
            var button = new Button
            {
                Style = (Style)FindResource("SwatchButton"),
                Background = new SolidColorBrush(ThemeService.Parse(preset.Hex)),
                Uid = preset.Hex,
                ToolTip = name + " · " + preset.Hex
            };
            System.Windows.Automation.AutomationProperties.SetName(button, name);
            button.Click += ColorSwatch_Click;
            ColorSwatchPanel.Children.Add(button);
            _colorSwatchButtons.Add(button);
        }
    }

    private void SyncAppearanceUi()
    {
        if (ThemeDark == null) return;
        bool prev = _suppressEvents;
        _suppressEvents = true;
        bool customTheme = _settings.CustomThemeEnabled && _settings.ThemeMode == "custom";
        ThemeDark.IsChecked = !customTheme && _settings.ThemeMode == "dark";
        ThemeLight.IsChecked = !customTheme && _settings.ThemeMode == "light";
        ThemeSystem.IsChecked = !customTheme && _settings.ThemeMode == "system";
        CustomThemeToggle.IsChecked = _settings.CustomThemeEnabled;
        AppIconModeTheme.IsChecked = _settings.AppIconColorMode != "accent" && _settings.AppIconColorMode != "brand" && _settings.AppIconColorMode != "custom";
        AppIconModeAccent.IsChecked = _settings.AppIconColorMode == "accent";
        AppIconModeBrand.IsChecked = _settings.AppIconColorMode == "brand";
        AppIconModeCustom.IsChecked = _settings.AppIconColorMode == "custom";
        AppIconCustomToggle.IsChecked = _settings.AppIconCustomEnabled;
        double scale = NormalizeUiScale(_settings.UiScale);
        UiScale50.IsChecked = Math.Abs(scale - 0.5) < 0.001;
        UiScale75.IsChecked = Math.Abs(scale - 0.75) < 0.001;
        UiScale85.IsChecked = Math.Abs(scale - 0.85) < 0.001;
        UiScale100.IsChecked = Math.Abs(scale - 1.0) < 0.001;
        UiScale125.IsChecked = Math.Abs(scale - 1.25) < 0.001;
        UiScaleToggle.IsChecked = _settings.UiScaleEnabled;
        AccentCustomToggle.IsChecked = _settings.AccentCustomEnabled;
        AnimationToggle.IsChecked = _settings.AnimationsEnabled;
        AnimSpeedSlow.IsChecked = _settings.AnimationSpeed == "slow";
        AnimSpeedNormal.IsChecked = _settings.AnimationSpeed == "normal";
        AnimSpeedFast.IsChecked = _settings.AnimationSpeed == "fast";
        AnimTransSlide.IsChecked = _settings.PageTransition == "slide";
        AnimTransFade.IsChecked = _settings.PageTransition == "fade";
        AnimTransZoom.IsChecked = _settings.PageTransition == "zoom";
        AnimTransNone.IsChecked = _settings.PageTransition == "none";
        StartupAnimationToggle.IsChecked = _settings.StartupAnimation;
        string pickerMode = CurrentPickerMode;
        ColorModeWheel.IsChecked = pickerMode != "classic";
        ColorModeClassic.IsChecked = pickerMode == "classic";
        string themePickerMode = CurrentThemePickerMode;
        ThemePickModeWheel.IsChecked = themePickerMode != "classic";
        ThemePickModeClassic.IsChecked = themePickerMode == "classic";
        SyncIconColorPickerUi();
        _suppressEvents = prev;
        ApplyColorPickerMode(pickerMode, false);
        ApplyThemeColorPickerMode(themePickerMode, false);
        ThemePreviewMode.Text = L.T(ThemeService.IsCustomMode ? "theme.mode.customShort" : (ThemeService.IsLight ? "theme.mode.light" : "theme.mode.dark"));
        SyncCornerUi();
        SyncFoldUi();
        UpdateThemeSelection();
        UpdateColorPreview();
    }

    private void SyncFoldUi()
    {
        if (CustomThemeBody == null) return;
        bool customTheme = _settings.CustomThemeEnabled;
        bool icon = _settings.AppIconCustomEnabled;
        bool corner = _settings.WindowCornerEnabled;
        bool scale = _settings.UiScaleEnabled;
        bool accent = _settings.AccentCustomEnabled;
        bool anim = _settings.AnimationsEnabled;
        CustomThemeToggleState.Text = L.T(customTheme ? "state.on" : "state.off");
        AppIconToggleState.Text = L.T(icon ? "state.on" : "state.off");
        UiScaleToggleState.Text = L.T(scale ? "state.on" : "state.off");
        AccentCustomToggleState.Text = L.T(accent ? "state.on" : "state.off");
        AnimationToggleState.Text = L.T(anim ? "state.on" : "state.off");
        SetFold(CustomThemeBody, CustomThemeExpandButton, CustomThemeChevronRotate, customTheme, _customThemeExpanded);
        SetFold(AppIconBody, AppIconExpandButton, AppIconChevronRotate, icon, _appIconExpanded);
        SetFold(CornerBody, CornerExpandButton, CornerChevronRotate, corner, _cornerExpanded);
        SetFold(UiScaleBody, UiScaleExpandButton, UiScaleChevronRotate, scale, _uiScaleExpanded);
        SetFold(AccentCustomBody, AccentExpandButton, AccentChevronRotate, accent, _accentExpanded);
        SetFold(AnimationBody, AnimationExpandButton, AnimationChevronRotate, anim, _animationExpanded);
        AppIconCustomColorPanel.Visibility = _settings.AppIconColorMode == "custom" ? Visibility.Visible : Visibility.Collapsed;
    }

    private static void SetFold(FrameworkElement body, Button button, RotateTransform chevron, bool enabled, bool expanded)
    {
        button.IsEnabled = enabled;
        button.Opacity = enabled ? 1 : 0.35;
        body.Visibility = enabled && expanded ? Visibility.Visible : Visibility.Collapsed;
        chevron.BeginAnimation(RotateTransform.AngleProperty, null);
        chevron.Angle = enabled && expanded ? 0 : -90;
    }

    private static void AnimateChevron(RotateTransform chevron, bool expanded, bool animationsEnabled)
    {
        double to = expanded ? 0 : -90;
        chevron.BeginAnimation(RotateTransform.AngleProperty, null);
        if (animationsEnabled)
        {
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            chevron.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(to, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease });
        }
        else
        {
            chevron.Angle = to;
        }
    }

    private void SyncIconColorPickerUi()
    {
        if (IconWheel == null || IconHexBox == null || IconCustomSwatch == null) return;
        string hex = ThemeService.NormalizeHex(_settings.CustomIconColor) ?? ThemeService.DefaultAccent;
        _iconEditingHex = hex;
        bool prevSynced = _iconColorSynced;
        bool prevWheel = _iconWheelSynced;
        _iconColorSynced = true;
        _iconWheelSynced = true;
        try
        {
            Color color = ThemeService.Parse(hex);
            ColorWheel.RgbToHsv(color, out _, out _, out double value);
            IconWheel.SetColor(color);
            IconBrightnessSlider.Value = Math.Round(value * 100);
            IconBrightnessValue.Text = $"{(int)Math.Round(IconBrightnessSlider.Value)}%";
            IconCustomSwatch.Background = new SolidColorBrush(color);
            SetIconHexBoxSilently(hex);
            IconColorStatusText.Text = string.Format(L.T("theme.icon.customApplied"), hex);
            IconColorStatusText.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondaryBrush");
        }
        finally
        {
            _iconColorSynced = prevSynced;
            _iconWheelSynced = prevWheel;
        }
    }

    private void SetIconHexBoxSilently(string hex)
    {
        if (IconHexBox == null) return;
        bool prev = _suppressEvents;
        _suppressEvents = true;
        IconHexBox.Text = hex;
        _suppressEvents = prev;
    }

    private void PreviewIconColor(string hex)
    {
        if (IconWheel == null) return;
        Color color = ThemeService.Parse(hex);
        ColorWheel.RgbToHsv(color, out _, out _, out double value);
        bool prevWheel = _iconWheelSynced;
        _iconWheelSynced = true;
        try
        {
            IconWheel.SetColor(color);
            IconBrightnessSlider.Value = Math.Round(value * 100);
            IconBrightnessValue.Text = $"{(int)Math.Round(IconBrightnessSlider.Value)}%";
        }
        finally
        {
            _iconWheelSynced = prevWheel;
        }
        IconCustomSwatch.Background = new SolidColorBrush(color);
        _iconEditingHex = hex;
        if (!IconHexBox.IsKeyboardFocusWithin && !string.Equals(IconHexBox.Text, hex, StringComparison.OrdinalIgnoreCase))
        {
            SetIconHexBoxSilently(hex);
        }
    }

    private void IconWheel_ColorChanged(object? sender, EventArgs e)
    {
        if (_iconWheelSynced || IconWheel == null || _iconColorSynced) return;
        string hex = ColorToHex(IconWheel.SelectedColor);
        _iconEditingHex = hex;
        IconCustomSwatch.Background = new SolidColorBrush(IconWheel.SelectedColor);
        if (!IconHexBox.IsKeyboardFocusWithin) SetIconHexBoxSilently(hex);
        if (IconBrightnessSlider != null)
        {
            ColorWheel.RgbToHsv(IconWheel.SelectedColor, out _, out _, out double value);
            bool prevWheel = _iconWheelSynced;
            _iconWheelSynced = true;
            try
            {
                IconBrightnessSlider.Value = Math.Round(value * 100);
                IconBrightnessValue.Text = $"{(int)Math.Round(IconBrightnessSlider.Value)}%";
            }
            finally
            {
                _iconWheelSynced = prevWheel;
            }
        }
    }

    private void IconBrightnessSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (IconBrightnessValue != null) IconBrightnessValue.Text = $"{(int)Math.Round(e.NewValue)}%";
        if (IconWheel == null || _iconWheelSynced || _iconColorSynced) return;
        IconWheel.Brightness = Math.Clamp(e.NewValue / 100.0, 0, 1);
    }

    private void IconHexBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _iconColorSynced || IconHexBox == null || IconWheel == null) return;
        string? normalized = ThemeService.NormalizeHex(IconHexBox.Text);
        if (normalized == null) return;
        PreviewIconColor(normalized);
    }

    private void IconHexBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ApplyIconColorFromInput();
            e.Handled = true;
        }
    }

    private void IconColorApplyButton_Click(object sender, RoutedEventArgs e) => ApplyIconColorFromInput();

    private void ApplyIconColorFromInput()
    {
        string? normalized = ThemeService.NormalizeHex(IconHexBox.Text);
        if (normalized == null)
        {
            IconColorStatusText.Text = L.T("color.invalid");
            IconColorStatusText.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
            return;
        }
        _settings.CustomIconColor = normalized;
        _settings.AppIconColorMode = "custom";
        _settings.AppIconCustomEnabled = true;
        _iconEditingHex = normalized;
        SettingsStore.Save(_settings);
        ThemeService.Apply(_settings);
    }

    private void UpdateThemeSelection()
    {
        if (ThemePreviewMode != null) ThemePreviewMode.Text = L.T(ThemeService.IsCustomMode ? "theme.mode.customShort" : (ThemeService.IsLight ? "theme.mode.light" : "theme.mode.dark"));
        bool customActive = _settings.CustomThemeEnabled && _settings.ThemeMode == "custom";
        string themeHex = CurrentThemeEditingHex();
        string accentHex = ThemeService.CurrentAccentHex;
        foreach (var button in _themePresetButtons)
        {
            button.Tag = customActive && string.Equals(button.Uid, themeHex, StringComparison.OrdinalIgnoreCase) ? "selected" : null;
        }
        foreach (var button in _themeColorSwatchButtons)
        {
            button.Tag = customActive && string.Equals(button.Uid, themeHex, StringComparison.OrdinalIgnoreCase) ? "selected" : null;
        }
        foreach (var button in _savedThemeColorButtons)
        {
            button.Tag = customActive && string.Equals(button.Uid, themeHex, StringComparison.OrdinalIgnoreCase) ? "selected" : null;
        }
        foreach (var button in _colorSwatchButtons)
        {
            button.Tag = string.Equals(button.Uid, accentHex, StringComparison.OrdinalIgnoreCase) ? "selected" : null;
        }
        foreach (var button in _savedColorButtons)
        {
            button.Tag = string.Equals(button.Uid, accentHex, StringComparison.OrdinalIgnoreCase) ? "selected" : null;
        }
        UpdateThemeCustomUi();
    }

    private void UpdateThemeCustomUi()
    {
        if (ThemeCustomSwatch == null) return;
        string editHex = CurrentThemeEditingHex();
        ThemeCustomSwatch.Background = new SolidColorBrush(ThemeService.Parse(editHex));
        bool custom = _settings.CustomThemeEnabled && _settings.ThemeMode == "custom";
        ThemeCustomStatus.Text = custom
            ? string.Format(L.T("theme.custom.statusCustom"), ThemeService.CurrentThemeColorHex)
            : L.T("theme.custom.statusStandard");
        if (!ThemeHexBox.IsKeyboardFocusWithin && !string.Equals(ThemeHexBox.Text, editHex, StringComparison.OrdinalIgnoreCase))
        {
            SetThemeHexBoxSilently(editHex);
        }
        UpdateThemePickerPreview(editHex);
        SyncThemePickersFromHex(editHex);
        SyncCornerUi();
    }

    private void UpdateThemePickerPreview(string hex)
    {
        if (ThemePickPreviewSwatch == null) return;
        ThemePickPreviewSwatch.Background = new SolidColorBrush(ThemeService.Parse(hex));
        ThemePickPreviewHex.Text = hex;
        ThemePickPreviewName.Text = ThemeDisplayName(hex);
    }

    private void UpdateColorPreview()
    {
        if (ColorPreviewSwatch == null) return;
        string hex = ThemeService.CurrentAccentHex;
        ColorPreviewSwatch.Background = new SolidColorBrush(ThemeService.Parse(hex));
        ColorPreviewHex.Text = hex;
        ColorPreviewName.Text = AccentDisplayName(hex);
        if (!ColorHexBox.IsKeyboardFocusWithin && !string.Equals(ColorHexBox.Text, hex, StringComparison.OrdinalIgnoreCase))
        {
            bool prev = _suppressEvents;
            _suppressEvents = true;
            ColorHexBox.Text = hex;
            _suppressEvents = prev;
        }
        SyncPickersFromHex(hex);
        UpdateThemeSelection();
    }

    private void UpdatePreviewVisual(string hex)
    {
        ColorPreviewSwatch.Background = new SolidColorBrush(ThemeService.Parse(hex));
        ColorPreviewHex.Text = hex;
        ColorPreviewName.Text = AccentDisplayName(hex);
    }

    private void PreviewColorInput()
    {
        string? normalized = ThemeService.NormalizeHex(ColorHexBox.Text);
        if (normalized == null) return;
        UpdatePreviewVisual(normalized);
        SyncPickersFromHex(normalized);
    }

    private static string ColorToHex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";

    private void SyncWheelFromHex(string hex)
    {
        if (Wheel == null || BrightnessSlider == null) return;
        Color color = ThemeService.Parse(hex);
        ColorWheel.RgbToHsv(color, out _, out _, out double value);
        bool prev = _wheelSynced;
        _wheelSynced = true;
        try
        {
            Wheel.SetColor(color);
            BrightnessSlider.Value = Math.Round(value * 100);
            if (ColorBrightnessValue != null) ColorBrightnessValue.Text = $"{(int)Math.Round(BrightnessSlider.Value)}%";
        }
        finally
        {
            _wheelSynced = prev;
        }
    }

    private void Wheel_ColorChanged(object? sender, EventArgs e)
    {
        if (_wheelSynced || Wheel == null || ColorHexBox == null) return;
        string hex = ColorToHex(Wheel.SelectedColor);
        SetHexBoxSilently(hex);
        UpdatePreviewVisual(hex);
        SyncClassicFromHex(hex);
    }

    private void SetHexBoxSilently(string hex)
    {
        if (ColorHexBox == null) return;
        bool prev = _suppressEvents;
        _suppressEvents = true;
        ColorHexBox.Text = hex;
        _suppressEvents = prev;
    }

    private void SyncPickersFromHex(string hex)
    {
        SyncWheelFromHex(hex);
        SyncClassicFromHex(hex);
    }

    private void ApplyColorPickerMode(string mode, bool animate)
    {
        if (ColorWheelTitle == null || WheelPickerPanel == null || ClassicPickerPanel == null) return;
        bool classic = mode == "classic";
        ColorWheelTitle.Text = L.T(classic ? "color.classic.title" : "color.wheel.title");
        ColorWheelDesc.Text = L.T(classic ? "color.classic.desc" : "color.wheel.desc");
        FrameworkElement show = classic ? ClassicPickerPanel : WheelPickerPanel;
        FrameworkElement hide = classic ? WheelPickerPanel : ClassicPickerPanel;
        hide.Visibility = Visibility.Collapsed;
        if (show.Visibility != Visibility.Visible)
        {
            show.Visibility = Visibility.Visible;
            if (animate && _settings.AnimationsEnabled && IsLoaded)
            {
                show.BeginAnimation(OpacityProperty, null);
                var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
                show.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(AnimDurationMs(200))) { EasingFunction = ease });
            }
            else
            {
                show.BeginAnimation(OpacityProperty, null);
                show.Opacity = 1;
            }
        }
    }

    private void ColorPickerMode_Checked(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || sender is not RadioButton button || button.Tag is not string mode) return;
        if (mode is not ("wheel" or "classic")) return;
        if (_settings.ColorPickerMode == mode) return;
        _settings.ColorPickerMode = mode;
        SettingsStore.Save(_settings);
        ApplyColorPickerMode(mode, true);
        string hex = ThemeService.NormalizeHex(ColorHexBox.Text) ?? ThemeService.CurrentAccentHex;
        SyncPickersFromHex(hex);
    }

    private void SyncClassicFromHex(string hex)
    {
        if (Spectrum == null) return;
        Color color = ThemeService.Parse(hex);
        bool prev = _classicSynced;
        _classicSynced = true;
        try
        {
            Spectrum.SetColor(color);
            FillClassicFields(color, null);
            UpdateClassicPreview(hex, color);
        }
        finally
        {
            _classicSynced = prev;
        }
    }

    private void SetClassicBox(TextBox? box, string text, TextBox? skip)
    {
        if (box == null || ReferenceEquals(box, skip)) return;
        if (!string.Equals(box.Text, text, StringComparison.Ordinal)) box.Text = text;
    }

    private void FillClassicFields(Color color, TextBox? skip)
    {
        ColorWheel.RgbToHsv(color, out double h, out double s, out double v);
        int hue = (int)Math.Round(h) % 360;
        int sat = (int)Math.Round(s * 100);
        int val = (int)Math.Round(v * 100);
        SetClassicBox(ClassicHueBox, hue.ToString(), skip);
        SetClassicBox(ClassicSatBox, sat.ToString(), skip);
        SetClassicBox(ClassicValBox, val.ToString(), skip);
        SetClassicBox(ClassicRedBox, color.R.ToString(), skip);
        SetClassicBox(ClassicGreenBox, color.G.ToString(), skip);
        SetClassicBox(ClassicBlueBox, color.B.ToString(), skip);
    }

    private void UpdateClassicPreview(string hex, Color color)
    {
        if (ClassicPreviewSwatch == null) return;
        ClassicPreviewSwatch.Background = new SolidColorBrush(color);
        ClassicPreviewHex.Text = hex;
        ClassicPreviewName.Text = AccentDisplayName(hex);
    }

    private void Spectrum_ColorChanged(object? sender, EventArgs e)
    {
        if (_classicSynced || Spectrum == null || ColorHexBox == null) return;
        Color color = Spectrum.SelectedColor;
        string hex = ColorToHex(color);
        bool prev = _classicSynced;
        _classicSynced = true;
        try
        {
            FillClassicFields(color, null);
        }
        finally
        {
            _classicSynced = prev;
        }
        SetHexBoxSilently(hex);
        UpdatePreviewVisual(hex);
        UpdateClassicPreview(hex, color);
    }

    private static bool TryReadNumericBox(TextBox? box, int min, int max, out int value)
    {
        value = 0;
        if (box == null) return false;
        return int.TryParse(box.Text.Trim(), out value) && value >= min && value <= max;
    }

    private void ClassicHsvBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_classicSynced || Spectrum == null || !IsLoaded) return;
        if (!TryReadNumericBox(ClassicHueBox, 0, 360, out int h)) return;
        if (!TryReadNumericBox(ClassicSatBox, 0, 100, out int s)) return;
        if (!TryReadNumericBox(ClassicValBox, 0, 100, out int v)) return;
        Color color = ColorWheel.FromHsv(h, s / 100.0, v / 100.0);
        string hex = ColorToHex(color);
        bool prev = _classicSynced;
        _classicSynced = true;
        try
        {
            Spectrum.SetHsv(h, s / 100.0, v / 100.0);
            FillClassicFields(color, sender as TextBox);
            SetHexBoxSilently(hex);
            UpdatePreviewVisual(hex);
            UpdateClassicPreview(hex, color);
        }
        finally
        {
            _classicSynced = prev;
        }
    }

    private void ClassicRgbBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_classicSynced || Spectrum == null || !IsLoaded) return;
        if (!TryReadNumericBox(ClassicRedBox, 0, 255, out int r)) return;
        if (!TryReadNumericBox(ClassicGreenBox, 0, 255, out int g)) return;
        if (!TryReadNumericBox(ClassicBlueBox, 0, 255, out int b)) return;
        Color color = Color.FromRgb((byte)r, (byte)g, (byte)b);
        string hex = ColorToHex(color);
        bool prev = _classicSynced;
        _classicSynced = true;
        try
        {
            Spectrum.SetColor(color);
            FillClassicFields(color, sender as TextBox);
            SetHexBoxSilently(hex);
            UpdatePreviewVisual(hex);
            UpdateClassicPreview(hex, color);
        }
        finally
        {
            _classicSynced = prev;
        }
    }

    private void ClassicBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if (Spectrum == null) return;
        SyncClassicFromHex(ColorToHex(Spectrum.SelectedColor));
    }

    private void ClassicBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        ClassicBox_LostFocus(sender, e);
        e.Handled = true;
    }

    private void BrightnessSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (ColorBrightnessValue != null) ColorBrightnessValue.Text = $"{(int)Math.Round(e.NewValue)}%";
        if (_wheelSynced || Wheel == null || !IsLoaded) return;
        Wheel.Brightness = Math.Clamp(e.NewValue / 100.0, 0, 1);
    }

    private void BuildSavedColorButtons()
    {
        if (SavedColorsPanel == null) return;
        SavedColorsPanel.Children.Clear();
        _savedColorButtons.Clear();
        var colors = _settings.SavedColors ?? new List<string>();
        foreach (string hex in colors)
        {
            Color parsed = ThemeService.Parse(hex);
            var button = new Button
            {
                Style = (Style)FindResource("SwatchButton"),
                Background = new SolidColorBrush(parsed),
                Uid = hex,
                ToolTip = hex + "  ·  " + L.T("color.saved.desc")
            };
            System.Windows.Automation.AutomationProperties.SetName(button, hex);
            button.Click += SavedColor_Click;
            button.MouseRightButtonUp += SavedColor_RightClick;
            SavedColorsPanel.Children.Add(button);
            _savedColorButtons.Add(button);
        }
        if (ColorSavedEmpty != null)
        {
            ColorSavedEmpty.Visibility = colors.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        SavedColorsPanel.Visibility = colors.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        UpdateThemeSelection();
    }

    private string AppliedStatus(string hex) => string.Format(L.T("color.applied"), hex);

    private void SavedColor_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Uid is string hex)
        {
            string? normalized = ThemeService.NormalizeHex(hex);
            if (normalized == null) return;
            ApplyAccent(normalized, AppliedStatus(normalized));
        }
    }

    private void SavedColor_RightClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is Button button && button.Uid is string hex)
        {
            string? normalized = ThemeService.NormalizeHex(hex);
            if (normalized == null) return;
            int removed = _settings.SavedColors.RemoveAll(c => string.Equals(c, normalized, StringComparison.OrdinalIgnoreCase));
            if (removed > 0)
            {
                SettingsStore.Save(_settings);
                BuildSavedColorButtons();
                ShowColorStatus(string.Format(L.T("color.savedRemoved"), normalized), false);
            }
            e.Handled = true;
        }
    }

    private void ColorSaveButton_Click(object sender, RoutedEventArgs e) => SaveCurrentColorToSaved();

    private void ClassicAddColor_Click(object sender, RoutedEventArgs e) => SaveCurrentColorToSaved();

    private void ClassicApplyButton_Click(object sender, RoutedEventArgs e) => ApplyColorFromInput();

    private void SaveCurrentColorToSaved()
    {
        string? normalized = ThemeService.NormalizeHex(ColorHexBox.Text);
        if (normalized == null)
        {
            ShowColorStatus(L.T("color.invalid"), true);
            return;
        }
        var saved = _settings.SavedColors ??= new List<string>();
        if (saved.Any(c => string.Equals(c, normalized, StringComparison.OrdinalIgnoreCase)))
        {
            ShowColorStatus(L.T("color.savedExists"), false);
            return;
        }
        if (saved.Count >= 24)
        {
            ShowColorStatus(L.T("color.savedMax"), true);
            return;
        }
        saved.Add(normalized);
        SettingsStore.Save(_settings);
        BuildSavedColorButtons();
        ShowColorStatus(string.Format(L.T("color.savedDone"), normalized), false);
    }

    private void ShowColorStatus(string text, bool error)
    {
        ColorStatusText.Text = text;
        ColorStatusText.SetResourceReference(TextBlock.ForegroundProperty, error ? "DangerBrush" : "TextSecondaryBrush");
        ColorStatusText.Visibility = Visibility.Visible;
    }

    private void ShowThemeStatus(string text, bool error)
    {
        if (ThemeColorStatusText == null) return;
        ThemeColorStatusText.Text = text;
        ThemeColorStatusText.SetResourceReference(TextBlock.ForegroundProperty, error ? "DangerBrush" : "TextSecondaryBrush");
        ThemeColorStatusText.Visibility = Visibility.Visible;
    }

    private void ApplyAccent(string hex, string? status)
    {
        string? normalized = ThemeService.NormalizeHex(hex);
        if (normalized == null) return;
        _settings.AccentColor = normalized == ThemeService.DefaultAccent ? "" : normalized;
        _settings.AccentCustomEnabled = true;
        SettingsStore.Save(_settings);
        ThemeService.Apply(_settings);
        UpdateColorPreview();
        if (status != null) ShowColorStatus(status, false);
    }

    private void ApplyThemeColor(string hex, string? status)
    {
        string? normalized = ThemeService.NormalizeHex(hex);
        if (normalized == null) return;
        _settings.CustomThemeColor = normalized;
        _settings.CustomThemeEnabled = true;
        _settings.ThemeMode = "custom";
        SettingsStore.Save(_settings);
        ThemeService.Apply(_settings);
        UpdateThemeSelection();
        if (status != null) ShowThemeStatus(status, false);
    }

    private void ApplyThemeColorPickerMode(string mode, bool animate)
    {
        if (ThemePickPickerTitle == null || ThemePickWheelPanel == null || ThemePickClassicPanel == null) return;
        bool classic = mode == "classic";
        ThemePickPickerTitle.Text = L.T(classic ? "color.classic.title" : "color.wheel.title");
        ThemePickPickerDesc.Text = L.T(classic ? "color.classic.desc" : "color.wheel.desc");
        FrameworkElement show = classic ? ThemePickClassicPanel : ThemePickWheelPanel;
        FrameworkElement hide = classic ? ThemePickWheelPanel : ThemePickClassicPanel;
        hide.Visibility = Visibility.Collapsed;
        if (show.Visibility != Visibility.Visible)
        {
            show.Visibility = Visibility.Visible;
            if (animate && _settings.AnimationsEnabled && IsLoaded)
            {
                show.BeginAnimation(OpacityProperty, null);
                var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
                show.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(AnimDurationMs(200))) { EasingFunction = ease });
            }
            else
            {
                show.BeginAnimation(OpacityProperty, null);
                show.Opacity = 1;
            }
        }
    }

    private void ThemeColorPickerMode_Checked(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || sender is not RadioButton button || button.Tag is not string mode) return;
        if (mode is not ("wheel" or "classic")) return;
        if (_settings.ThemePickerMode == mode) return;
        _settings.ThemePickerMode = mode;
        SettingsStore.Save(_settings);
        ApplyThemeColorPickerMode(mode, true);
        string hex = ThemeService.NormalizeHex(ThemeHexBox.Text) ?? CurrentThemeEditingHex();
        SyncThemePickersFromHex(hex);
    }

    private void SyncThemeWheelFromHex(string hex)
    {
        if (ThemeWheel == null || ThemeBrightnessSlider == null) return;
        Color color = ThemeService.Parse(hex);
        ColorWheel.RgbToHsv(color, out _, out _, out double value);
        bool prev = _themeWheelSynced;
        _themeWheelSynced = true;
        try
        {
            ThemeWheel.SetColor(color);
            ThemeBrightnessSlider.Value = Math.Round(value * 100);
            if (ThemeBrightnessValue != null) ThemeBrightnessValue.Text = $"{(int)Math.Round(ThemeBrightnessSlider.Value)}%";
        }
        finally
        {
            _themeWheelSynced = prev;
        }
    }

    private void ThemeWheel_ColorChanged(object? sender, EventArgs e)
    {
        if (_themeWheelSynced || ThemeWheel == null || ThemeHexBox == null) return;
        string hex = ColorToHex(ThemeWheel.SelectedColor);
        SetThemeHexBoxSilently(hex);
        UpdateThemePickerPreview(hex);
        SyncThemeClassicFromHex(hex);
    }

    private void SetThemeHexBoxSilently(string hex)
    {
        if (ThemeHexBox == null) return;
        bool prev = _suppressEvents;
        _suppressEvents = true;
        ThemeHexBox.Text = hex;
        _suppressEvents = prev;
    }

    private void SyncThemePickersFromHex(string hex)
    {
        SyncThemeWheelFromHex(hex);
        SyncThemeClassicFromHex(hex);
    }

    private void SyncThemeClassicFromHex(string hex)
    {
        if (ThemeSpectrum == null) return;
        Color color = ThemeService.Parse(hex);
        bool prev = _themeClassicSynced;
        _themeClassicSynced = true;
        try
        {
            ThemeSpectrum.SetColor(color);
            FillThemeClassicFields(color, null);
            UpdateThemePickerPreview(hex);
        }
        finally
        {
            _themeClassicSynced = prev;
        }
    }

    private void FillThemeClassicFields(Color color, TextBox? skip)
    {
        ColorWheel.RgbToHsv(color, out double h, out double s, out double v);
        int hue = (int)Math.Round(h) % 360;
        int sat = (int)Math.Round(s * 100);
        int val = (int)Math.Round(v * 100);
        SetClassicBox(ThemePickHueBox, hue.ToString(), skip);
        SetClassicBox(ThemePickSatBox, sat.ToString(), skip);
        SetClassicBox(ThemePickValBox, val.ToString(), skip);
        SetClassicBox(ThemePickRedBox, color.R.ToString(), skip);
        SetClassicBox(ThemePickGreenBox, color.G.ToString(), skip);
        SetClassicBox(ThemePickBlueBox, color.B.ToString(), skip);
    }

    private void PreviewThemeColorInput()
    {
        string? normalized = ThemeService.NormalizeHex(ThemeHexBox.Text);
        if (normalized == null) return;
        UpdateThemePickerPreview(normalized);
        SyncThemePickersFromHex(normalized);
    }

    private void ThemeHexBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded) return;
        PreviewThemeColorInput();
    }

    private void ThemeHexBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        ApplyThemeFromInput();
        e.Handled = true;
    }

    private void ThemeApplyButton_Click(object sender, RoutedEventArgs e) => ApplyThemeFromInput();

    private void ThemeClassicApplyButton_Click(object sender, RoutedEventArgs e) => ApplyThemeFromInput();

    private void ApplyThemeFromInput()
    {
        string? normalized = ThemeService.NormalizeHex(ThemeHexBox.Text);
        if (normalized == null)
        {
            ShowThemeStatus(L.T("color.invalid"), true);
            return;
        }
        ApplyThemeColor(normalized, string.Format(L.T("color.theme.applied"), normalized));
    }

    private void ThemeSaveButton_Click(object sender, RoutedEventArgs e) => SaveCurrentThemeColor();

    private void ThemeClassicAddButton_Click(object sender, RoutedEventArgs e) => SaveCurrentThemeColor();

    private void SaveCurrentThemeColor()
    {
        string? normalized = ThemeService.NormalizeHex(ThemeHexBox.Text);
        if (normalized == null)
        {
            ShowThemeStatus(L.T("color.invalid"), true);
            return;
        }
        var saved = _settings.SavedThemeColors ??= new List<string>();
        if (saved.Any(c => string.Equals(c, normalized, StringComparison.OrdinalIgnoreCase)))
        {
            ShowThemeStatus(L.T("color.savedExists"), false);
            return;
        }
        if (saved.Count >= 24)
        {
            ShowThemeStatus(L.T("color.savedMax"), true);
            return;
        }
        saved.Add(normalized);
        SettingsStore.Save(_settings);
        BuildThemeCustomSavedButtons();
        ShowThemeStatus(string.Format(L.T("color.savedDone"), normalized), false);
    }

    private void ThemeResetButton_Click(object sender, RoutedEventArgs e)
    {
        _settings.CustomThemeColor = ThemeColorPresets.DefaultHex;
        _settings.CustomThemeEnabled = true;
        _settings.ThemeMode = "custom";
        SettingsStore.Save(_settings);
        ThemeService.Apply(_settings);
        UpdateThemeSelection();
        ShowThemeStatus(string.Format(L.T("color.theme.resetDone"), ThemeColorPresets.DefaultHex), false);
    }

    private void ThemeColorSwatch_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Uid is string hex)
        {
            string? normalized = ThemeService.NormalizeHex(hex);
            if (normalized == null) return;
            ApplyThemeColor(normalized, string.Format(L.T("color.theme.applied"), normalized));
        }
    }

    private void ThemeSpectrum_ColorChanged(object? sender, EventArgs e)
    {
        if (_themeClassicSynced || ThemeSpectrum == null || ThemeHexBox == null) return;
        Color color = ThemeSpectrum.SelectedColor;
        string hex = ColorToHex(color);
        bool prev = _themeClassicSynced;
        _themeClassicSynced = true;
        try
        {
            FillThemeClassicFields(color, null);
            SetThemeHexBoxSilently(hex);
            UpdateThemePickerPreview(hex);
        }
        finally
        {
            _themeClassicSynced = prev;
        }
    }

    private void ThemeClassicHsvBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_themeClassicSynced || ThemeSpectrum == null || !IsLoaded) return;
        if (!TryReadNumericBox(ThemePickHueBox, 0, 360, out int h)) return;
        if (!TryReadNumericBox(ThemePickSatBox, 0, 100, out int s)) return;
        if (!TryReadNumericBox(ThemePickValBox, 0, 100, out int v)) return;
        Color color = ColorWheel.FromHsv(h, s / 100.0, v / 100.0);
        string hex = ColorToHex(color);
        bool prev = _themeClassicSynced;
        _themeClassicSynced = true;
        try
        {
            ThemeSpectrum.SetHsv(h, s / 100.0, v / 100.0);
            FillThemeClassicFields(color, sender as TextBox);
            SetThemeHexBoxSilently(hex);
            UpdateThemePickerPreview(hex);
        }
        finally
        {
            _themeClassicSynced = prev;
        }
    }

    private void ThemeClassicRgbBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_themeClassicSynced || ThemeSpectrum == null || !IsLoaded) return;
        if (!TryReadNumericBox(ThemePickRedBox, 0, 255, out int r)) return;
        if (!TryReadNumericBox(ThemePickGreenBox, 0, 255, out int g)) return;
        if (!TryReadNumericBox(ThemePickBlueBox, 0, 255, out int b)) return;
        Color color = Color.FromRgb((byte)r, (byte)g, (byte)b);
        string hex = ColorToHex(color);
        bool prev = _themeClassicSynced;
        _themeClassicSynced = true;
        try
        {
            ThemeSpectrum.SetColor(color);
            FillThemeClassicFields(color, sender as TextBox);
            SetThemeHexBoxSilently(hex);
            UpdateThemePickerPreview(hex);
        }
        finally
        {
            _themeClassicSynced = prev;
        }
    }

    private void ThemeClassicBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if (ThemeSpectrum == null) return;
        SyncThemeClassicFromHex(ColorToHex(ThemeSpectrum.SelectedColor));
    }

    private void ThemeClassicBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        ThemeClassicBox_LostFocus(sender, e);
        e.Handled = true;
    }

    private void ThemeBrightnessSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (ThemeBrightnessValue != null) ThemeBrightnessValue.Text = $"{(int)Math.Round(e.NewValue)}%";
        if (_themeWheelSynced || ThemeWheel == null || !IsLoaded) return;
        ThemeWheel.Brightness = Math.Clamp(e.NewValue / 100.0, 0, 1);
    }

    private void ThemeSavedColor_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Uid is string hex)
        {
            string? normalized = ThemeService.NormalizeHex(hex);
            if (normalized != null) ApplyThemeColor(normalized, string.Format(L.T("color.theme.applied"), normalized));
        }
    }

    private void ThemeSavedColor_RightClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is Button button && button.Uid is string hex)
        {
            string? normalized = ThemeService.NormalizeHex(hex);
            if (normalized != null && _settings.SavedThemeColors.RemoveAll(c => string.Equals(c, normalized, StringComparison.OrdinalIgnoreCase)) > 0)
            {
                SettingsStore.Save(_settings);
                BuildThemeCustomSavedButtons();
                ShowThemeStatus(string.Format(L.T("color.savedRemoved"), normalized), false);
            }
            e.Handled = true;
        }
    }

    private void SyncCornerUi()
    {
        if (WindowCornerToggle == null) return;
        bool win = _settings.WindowCornerEnabled;
        bool card = win && _settings.CardRoundingEnabled;
        int radius = Math.Clamp(_settings.CornerRadius, ThemeService.MinCornerRadius, ThemeService.MaxCornerRadius);
        bool prev = _suppressEvents;
        _suppressEvents = true;
        WindowCornerToggle.IsChecked = win;
        CardCornerToggle.IsChecked = card;
        ThemeCornerSlider.Value = radius;
        if (!win) _cardCornerExpanded = false;
        CardCornerSection.Visibility = win ? Visibility.Visible : Visibility.Collapsed;
        CardCornerBody.Visibility = _cardCornerExpanded ? Visibility.Visible : Visibility.Collapsed;
        CardCornerChevronRotate.BeginAnimation(RotateTransform.AngleProperty, null);
        CardCornerChevronRotate.Angle = _cardCornerExpanded ? 0 : -90;
        _suppressEvents = prev;
        WindowCornerToggleState.Text = L.T(win ? "state.on" : "state.off");
        ThemeCornerValue.Text = radius + " px";
        WindowCornerSliderRow.IsEnabled = win;
        ThemeCornerSlider.IsEnabled = win;
        WindowCornerSliderRow.Opacity = win ? 1 : 0.45;
    }

    private void WindowCornerToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _settings == null || WindowCornerToggle == null) return;
        bool value = WindowCornerToggle.IsChecked == true;
        if (_settings.WindowCornerEnabled == value) return;
        _settings.WindowCornerEnabled = value;
        if (!value)
        {
            _settings.CardRoundingEnabled = false;
            _cardCornerExpanded = false;
            _cornerExpanded = false;
        }
        SettingsStore.Save(_settings);
        ThemeService.ApplyCornerRadius(_settings.CornerRadius, _settings.WindowCornerEnabled, _settings.CardRoundingEnabled);
        SyncCornerUi();
        SyncFoldUi();
        UpdateWindowShape();
    }

    private void CardCornerToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _settings == null || CardCornerToggle == null) return;
        bool value = CardCornerToggle.IsChecked == true;
        if (!_settings.WindowCornerEnabled)
        {
            if (value) SyncCornerUi();
            return;
        }
        if (_settings.CardRoundingEnabled == value) return;
        _settings.CardRoundingEnabled = value;
        SettingsStore.Save(_settings);
        ThemeService.ApplyCornerRadius(_settings.CornerRadius, _settings.WindowCornerEnabled, _settings.CardRoundingEnabled);
        SyncCornerUi();
    }

    private void CardCornerExpandButton_Click(object sender, RoutedEventArgs e)
    {
        if (_settings == null || !_settings.WindowCornerEnabled) return;
        _cardCornerExpanded = !_cardCornerExpanded;
        CardCornerBody.Visibility = _cardCornerExpanded ? Visibility.Visible : Visibility.Collapsed;
        AnimateChevron(CardCornerChevronRotate, _cardCornerExpanded, _settings.AnimationsEnabled && IsLoaded);
    }

    private void CornerExpandButton_Click(object sender, RoutedEventArgs e)
    {
        if (_settings == null || !_settings.WindowCornerEnabled) return;
        _cornerExpanded = !_cornerExpanded;
        SyncFoldUi();
        AnimateChevron(CornerChevronRotate, _cornerExpanded, _settings.AnimationsEnabled && IsLoaded);
    }

    private void ThemeCornerSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (ThemeCornerValue != null) ThemeCornerValue.Text = $"{(int)Math.Round(e.NewValue)} px";
        if (_suppressEvents || !IsLoaded || _settings == null) return;
        if (!_settings.WindowCornerEnabled) return;
        int value = Math.Clamp((int)Math.Round(e.NewValue), ThemeService.MinCornerRadius, ThemeService.MaxCornerRadius);
        if (_settings.CornerRadius == value) return;
        _settings.CornerRadius = value;
        SettingsStore.Save(_settings);
        ThemeService.ApplyCornerRadius(value, _settings.WindowCornerEnabled, _settings.CardRoundingEnabled);
        UpdateWindowShape();
    }

    private void ThemeMode_Checked(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || sender is not RadioButton button || button.Tag is not string mode) return;
        if (mode is not ("dark" or "light" or "system")) return;
        if (!_settings.CustomThemeEnabled && _settings.ThemeMode == mode && _settings.ThemeStandardMode == mode) return;
        _settings.CustomThemeEnabled = false;
        _customThemeExpanded = false;
        _settings.ThemeStandardMode = mode;
        _settings.ThemeMode = mode;
        SettingsStore.Save(_settings);
        ThemeService.Apply(_settings);
    }

    private void CustomThemeToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _settings == null || CustomThemeToggle == null) return;
        bool value = CustomThemeToggle.IsChecked == true;
        if (_settings.CustomThemeEnabled == value) return;
        _settings.CustomThemeEnabled = value;
        if (value)
        {
            _settings.ThemeMode = "custom";
            _customThemeExpanded = true;
        }
        else
        {
            _customThemeExpanded = false;
            _settings.ThemeMode = _settings.ThemeStandardMode is "light" or "system" ? _settings.ThemeStandardMode : "dark";
        }
        SettingsStore.Save(_settings);
        ThemeService.Apply(_settings);
    }

    private void CustomThemeExpandButton_Click(object sender, RoutedEventArgs e)
    {
        if (_settings == null || !_settings.CustomThemeEnabled) return;
        _customThemeExpanded = !_customThemeExpanded;
        SyncFoldUi();
        AnimateChevron(CustomThemeChevronRotate, _customThemeExpanded, _settings.AnimationsEnabled && IsLoaded);
    }

    private void AppIconMode_Checked(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || sender is not RadioButton button || button.Tag is not string mode) return;
        if (mode is not ("theme" or "accent" or "brand" or "custom")) return;
        if (_settings.AppIconColorMode == mode && _settings.AppIconCustomEnabled) return;
        _settings.AppIconColorMode = mode;
        _settings.AppIconCustomEnabled = true;
        if (mode == "custom") SyncIconColorPickerUi();
        SettingsStore.Save(_settings);
        ThemeService.Apply(_settings);
    }

    private void AppIconCustomToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _settings == null || AppIconCustomToggle == null) return;
        bool value = AppIconCustomToggle.IsChecked == true;
        if (_settings.AppIconCustomEnabled == value) return;
        _settings.AppIconCustomEnabled = value;
        _appIconExpanded = value;
        SettingsStore.Save(_settings);
        ThemeService.Apply(_settings);
    }

    private void AppIconExpandButton_Click(object sender, RoutedEventArgs e)
    {
        if (_settings == null || !_settings.AppIconCustomEnabled) return;
        _appIconExpanded = !_appIconExpanded;
        SyncFoldUi();
        AnimateChevron(AppIconChevronRotate, _appIconExpanded, _settings.AnimationsEnabled && IsLoaded);
    }

    private void UiScaleOption_Checked(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _settings == null || sender is not RadioButton button || button.Tag is not string tag) return;
        if (!double.TryParse(tag, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double scale)) return;
        scale = NormalizeUiScale(scale);
        if (!_settings.UiScaleEnabled)
        {
            _settings.UiScaleEnabled = true;
        }
        if (Math.Abs(_settings.UiScale - scale) < 0.0001)
        {
            SettingsStore.Save(_settings);
            ApplyUiScale(scale, false);
            return;
        }
        _settings.UiScale = scale;
        SettingsStore.Save(_settings);
        ApplyUiScale(scale, true);
    }

    private void UiScaleToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _settings == null || UiScaleToggle == null) return;
        bool value = UiScaleToggle.IsChecked == true;
        if (_settings.UiScaleEnabled == value) return;
        _settings.UiScaleEnabled = value;
        _uiScaleExpanded = value;
        SettingsStore.Save(_settings);
        ApplyUiScale(value ? NormalizeUiScale(_settings.UiScale) : 1.0, true);
        SyncFoldUi();
    }

    private void UiScaleExpandButton_Click(object sender, RoutedEventArgs e)
    {
        if (_settings == null || !_settings.UiScaleEnabled) return;
        _uiScaleExpanded = !_uiScaleExpanded;
        SyncFoldUi();
        AnimateChevron(UiScaleChevronRotate, _uiScaleExpanded, _settings.AnimationsEnabled && IsLoaded);
    }

    private void AccentCustomToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || _settings == null || AccentCustomToggle == null) return;
        bool value = AccentCustomToggle.IsChecked == true;
        if (_settings.AccentCustomEnabled == value) return;
        _settings.AccentCustomEnabled = value;
        _accentExpanded = value;
        SettingsStore.Save(_settings);
        ThemeService.Apply(_settings);
    }

    private void AccentExpandButton_Click(object sender, RoutedEventArgs e)
    {
        if (_settings == null || !_settings.AccentCustomEnabled) return;
        _accentExpanded = !_accentExpanded;
        SyncFoldUi();
        AnimateChevron(AccentChevronRotate, _accentExpanded, _settings.AnimationsEnabled && IsLoaded);
    }

    private void AnimationExpandButton_Click(object sender, RoutedEventArgs e)
    {
        if (_settings == null || !_settings.AnimationsEnabled) return;
        _animationExpanded = !_animationExpanded;
        SyncFoldUi();
        AnimateChevron(AnimationChevronRotate, _animationExpanded, _settings.AnimationsEnabled && IsLoaded);
    }

    private void ThemePreset_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Uid is string hex)
        {
            ApplyThemeColor(hex, string.Format(L.T("color.theme.applied"), hex));
        }
    }

    private void ColorSwatch_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Uid is string hex)
        {
            string? normalized = ThemeService.NormalizeHex(hex);
            if (normalized == null) return;
            ApplyAccent(normalized, AppliedStatus(normalized));
        }
    }

    private void ColorApplyButton_Click(object sender, RoutedEventArgs e) => ApplyColorFromInput();

    private void ColorHexBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ApplyColorFromInput();
            e.Handled = true;
        }
    }

    private void ApplyColorFromInput()
    {
        string? normalized = ThemeService.NormalizeHex(ColorHexBox.Text);
        if (normalized == null)
        {
            ShowColorStatus(L.T("color.invalid"), true);
            return;
        }
        ApplyAccent(normalized, AppliedStatus(normalized));
    }

    private void ColorResetButton_Click(object sender, RoutedEventArgs e)
    {
        _settings.AccentColor = "";
        SettingsStore.Save(_settings);
        ThemeService.Apply(_settings);
        UpdateColorPreview();
        ShowColorStatus(string.Format(L.T("color.resetDone"), ThemeService.DefaultAccent), false);
    }

    private void ColorHexBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded) return;
        PreviewColorInput();
    }

    private void AnimationToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded) return;
        bool value = AnimationToggle.IsChecked == true;
        if (_settings.AnimationsEnabled == value) return;
        _settings.AnimationsEnabled = value;
        if (!value) _animationExpanded = false;
        SettingsStore.Save(_settings);
        SyncFoldUi();
        if (value) StartGlowAnimation(); else StopGlowAnimation();
    }

    private void StartupAnimationToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded) return;
        bool value = StartupAnimationToggle.IsChecked == true;
        if (_settings.StartupAnimation == value) return;
        _settings.StartupAnimation = value;
        SettingsStore.Save(_settings);
        AnimationStartupState.Text = L.T(value ? "state.onSentence" : "state.offSentence");
    }

    private void AnimSpeed_Checked(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || sender is not RadioButton button || button.Tag is not string speed) return;
        if (speed is not ("slow" or "normal" or "fast")) return;
        if (_settings.AnimationSpeed == speed) return;
        _settings.AnimationSpeed = speed;
        SettingsStore.Save(_settings);
    }

    private void AnimTrans_Checked(object sender, RoutedEventArgs e)
    {
        if (_suppressEvents || !IsLoaded || sender is not RadioButton button || button.Tag is not string transition) return;
        if (transition is not ("slide" or "fade" or "zoom" or "none")) return;
        if (_settings.PageTransition == transition) return;
        _settings.PageTransition = transition;
        SettingsStore.Save(_settings);
    }

    private void OnThemeChanged()
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.BeginInvoke(new Action(OnThemeChanged));
            return;
        }
        ApplyWindowTheme();
        if (!_settings.AnimationsEnabled)
        {
            StopGlowAnimation();
        }
        else
        {
            StartGlowAnimation();
        }
        SyncAppearanceUi();
        Wheel?.InvalidateVisual();
        Spectrum?.InvalidateVisual();
        ThemeWheel?.InvalidateVisual();
        ThemeSpectrum?.InvalidateVisual();
        UpdateWindowIcon();
        UpdateWindowShape();
    }

    private void OnSystemPreferenceChanged(object sender, Microsoft.Win32.UserPreferenceChangedEventArgs e)
    {
        if (_settings.ThemeMode != "system") return;
        Dispatcher.BeginInvoke(new Action(() => ThemeService.Apply(_settings)));
    }

    private void StartGlowAnimation()
    {
        double max = ThemeService.IsLight ? 0.55 : 0.95;
        double min = max * 0.62;
        var ease = new SineEase { EasingMode = EasingMode.EaseInOut };
        GlowTop.BeginAnimation(OpacityProperty, new DoubleAnimation
        {
            From = min,
            To = max,
            Duration = TimeSpan.FromSeconds(5),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = ease
        });
        GlowBottom.BeginAnimation(OpacityProperty, new DoubleAnimation
        {
            From = max,
            To = min,
            Duration = TimeSpan.FromSeconds(6.5),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = ease
        });
        StartStatusPulse();
    }

    private void StopGlowAnimation()
    {
        GlowTop.BeginAnimation(OpacityProperty, null);
        GlowBottom.BeginAnimation(OpacityProperty, null);
        double max = ThemeService.IsLight ? 0.55 : 0.95;
        GlowTop.Opacity = max;
        GlowBottom.Opacity = max;
        StopStatusPulse();
    }

    private void StartStatusPulse()
    {
        if (SpotifyDot == null || SpicetifyDot == null || ExtensionDot == null || ConfigDot == null) return;
        var dots = new[] { SpotifyDot, SpicetifyDot, ExtensionDot, ConfigDot };
        double[] delays = { 0, 0.42, 0.84, 1.26 };
        var ease = new SineEase { EasingMode = EasingMode.EaseInOut };
        for (int i = 0; i < dots.Length; i++)
        {
            dots[i].BeginAnimation(OpacityProperty, null);
            dots[i].Opacity = 1;
            dots[i].BeginAnimation(OpacityProperty, new DoubleAnimation
            {
                From = 1,
                To = 0.45,
                Duration = TimeSpan.FromSeconds(1.8),
                BeginTime = TimeSpan.FromSeconds(delays[i]),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = ease
            });
        }
    }

    private void StopStatusPulse()
    {
        if (SpotifyDot == null || SpicetifyDot == null || ExtensionDot == null || ConfigDot == null) return;
        foreach (var dot in new[] { SpotifyDot, SpicetifyDot, ExtensionDot, ConfigDot })
        {
            dot.BeginAnimation(OpacityProperty, null);
            dot.Opacity = 1;
        }
    }

    private double AnimDurationMs(double baseMs)
    {
        if (!_settings.AnimationsEnabled) return 0;
        double factor = _settings.AnimationSpeed switch
        {
            "slow" => 1.7,
            "fast" => 0.55,
            _ => 1.0
        };
        return baseMs * factor;
    }

    private void PlayPageTransition(FrameworkElement page)
    {
        var group = new TransformGroup();
        var scale = new ScaleTransform(1, 1);
        var translate = new TranslateTransform(0, 0);
        group.Children.Add(scale);
        group.Children.Add(translate);
        page.RenderTransform = group;
        page.RenderTransformOrigin = new Point(0.5, 0.25);
        string transition = _settings.PageTransition;
        double ms = AnimDurationMs(340);
        if (ms <= 0 || transition == "none")
        {
            page.BeginAnimation(OpacityProperty, null);
            page.Opacity = 1;
            return;
        }
        var duration = TimeSpan.FromMilliseconds(ms);
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        page.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, duration) { EasingFunction = ease });
        if (transition == "slide")
        {
            translate.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(30, 0, duration) { EasingFunction = ease });
            translate.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(6, 0, duration) { EasingFunction = ease });
        }
        else if (transition == "zoom")
        {
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.972, 1, duration) { EasingFunction = ease });
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.972, 1, duration) { EasingFunction = ease });
        }
    }

    private void Card_MouseEnter(object sender, MouseEventArgs e)
    {
        if (!_settings.AnimationsEnabled || sender is not Border border || _cardBorderStyle == null) return;
        if (!ReferenceEquals(border.Style, _cardBorderStyle)) return;
        AnimateCardLift(border, -3);
    }

    private void Card_MouseLeave(object sender, MouseEventArgs e)
    {
        if (sender is not Border border || _cardBorderStyle == null) return;
        if (!ReferenceEquals(border.Style, _cardBorderStyle)) return;
        AnimateCardLift(border, 0);
    }

    private void AnimateCardLift(Border border, double targetY)
    {
        if (!_settings.AnimationsEnabled && targetY != 0)
        {
            return;
        }
        double current = border.RenderTransform is TranslateTransform existing ? existing.Y : 0;
        var transform = new TranslateTransform(current, 0);
        border.RenderTransform = transform;
        if (!_settings.AnimationsEnabled || AnimDurationMs(150) <= 0)
        {
            transform.Y = targetY;
            return;
        }
        transform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(targetY, TimeSpan.FromMilliseconds(AnimDurationMs(160)))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        });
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