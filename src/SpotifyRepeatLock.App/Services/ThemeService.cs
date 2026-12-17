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
        ["TextPrimaryBrush"] = new[] { "#F4F7FA", "#121A22" },
        ["TextSecondaryBrush"] = new[] { "#9AA6B2", "#4E5D6C" },
        ["TextMutedBrush"] = new[] { "#6B7785", "#758394" },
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

    private static bool _isLight;
    private static string _accentHex = DefaultAccent;
    private static string _mode = "dark";

    public static bool IsLight => _isLight;
    public static string CurrentAccentHex => _accentHex;

    public static event Action? ThemeChanged;

    public static void Apply(AppSettings settings)
    {
        _mode = settings.ThemeMode is "light" or "system" ? settings.ThemeMode : "dark";
        _isLight = _mode == "light" || (_mode == "system" && IsSystemLight());
        _accentHex = NormalizeHex(settings.AccentColor) ?? DefaultAccent;

        var resources = Application.Current?.Resources;
        if (resources == null) return;

        foreach (var pair in Palette)
        {
            Color color = Parse(pair.Value[_isLight ? 1 : 0]);
            resources[pair.Key] = new SolidColorBrush(color);
        }

        Color accent = Parse(_accentHex);
        Color card = Parse(Palette["CardBrush"][_isLight ? 1 : 0]);
        Color bg = Parse(Palette["BgBrush"][_isLight ? 1 : 0]);
        Color textOnAccent = RelativeLuminance(accent) > 0.42 ? Color.FromRgb(6, 20, 12) : Colors.White;
        Color accentText = _isLight ? DarkenUntil(accent, 0.30) : LightenUntil(accent, 0.34);

        resources["AccentBrush"] = new SolidColorBrush(accent);
        resources["AccentTextBrush"] = new SolidColorBrush(accentText);
        resources["AccentHoverBrush"] = new SolidColorBrush(Mix(accent, _isLight ? Colors.Black : Colors.White, 0.16));
        resources["AccentPressedBrush"] = new SolidColorBrush(Mix(accent, Colors.Black, 0.22));
        resources["AccentForegroundBrush"] = new SolidColorBrush(textOnAccent);
        resources["AccentSoftBrush"] = new SolidColorBrush(Mix(card, accent, 0.16));
        resources["AccentBorderBrush"] = new SolidColorBrush(Mix(card, accent, 0.42));
        resources["SuccessBrush"] = new SolidColorBrush(accentText);
        resources["SelectionBrush"] = new SolidColorBrush(Mix(bg, accent, 0.32));
        resources["NavCheckedBg"] = resources["AccentSoftBrush"];
        resources["ListItemSelectedBg"] = resources["AccentSoftBrush"];
        resources["ListItemSelectedBorder"] = resources["AccentBorderBrush"];

        byte glowAlpha = (byte)(_isLight ? 0x1F : 0x2E);
        byte glowAlpha2 = (byte)(_isLight ? 0x14 : 0x1A);
        Color glow = accent;
        resources["GlowTopBrush"] = MakeGlow(glow, glowAlpha);
        resources["GlowBottomBrush"] = MakeGlow(glow, glowAlpha2);

        ThemeChanged?.Invoke();
    }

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

    private static RadialGradientBrush MakeGlow(Color color, byte alpha)
    {
        var brush = new RadialGradientBrush
        {
            Center = new Point(0.5, 0.5),
            GradientOrigin = new Point(0.5, 0.5),
            RadiusX = 0.5,
            RadiusY = 0.5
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