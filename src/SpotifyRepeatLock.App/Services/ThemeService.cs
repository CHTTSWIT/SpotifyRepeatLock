using System.Windows;
using System.Windows.Media;

namespace SpotifyRepeatLock.Services;

public static class ThemeService
{
    public const string DefaultAccent = "#1ED760";

    private static readonly Dictionary<string, string[]> Palette = new()
    {
        ["BgBrush"] = new[] { "#101114", "#F3F4F6" },
        ["TitleBarBrush"] = new[] { "#15161A", "#FAFAFB" },
        ["SidebarBrush"] = new[] { "#15161A", "#F7F7F9" },
        ["CardBrush"] = new[] { "#1A1B1F", "#FFFFFF" },
        ["CardBorderBrush"] = new[] { "#2A2C31", "#E4E6EA" },
        ["TextPrimaryBrush"] = new[] { "#F3F4F6", "#17191D" },
        ["TextSecondaryBrush"] = new[] { "#A2A7B0", "#565C66" },
        ["TextMutedBrush"] = new[] { "#7B818B", "#7A818C" },
        ["DangerBrush"] = new[] { "#F28B82", "#C94A43" },
        ["WarningBrush"] = new[] { "#E8B26A", "#A8620A" },
        ["BorderSubtleBrush"] = new[] { "#25272C", "#E8EAED" },
        ["PanelBrush"] = new[] { "#17181C", "#FFFFFF" },
        ["PanelBorderBrush"] = new[] { "#26282D", "#E4E6EA" },
        ["InsetBrush"] = new[] { "#121316", "#F0F1F4" },
        ["InsetBorderBrush"] = new[] { "#24262B", "#E3E5E9" },
        ["InsetDeepBrush"] = new[] { "#0D0E10", "#E9EBEF" },
        ["InsetDeepBorderBrush"] = new[] { "#1F2125", "#DDE0E4" },
        ["InputBgBrush"] = new[] { "#121316", "#FFFFFF" },
        ["InputBorderBrush"] = new[] { "#2B2D33", "#D5D8DE" },
        ["InputHoverBorderBrush"] = new[] { "#3E4148", "#A7AEB9" },
        ["NeutralBgBrush"] = new[] { "#1F2126", "#ECEEF1" },
        ["NeutralBorderBrush"] = new[] { "#2E3137", "#D9DCE2" },
        ["PopupBorderBrush"] = new[] { "#3A3D44", "#C8CCD4" },
        ["InfoBrush"] = new[] { "#8FD7FF", "#1E6FD9" },
        ["InfoSoftBrush"] = new[] { "#1A2430", "#E7F0FC" },
        ["ApplyBarBg"] = new[] { "#14171A", "#F0F2F4" },
        ["ApplyBarBorder"] = new[] { "#262A2F", "#DCE0E5" },
        ["ApplyHintBrush"] = new[] { "#A2A7B0", "#565C66" },
        ["SubButtonForeground"] = new[] { "#EDEFF2", "#1B1F26" },
        ["SubButtonBg"] = new[] { "#22242A", "#FFFFFF" },
        ["SubButtonBorder"] = new[] { "#34373E", "#D5D8DE" },
        ["SubButtonHoverBg"] = new[] { "#2A2D34", "#F1F3F6" },
        ["SubButtonHoverBorder"] = new[] { "#454952", "#A7AEB9" },
        ["SubButtonPressedBg"] = new[] { "#1B1D21", "#E7EAEE" },
        ["GhostHoverBg"] = new[] { "#22242A", "#EAEDF1" },
        ["GhostPressedBg"] = new[] { "#1B1D21", "#DEE2E7" },
        ["IconButtonForeground"] = new[] { "#A2A7B0", "#565C66" },
        ["IconButtonHoverBg"] = new[] { "#22242A", "#EAEDF1" },
        ["IconButtonPressedBg"] = new[] { "#1A1C20", "#DEE2E7" },
        ["NavHoverBg"] = new[] { "#1B1D22", "#ECEEF2" },
        ["SegmentBg"] = new[] { "#17181C", "#F5F6F8" },
        ["SegmentBorder"] = new[] { "#2B2D33", "#D9DCE2" },
        ["SegmentHoverBorder"] = new[] { "#454952", "#A7AEB9" },
        ["SegmentCheckedFg"] = new[] { "#F3F4F6", "#17191D" },
        ["LangCardBg"] = new[] { "#1A1B1F", "#FFFFFF" },
        ["LangCardBorder"] = new[] { "#2A2C31", "#E4E6EA" },
        ["LangCardHoverBg"] = new[] { "#1F2126", "#FAFBFC" },
        ["LangCardHoverBorder"] = new[] { "#3A3D44", "#A7AEB9" },
        ["SwitchTrackOff"] = new[] { "#33363D", "#C7CCD4" },
        ["SwitchThumb"] = new[] { "#FFFFFF", "#FFFFFF" },
        ["ScrollThumbBrush"] = new[] { "#3A3D44", "#C2C7D0" },
        ["ListBg"] = new[] { "#121316", "#FFFFFF" },
        ["ListItemHoverBg"] = new[] { "#22242A", "#F0F2F5" },
        ["PickerTileBg"] = new[] { "#1A1B1F", "#FFFFFF" },
        ["PickerTileBorder"] = new[] { "#2A2C31", "#E0E3E8" },
        ["PickerTileHoverBg"] = new[] { "#24262C", "#F4F5F7" },
        ["PickerTileHoverBorder"] = new[] { "#42464E", "#A7AEB9" },
        ["PickerTilePressedBg"] = new[] { "#15161A", "#E9EBEF" },
        ["PickerButtonHoverBg"] = new[] { "#1F2126", "#F4F5F7" },
        ["PickerButtonPressedBg"] = new[] { "#15161A", "#E9EBEF" },
        ["LogTextBrush"] = new[] { "#9AA0AA", "#4E5560" },
        ["DangerTextBrush"] = new[] { "#F5A6A0", "#B43A34" },
        ["DangerButtonBg"] = new[] { "#2A1A1B", "#FCEEED" },
        ["DangerButtonBorder"] = new[] { "#4A2C2E", "#F0C6C3" },
        ["DangerButtonHoverBg"] = new[] { "#35201F", "#F9E1DF" },
        ["DangerButtonHoverBorder"] = new[] { "#5E3638", "#E3A9A5" },
        ["DangerButtonPressedBg"] = new[] { "#221516", "#F3D3D0" }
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

        resources["AccentBrush"] = new SolidColorBrush(accent);
        resources["AccentTextBrush"] = new SolidColorBrush(accentText);
        resources["AccentGradientBrush"] = new SolidColorBrush(accent);
        resources["AccentHoverBrush"] = new SolidColorBrush(Mix(accent, _isLight ? Colors.Black : Colors.White, 0.16));
        resources["AccentPressedBrush"] = new SolidColorBrush(Mix(accent, Colors.Black, 0.22));
        resources["AccentForegroundBrush"] = new SolidColorBrush(textOnAccent);
        resources["AccentSoftBrush"] = new SolidColorBrush(Mix(card, accent, _isLight ? 0.12 : 0.16));
        resources["AccentBorderBrush"] = new SolidColorBrush(Mix(card, accent, _isLight ? 0.42 : 0.48));
        var clear = new SolidColorBrush(Colors.Transparent);
        clear.Freeze();
        resources["AccentGlowBrush"] = clear;
        resources["AccentGlowSoftBrush"] = clear;
        resources["GlowTopBrush"] = clear;
        resources["GlowBottomBrush"] = clear;
        resources["WindowGlowTopBrush"] = clear;
        resources["WindowGlowBottomBrush"] = clear;
        resources["InfoBrush"] = new SolidColorBrush(accentText);
        resources["InfoSoftBrush"] = resources["AccentSoftBrush"];
        resources["SuccessBrush"] = new SolidColorBrush(accentText);
        resources["SelectionBrush"] = new SolidColorBrush(Mix(bg, accent, 0.32));
        resources["NavCheckedBg"] = resources["AccentSoftBrush"];
        resources["ListItemSelectedBg"] = resources["AccentSoftBrush"];
        resources["ListItemSelectedBorder"] = resources["AccentBorderBrush"];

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
        resources["WindowEdgeBrush"] = new SolidColorBrush(_isLight ? Color.FromArgb(0x22, 0, 0, 0) : Color.FromArgb(0x1F, 255, 255, 255));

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
        int large = cardBase > 0 ? Math.Max(4, (int)Math.Round(cardBase * 0.5)) : 0;
        int medium = large > 0 ? Math.Max(4, (int)Math.Round(large * 0.72)) : 0;
        int small = large >= 12 ? 8 : (large > 0 ? 4 : 0);
        resources["RadiusLarge"] = new CornerRadius(large);
        resources["RadiusMedium"] = new CornerRadius(medium);
        resources["RadiusSmall"] = new CornerRadius(small);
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
