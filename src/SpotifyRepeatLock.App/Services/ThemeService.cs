using System.Windows;
using System.Windows.Media;

namespace SpotifyRepeatLock.Services;

public static class ThemeService
{
    public const string DefaultAccent = "#1ED760";

    private static readonly Dictionary<string, string[]> Palette = new()
    {
        ["BgBrush"] = new[] { "#0B0E11", "#F3F5F8" },
        ["TitleBarBrush"] = new[] { "#0D1014", "#FFFFFF" },
        ["SidebarBrush"] = new[] { "#0E1216", "#F7F9FB" },
        ["CardBrush"] = new[] { "#14191F", "#FFFFFF" },
        ["CardBorderBrush"] = new[] { "#232C36", "#E2E8EF" },
        ["TextPrimaryBrush"] = new[] { "#F5F8FB", "#111922" },
        ["TextSecondaryBrush"] = new[] { "#A3B0BD", "#4A5A6A" },
        ["TextMutedBrush"] = new[] { "#8492A1", "#6D7C8C" },
        ["DangerBrush"] = new[] { "#FF7B7B", "#D14343" },
        ["WarningBrush"] = new[] { "#FFB86B", "#B45309" },
        ["BorderSubtleBrush"] = new[] { "#1A2027", "#E4E9EF" },
        ["PanelBrush"] = new[] { "#12171D", "#FFFFFF" },
        ["PanelBorderBrush"] = new[] { "#202831", "#E1E7ED" },
        ["InsetBrush"] = new[] { "#10151A", "#F2F5F8" },
        ["InsetBorderBrush"] = new[] { "#1F2832", "#E1E7EE" },
        ["InsetDeepBrush"] = new[] { "#0C1014", "#F5F7FA" },
        ["InsetDeepBorderBrush"] = new[] { "#1C242D", "#E1E7EE" },
        ["InputBgBrush"] = new[] { "#11171D", "#FFFFFF" },
        ["InputBorderBrush"] = new[] { "#26313D", "#D3DBE4" },
        ["InputHoverBorderBrush"] = new[] { "#3B4B5C", "#A5B3C2" },
        ["NeutralBgBrush"] = new[] { "#1A2129", "#EDF1F5" },
        ["NeutralBorderBrush"] = new[] { "#2B3541", "#D6DEE7" },
        ["PopupBorderBrush"] = new[] { "#354250", "#C9D4DF" },
        ["InfoBrush"] = new[] { "#8FD7FF", "#1E6FD9" },
        ["InfoSoftBrush"] = new[] { "#1A2430", "#E7F0FC" },
        ["ApplyBarBg"] = new[] { "#101B15", "#F0FAF4" },
        ["ApplyBarBorder"] = new[] { "#1E3A2A", "#BEE5CF" },
        ["ApplyHintBrush"] = new[] { "#A7D7B9", "#256B45" },
        ["SubButtonForeground"] = new[] { "#E7EDF3", "#1C2733" },
        ["SubButtonBg"] = new[] { "#1A2129", "#FFFFFF" },
        ["SubButtonBorder"] = new[] { "#2D3743", "#D2DBE5" },
        ["SubButtonHoverBg"] = new[] { "#222B35", "#EEF3F8" },
        ["SubButtonHoverBorder"] = new[] { "#3A4756", "#A9B7C6" },
        ["SubButtonPressedBg"] = new[] { "#141A20", "#E2E9F0" },
        ["GhostHoverBg"] = new[] { "#1A2129", "#E8EEF5" },
        ["GhostPressedBg"] = new[] { "#12171D", "#DDE6EE" },
        ["IconButtonForeground"] = new[] { "#AAB5C0", "#536273" },
        ["IconButtonHoverBg"] = new[] { "#1A2028", "#E8EEF5" },
        ["IconButtonPressedBg"] = new[] { "#12171D", "#DCE5ED" },
        ["NavHoverBg"] = new[] { "#151B22", "#EAF0F6" },
        ["SegmentBg"] = new[] { "#161C23", "#F5F7FA" },
        ["SegmentBorder"] = new[] { "#2A333E", "#D4DCE5" },
        ["SegmentHoverBorder"] = new[] { "#3B4958", "#A5B3C2" },
        ["SegmentCheckedFg"] = new[] { "#F4F7FA", "#121A22" },
        ["LangCardBg"] = new[] { "#13181E", "#FFFFFF" },
        ["LangCardBorder"] = new[] { "#252E38", "#DCE3EB" },
        ["LangCardHoverBg"] = new[] { "#161C23", "#F7FAFC" },
        ["LangCardHoverBorder"] = new[] { "#3D4B5A", "#A5B3C2" },
        ["SwitchTrackOff"] = new[] { "#28313B", "#C9D3DE" },
        ["SwitchThumb"] = new[] { "#FFFFFF", "#FFFFFF" },
        ["ScrollThumbBrush"] = new[] { "#313C49", "#C2CDD9" },
        ["ListBg"] = new[] { "#0D1217", "#FFFFFF" },
        ["ListItemHoverBg"] = new[] { "#18212B", "#EEF3F8" },
        ["PickerTileBg"] = new[] { "#141A21", "#FFFFFF" },
        ["PickerTileBorder"] = new[] { "#222C36", "#DBE2EA" },
        ["PickerTileHoverBg"] = new[] { "#1D2731", "#EEF3F8" },
        ["PickerTileHoverBorder"] = new[] { "#3D4D5E", "#A5B3C2" },
        ["PickerTilePressedBg"] = new[] { "#0F141A", "#E7EDF4" },
        ["PickerButtonHoverBg"] = new[] { "#151D25", "#EEF3F8" },
        ["PickerButtonPressedBg"] = new[] { "#0E141A", "#E6EDF4" },
        ["LogTextBrush"] = new[] { "#9FB0C0", "#47586A" },
        ["DangerTextBrush"] = new[] { "#FF9A9A", "#C53A3A" },
        ["DangerButtonBg"] = new[] { "#29171A", "#FDEDED" },
        ["DangerButtonBorder"] = new[] { "#4B252B", "#F2C4C4" },
        ["DangerButtonHoverBg"] = new[] { "#3A1D22", "#FBDDDD" },
        ["DangerButtonHoverBorder"] = new[] { "#6A323B", "#E8A6A6" },
        ["DangerButtonPressedBg"] = new[] { "#221215", "#F6D2D2" }
    };

    private static readonly Dictionary<string, double> CustomSurfaceTints = new()
    {
        ["BgBrush"] = 0.25,
        ["TitleBarBrush"] = 0.22,
        ["SidebarBrush"] = 0.24,
        ["CardBrush"] = 0.18,
        ["CardBorderBrush"] = 0.26,
        ["BorderSubtleBrush"] = 0.20,
        ["PanelBrush"] = 0.18,
        ["PanelBorderBrush"] = 0.24,
        ["InsetBrush"] = 0.18,
        ["InsetBorderBrush"] = 0.24,
        ["InsetDeepBrush"] = 0.18,
        ["InsetDeepBorderBrush"] = 0.24,
        ["InputBgBrush"] = 0.18,
        ["InputBorderBrush"] = 0.25,
        ["InputHoverBorderBrush"] = 0.32,
        ["NeutralBgBrush"] = 0.18,
        ["NeutralBorderBrush"] = 0.24,
        ["PopupBorderBrush"] = 0.28,
        ["ApplyBarBg"] = 0.18,
        ["ApplyBarBorder"] = 0.26,
        ["ApplyHintBrush"] = 0.16,
        ["SubButtonBg"] = 0.16,
        ["SubButtonBorder"] = 0.24,
        ["SubButtonHoverBg"] = 0.20,
        ["SubButtonHoverBorder"] = 0.28,
        ["SubButtonPressedBg"] = 0.14,
        ["SubButtonForeground"] = 0.06,
        ["GhostHoverBg"] = 0.18,
        ["GhostPressedBg"] = 0.14,
        ["IconButtonHoverBg"] = 0.18,
        ["IconButtonPressedBg"] = 0.14,
        ["NavHoverBg"] = 0.20,
        ["SegmentBg"] = 0.16,
        ["SegmentBorder"] = 0.26,
        ["SegmentHoverBorder"] = 0.34,
        ["SegmentCheckedFg"] = 0.05,
        ["LangCardBg"] = 0.16,
        ["LangCardBorder"] = 0.24,
        ["LangCardHoverBg"] = 0.20,
        ["LangCardHoverBorder"] = 0.30,
        ["ListBg"] = 0.16,
        ["ListItemHoverBg"] = 0.20,
        ["PickerTileBg"] = 0.16,
        ["PickerTileBorder"] = 0.24,
        ["PickerTileHoverBg"] = 0.20,
        ["PickerTileHoverBorder"] = 0.30,
        ["PickerTilePressedBg"] = 0.14,
        ["PickerButtonHoverBg"] = 0.18,
        ["PickerButtonPressedBg"] = 0.14,
        ["LogTextBrush"] = 0.12,
        ["ScrollThumbBrush"] = 0.24,
        ["SwitchTrackOff"] = 0.22,
        ["TextPrimaryBrush"] = 0.05,
        ["TextSecondaryBrush"] = 0.08,
        ["TextMutedBrush"] = 0.08
    };

    public const int DefaultCornerRadius = 16;
    public const int MinCornerRadius = 4;
    public const int MaxCornerRadius = 28;

    private static readonly Dictionary<string, Color> ActiveColors = new();
    private static bool _isLight;
    private static bool _isCustom;
    private static string _accentHex = DefaultAccent;
    private static string _mode = "dark";
    private static string _themeColorHex = ThemeColorPresets.DefaultHex;
    private static int _cornerRadius = DefaultCornerRadius;
    private static bool _windowCornerEnabled = true;
    private static bool _cardRoundingEnabled;

    public static bool IsLight => _isLight;
    public static bool IsCustomMode => _isCustom;
    public static string CurrentAccentHex => _accentHex;
    public static string CurrentThemeColorHex => _themeColorHex;
    public static string CurrentMode => _mode;
    public static int CurrentCornerRadius => _cornerRadius;
    public static bool CurrentWindowCornerEnabled => _windowCornerEnabled;
    public static bool CurrentCardRoundingEnabled => _cardRoundingEnabled;
    public static int CurrentWindowRadius => _windowCornerEnabled ? _cornerRadius : 0;

    public static event Action? ThemeChanged;

    public static void Apply(AppSettings settings)
    {
        _mode = settings.CustomThemeEnabled ? "custom" : (settings.ThemeStandardMode is "light" or "system" ? settings.ThemeStandardMode : "dark");
        _isCustom = _mode == "custom";
        _accentHex = settings.AccentCustomEnabled ? (NormalizeHex(settings.AccentColor) ?? DefaultAccent) : DefaultAccent;
        _themeColorHex = ThemeColorPresets.Normalize(settings.CustomThemeColor);
        Color themeColor = Parse(_themeColorHex);
        if (_isCustom) _isLight = RelativeLuminance(themeColor) >= 0.42;
        else _isLight = _mode == "light" || (_mode == "system" && IsSystemLight());

        var resources = Application.Current?.Resources;
        if (resources == null) return;

        ActiveColors.Clear();
        double tintScale = _isLight ? 1.15 : 0.92;
        foreach (var pair in Palette)
        {
            Color color = Parse(pair.Value[_isLight ? 1 : 0]);
            if (_isCustom && CustomSurfaceTints.TryGetValue(pair.Key, out double amount))
            {
                color = Mix(color, themeColor, Math.Clamp(amount * tintScale, 0, 0.62));
            }
            ActiveColors[pair.Key] = color;
            resources[pair.Key] = new SolidColorBrush(color);
        }

        Color accent = Parse(_accentHex);
        Color card = ActiveColors["CardBrush"];
        Color bg = ActiveColors["BgBrush"];
        Color textOnAccent = RelativeLuminance(accent) > 0.42 ? Color.FromRgb(6, 20, 12) : Colors.White;
        Color accentText = _isLight ? DarkenUntil(accent, 0.30) : LightenUntil(accent, 0.34);

        resources["BgBrush"] = MakeLinear(new Point(0, 0), new Point(1, 1),
            _isLight ? Mix(bg, Colors.White, 0.35) : Mix(bg, Colors.White, 0.035),
            _isLight ? Mix(bg, Colors.Black, 0.025) : Mix(bg, Colors.Black, 0.14));
        resources["TitleBarBrush"] = MakeLinear(new Point(0, 0), new Point(1, 0),
            _isLight ? Mix(ActiveColors["TitleBarBrush"], Colors.White, 0.4) : Mix(ActiveColors["TitleBarBrush"], Colors.White, 0.04),
            _isLight ? Mix(ActiveColors["TitleBarBrush"], Colors.Black, 0.01) : Mix(ActiveColors["TitleBarBrush"], Colors.Black, 0.10));
        resources["SidebarBrush"] = MakeLinear(new Point(0, 0), new Point(0, 1),
            _isLight ? Mix(ActiveColors["SidebarBrush"], Colors.White, 0.5) : Mix(ActiveColors["SidebarBrush"], Colors.White, 0.03),
            _isLight ? Mix(ActiveColors["SidebarBrush"], Colors.Black, 0.03) : Mix(ActiveColors["SidebarBrush"], Colors.Black, 0.14));
        resources["CardBrush"] = MakeLinear(new Point(0, 0), new Point(0, 1),
            _isLight ? Mix(ActiveColors["CardBrush"], Colors.White, 0.6) : Mix(ActiveColors["CardBrush"], Colors.White, 0.035),
            _isLight ? Mix(ActiveColors["CardBrush"], Colors.Black, 0.015) : Mix(ActiveColors["CardBrush"], Colors.Black, 0.08));
        resources["CardBorderBrush"] = MakeLinear(new Point(0, 0), new Point(1, 1),
            _isLight ? Mix(ActiveColors["CardBorderBrush"], Colors.White, 0.65) : Mix(ActiveColors["CardBorderBrush"], Colors.White, 0.10),
            _isLight ? Mix(ActiveColors["CardBorderBrush"], Colors.Black, 0.02) : Mix(ActiveColors["CardBorderBrush"], Colors.Black, 0.12));
        resources["PanelBrush"] = MakeLinear(new Point(0, 0), new Point(0, 1),
            _isLight ? Mix(ActiveColors["PanelBrush"], Colors.White, 0.5) : Mix(ActiveColors["PanelBrush"], Colors.White, 0.03),
            _isLight ? Mix(ActiveColors["PanelBrush"], Colors.Black, 0.025) : Mix(ActiveColors["PanelBrush"], Colors.Black, 0.07));
        resources["InsetBrush"] = MakeLinear(new Point(0, 0), new Point(0, 1),
            _isLight ? Mix(ActiveColors["InsetBrush"], Colors.White, 0.4) : Mix(ActiveColors["InsetBrush"], Colors.White, 0.02),
            _isLight ? Mix(ActiveColors["InsetBrush"], Colors.Black, 0.015) : Mix(ActiveColors["InsetBrush"], Colors.Black, 0.06));
        resources["InsetDeepBrush"] = MakeLinear(new Point(0, 0), new Point(0, 1),
            _isLight ? Mix(ActiveColors["InsetDeepBrush"], Colors.White, 0.3) : Mix(ActiveColors["InsetDeepBrush"], Colors.White, 0.015),
            _isLight ? Mix(ActiveColors["InsetDeepBrush"], Colors.Black, 0.02) : Mix(ActiveColors["InsetDeepBrush"], Colors.Black, 0.08));

        resources["AccentBrush"] = new SolidColorBrush(accent);
        resources["AccentTextBrush"] = new SolidColorBrush(accentText);
        resources["AccentGradientBrush"] = MakeLinear(new Point(0, 0), new Point(0, 1), Mix(accent, Colors.White, _isLight ? 0.14 : 0.16), Mix(accent, Colors.Black, _isLight ? 0.04 : 0.10));
        resources["AccentHoverBrush"] = new SolidColorBrush(Mix(accent, _isLight ? Colors.Black : Colors.White, 0.16));
        resources["AccentPressedBrush"] = new SolidColorBrush(Mix(accent, Colors.Black, 0.22));
        resources["AccentForegroundBrush"] = new SolidColorBrush(textOnAccent);
        resources["AccentSoftBrush"] = new SolidColorBrush(Mix(card, accent, _isLight ? 0.14 : 0.18));
        resources["AccentBorderBrush"] = new SolidColorBrush(Mix(card, accent, _isLight ? 0.44 : 0.50));
        resources["AccentGlowBrush"] = MakeGlow(accent, (byte)(_isLight ? 0x5C : 0x80));
        resources["AccentGlowSoftBrush"] = MakeGlow(accent, (byte)(_isLight ? 0x33 : 0x4D));
        resources["InfoBrush"] = new SolidColorBrush(accentText);
        resources["InfoSoftBrush"] = resources["AccentSoftBrush"];
        resources["SuccessBrush"] = new SolidColorBrush(accentText);
        resources["SelectionBrush"] = new SolidColorBrush(Mix(bg, accent, 0.32));
        resources["NavCheckedBg"] = resources["AccentSoftBrush"];
        resources["ListItemSelectedBg"] = resources["AccentSoftBrush"];
        resources["ListItemSelectedBorder"] = resources["AccentBorderBrush"];

        byte glowAlpha = (byte)(_isLight ? 0x22 : 0x3A);
        byte glowAlpha2 = (byte)(_isLight ? 0x15 : 0x22);
        Color ambient = _isCustom ? themeColor : accent;
        resources["GlowTopBrush"] = MakeGlow(ambient, glowAlpha);
        resources["GlowBottomBrush"] = MakeGlow(ambient, glowAlpha2);
        resources["WindowGlowTopBrush"] = MakeWindowGlow(ambient, glowAlpha, new Point(0.92, -0.04), 0.48, 0.72);
        resources["WindowGlowBottomBrush"] = MakeWindowGlow(ambient, glowAlpha2, new Point(0.06, 1.06), 0.42, 0.62);

        Color iconColor = !settings.AppIconCustomEnabled
            ? Parse(DefaultAccent)
            : settings.AppIconColorMode switch
            {
                "brand" => Parse(DefaultAccent),
                "accent" => accent,
                "custom" => Parse(NormalizeHex(settings.CustomIconColor) ?? DefaultAccent),
                _ => _isCustom ? themeColor : accent
            };
        if (RelativeLuminance(iconColor) < 0.22) iconColor = LightenUntil(iconColor, 0.34);
        resources["IconForegroundBrush"] = new SolidColorBrush(iconColor);
        resources["IconBackgroundBrush"] = new SolidColorBrush(_isLight ? Color.FromRgb(24, 26, 32) : Color.FromRgb(15, 17, 23));
        resources["WindowEdgeBrush"] = new SolidColorBrush(_isLight ? Color.FromArgb(0x30, 0, 0, 0) : Color.FromArgb(0x38, 255, 255, 255));

        ApplyCornerRadius(settings.CornerRadius, settings.WindowCornerEnabled, settings.CardRoundingEnabled);
        ThemeChanged?.Invoke();
    }

    public static void ApplyCornerRadius(int radius, bool windowEnabled, bool cardRoundingEnabled)
    {
        _cornerRadius = Math.Clamp(radius, MinCornerRadius, MaxCornerRadius);
        _windowCornerEnabled = windowEnabled;
        _cardRoundingEnabled = windowEnabled && cardRoundingEnabled;
        var resources = Application.Current?.Resources;
        if (resources == null) return;
        resources["RadiusWindow"] = new CornerRadius(_windowCornerEnabled ? _cornerRadius : 0);
        int cardBase = _windowCornerEnabled && _cardRoundingEnabled ? _cornerRadius : 0;
        resources["RadiusLarge"] = new CornerRadius(cardBase);
        resources["RadiusMedium"] = new CornerRadius(Math.Round(cardBase * 0.70));
        resources["RadiusSmall"] = new CornerRadius(Math.Round(cardBase * 0.50));
    }

    public static Color Blend(Color a, Color b, double t) => Mix(a, b, t);

    public static Brush Brush(string key)
    {
        try
        {
            if (Application.Current?.TryFindResource(key) is Brush brush) return brush;
        }
        catch
        {
        }
        return Brushes.Transparent;
    }

    public static string? NormalizeHex(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        string hex = value.Trim().TrimStart('#');
        if (hex.Length != 6) return null;
        foreach (char c in hex)
        {
            if (!Uri.IsHexDigit(c)) return null;
        }
        return "#" + hex.ToUpperInvariant();
    }

    public static Color Parse(string hex)
    {
        string h = hex.TrimStart('#');
        return Color.FromRgb(Convert.ToByte(h.Substring(0, 2), 16), Convert.ToByte(h.Substring(2, 2), 16), Convert.ToByte(h.Substring(4, 2), 16));
    }

    public static bool IsSystemLight()
    {
        try
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            if (key?.GetValue("AppsUseLightTheme") is int value) return value != 0;
        }
        catch
        {
        }
        return false;
    }

    private static Color Mix(Color a, Color b, double t)
    {
        t = Math.Clamp(t, 0, 1);
        return Color.FromRgb(
            (byte)Math.Round(a.R + (b.R - a.R) * t),
            (byte)Math.Round(a.G + (b.G - a.G) * t),
            (byte)Math.Round(a.B + (b.B - a.B) * t));
    }

    private static double RelativeLuminance(Color c)
    {
        static double Channel(byte v)
        {
            double s = v / 255.0;
            return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
        }
        return 0.2126 * Channel(c.R) + 0.7152 * Channel(c.G) + 0.0722 * Channel(c.B);
    }

    private static Color DarkenUntil(Color color, double maxLum)
    {
        Color current = color;
        for (int i = 0; i < 24 && RelativeLuminance(current) > maxLum; i++)
        {
            current = Mix(current, Colors.Black, 0.1);
        }
        return current;
    }

    private static Color LightenUntil(Color color, double minLum)
    {
        Color current = color;
        for (int i = 0; i < 24 && RelativeLuminance(current) < minLum; i++)
        {
            current = Mix(current, Colors.White, 0.1);
        }
        return current;
    }

    private static LinearGradientBrush MakeLinear(Point start, Point end, string startHex, string endHex)
    {
        return MakeLinear(start, end, Parse(startHex), Parse(endHex));
    }

    private static LinearGradientBrush MakeLinear(Point start, Point end, Color startColor, Color endColor)
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = start,
            EndPoint = end
        };
        brush.GradientStops.Add(new GradientStop(startColor, 0));
        brush.GradientStops.Add(new GradientStop(endColor, 1));
        brush.Freeze();
        return brush;
    }

    private static RadialGradientBrush MakeGlow(Color color, byte alpha)
    {
        return MakeWindowGlow(color, alpha, new Point(0.5, 0.5), 0.5, 0.5);
    }

    private static RadialGradientBrush MakeWindowGlow(Color color, byte alpha, Point center, double radiusX, double radiusY)
    {
        var brush = new RadialGradientBrush
        {
            Center = center,
            GradientOrigin = center,
            RadiusX = radiusX,
            RadiusY = radiusY
        };
        brush.GradientStops.Add(new GradientStop(Color.FromArgb(alpha, color.R, color.G, color.B), 0));
        brush.GradientStops.Add(new GradientStop(Color.FromArgb(0, color.R, color.G, color.B), 1));
        brush.Freeze();
        return brush;
    }
}

public sealed class AccentPreset
{
    public string Id { get; init; } = "";
    public string Hex { get; init; } = "";
    public string NameKey { get; init; } = "";
}

public static class AccentPresets
{
    public static readonly AccentPreset[] All =
    {
        new() { Id = "green", Hex = "#1ED760", NameKey = "accent.green" },
        new() { Id = "teal", Hex = "#14B8A6", NameKey = "accent.teal" },
        new() { Id = "sky", Hex = "#38BDF8", NameKey = "accent.sky" },
        new() { Id = "blue", Hex = "#3B82F6", NameKey = "accent.blue" },
        new() { Id = "indigo", Hex = "#6366F1", NameKey = "accent.indigo" },
        new() { Id = "violet", Hex = "#8B5CF6", NameKey = "accent.violet" },
        new() { Id = "magenta", Hex = "#D946EF", NameKey = "accent.magenta" },
        new() { Id = "pink", Hex = "#F472B6", NameKey = "accent.pink" },
        new() { Id = "rose", Hex = "#FB7185", NameKey = "accent.rose" },
        new() { Id = "red", Hex = "#EF4444", NameKey = "accent.red" },
        new() { Id = "orange", Hex = "#F97316", NameKey = "accent.orange" },
        new() { Id = "amber", Hex = "#F59E0B", NameKey = "accent.amber" },
        new() { Id = "yellow", Hex = "#FACC15", NameKey = "accent.yellow" },
        new() { Id = "lime", Hex = "#A3E635", NameKey = "accent.lime" },
        new() { Id = "slate", Hex = "#94A3B8", NameKey = "accent.slate" }
    };

    public static readonly string[] CuratedIds = { "green", "blue", "violet", "orange", "rose", "teal" };

    public static AccentPreset Find(string hex)
    {
        string? normalized = ThemeService.NormalizeHex(hex);
        return All.FirstOrDefault(p => string.Equals(p.Hex, normalized, StringComparison.OrdinalIgnoreCase)) ?? All[0];
    }
}

public sealed class ThemeColorPreset
{
    public string Id { get; init; } = "";
    public string Hex { get; init; } = "";
    public string NameKey { get; init; } = "";
}

public static class ThemeColorPresets
{
    public const string DefaultHex = "#1E3A8A";

    public static readonly ThemeColorPreset[] Curated =
    {
        new() { Id = "midnight", Hex = "#1E3A8A", NameKey = "theme.color.midnight" },
        new() { Id = "forest", Hex = "#14532D", NameKey = "theme.color.forest" },
        new() { Id = "plum", Hex = "#5B21B6", NameKey = "theme.color.plum" },
        new() { Id = "ember", Hex = "#9A3412", NameKey = "theme.color.ember" },
        new() { Id = "rose", Hex = "#F9A8D4", NameKey = "theme.color.rose" },
        new() { Id = "sand", Hex = "#E6C99A", NameKey = "theme.color.sand" }
    };

    public static ThemeColorPreset? Find(string? hex)
    {
        string? normalized = ThemeService.NormalizeHex(hex);
        if (normalized == null) return null;
        return Curated.FirstOrDefault(p => string.Equals(p.Hex, normalized, StringComparison.OrdinalIgnoreCase));
    }

    public static string Normalize(string? hex) => ThemeService.NormalizeHex(hex) ?? DefaultHex;
}
