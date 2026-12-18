using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace SpotifyRepeatLock.Services;

public sealed class AppSettings
{
    public string Language { get; set; } = "";
    public bool EnableControlMenu { get; set; } = true;
    public bool EnableControlIcons { get; set; } = true;
    public bool EnableNativeMenu { get; set; } = true;
    public string SpotifyPath { get; set; } = "";
    public MenuConfig MenuCustom { get; set; } = new();
    public List<MenuProfile> MenuProfiles { get; set; } = new();
    public string ActiveMenuProfile { get; set; } = "";
    public string ThemeMode { get; set; } = "dark";
    public string ThemeStandardMode { get; set; } = "dark";
    public bool CustomThemeEnabled { get; set; }
    public string AccentColor { get; set; } = "#38BDF8";
    public bool AccentCustomEnabled { get; set; } = true;
    public string CustomThemeColor { get; set; } = "#5B21B6";
    public string ThemePickerMode { get; set; } = "wheel";
    public List<string> SavedThemeColors { get; set; } = new();
    public string AppIconColorMode { get; set; } = "theme";
    public bool AppIconCustomEnabled { get; set; } = true;
    public string CustomIconColor { get; set; } = "#1ED760";
    public double UiScale { get; set; } = 0.85;
    public bool UiScaleEnabled { get; set; } = true;
    public bool WindowCornerEnabled { get; set; } = true;
    public bool CardRoundingEnabled { get; set; } = true;
    public int CornerRadius { get; set; } = 28;
    public bool AnimationsEnabled { get; set; } = true;
    public string AnimationSpeed { get; set; } = "normal";
    public string PageTransition { get; set; } = "slide";
    public bool StartupAnimation { get; set; } = true;
    public string ColorPickerMode { get; set; } = "classic";
    public List<string> SavedColors { get; set; } = new();
}

public sealed class MenuConfig
{
    public string ControlTitle { get; set; } = "";
    public string ControlTitleIcon { get; set; } = "";
    public string ControlOne { get; set; } = "";
    public string ControlOneIcon { get; set; } = "";
    public string ControlContext { get; set; } = "";
    public string ControlContextIcon { get; set; } = "";
    public string NativeTitle { get; set; } = "";
    public string NativeTitleIcon { get; set; } = "";
    public string NativeOne { get; set; } = "";
    public string NativeOneIcon { get; set; } = "";
    public string NativeContext { get; set; } = "";
    public string NativeContextIcon { get; set; } = "";

    public MenuConfig Clone()
    {
        return new MenuConfig
        {
            ControlTitle = ControlTitle,
            ControlTitleIcon = ControlTitleIcon,
            ControlOne = ControlOne,
            ControlOneIcon = ControlOneIcon,
            ControlContext = ControlContext,
            ControlContextIcon = ControlContextIcon,
            NativeTitle = NativeTitle,
            NativeTitleIcon = NativeTitleIcon,
            NativeOne = NativeOne,
            NativeOneIcon = NativeOneIcon,
            NativeContext = NativeContext,
            NativeContextIcon = NativeContextIcon
        };
    }
}

public sealed class MenuProfile
{
    public string Name { get; set; } = "";
    public MenuConfig Config { get; set; } = new();

    public MenuProfile Clone()
    {
        return new MenuProfile { Name = Name, Config = Config.Clone() };
    }
}

public static class SettingsStore
{
    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(Paths.SettingsFile))
            {
                var json = File.ReadAllText(Paths.SettingsFile);
                var data = JsonSerializer.Deserialize<AppSettings>(json);
                if (data != null)
                {
                    if (data.Language != "SZH" && data.Language != "TZH" && data.Language != "EN") data.Language = "";
                    data.MenuCustom ??= new MenuConfig();
                    data.MenuProfiles ??= new List<MenuProfile>();
                    data.MenuProfiles = data.MenuProfiles.Where(p => p != null && !string.IsNullOrWhiteSpace(p.Name)).ToList();
                    foreach (var profile in data.MenuProfiles) profile.Config ??= new MenuConfig();
                    data.ActiveMenuProfile ??= "";
                    if (data.ThemeMode is not ("dark" or "light" or "system" or "custom")) data.ThemeMode = "dark";
                    if (data.ThemeStandardMode is not ("dark" or "light" or "system")) data.ThemeStandardMode = "dark";
                    if (data.ThemeMode == "custom") data.CustomThemeEnabled = true;
                    if (data.CustomThemeEnabled)
                    {
                        data.ThemeMode = "custom";
                    }
                    else
                    {
                        if (data.ThemeMode != "custom") data.ThemeStandardMode = data.ThemeMode;
                        data.ThemeMode = data.ThemeStandardMode;
                    }
                    data.AccentColor = ThemeService.NormalizeHex(data.AccentColor) ?? "";
                    data.CustomThemeColor = ThemeService.NormalizeHex(data.CustomThemeColor) ?? (data.ThemeMode == "custom" ? ThemeColorPresets.DefaultHex : "");
                    if (data.ThemePickerMode is not ("wheel" or "classic")) data.ThemePickerMode = "wheel";
                    data.SavedThemeColors = (data.SavedThemeColors ?? new List<string>())
                        .Select(ThemeService.NormalizeHex)
                        .Where(c => c != null)
                        .Select(c => c!)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .Take(24)
                        .ToList();
                    if (data.AppIconColorMode is not ("theme" or "accent" or "brand" or "custom")) data.AppIconColorMode = "accent";
                    data.CustomIconColor = ThemeService.NormalizeHex(data.CustomIconColor) ?? ThemeService.DefaultAccent;
                    double[] scales = { 0.5, 0.75, 0.85, 0.95, 1.0 };
                    if (double.IsNaN(data.UiScale) || double.IsInfinity(data.UiScale)) data.UiScale = 1.0;
                    data.UiScale = scales.OrderBy(s => Math.Abs(s - data.UiScale)).First();
                    if (data.CornerRadius < ThemeService.MinCornerRadius || data.CornerRadius > ThemeService.MaxCornerRadius) data.CornerRadius = ThemeService.DefaultCornerRadius;
                    if (!data.WindowCornerEnabled) data.CardRoundingEnabled = false;
                    if (data.AnimationSpeed is not ("slow" or "normal" or "fast")) data.AnimationSpeed = "normal";
                    if (data.PageTransition is not ("slide" or "fade" or "zoom" or "none")) data.PageTransition = "slide";
                    if (data.ColorPickerMode is not ("wheel" or "classic")) data.ColorPickerMode = "classic";
                    data.SavedColors = (data.SavedColors ?? new List<string>())
                        .Select(ThemeService.NormalizeHex)
                        .Where(c => c != null)
                        .Select(c => c!)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .Take(24)
                        .ToList();
                    return data;
                }
            }
        }
        catch
        {
        }
        return new AppSettings();
    }

    public static void Save(AppSettings settings)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Paths.SettingsFile)!);
            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Paths.SettingsFile, json);
        }
        catch
        {
        }
    }
}

public static class Paths
{
    private static readonly string LocalAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    private static readonly string AppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

    private static string? _spotifyExe;
    public static string DefaultSpotifyExe => Path.Combine(AppData, "Spotify", "Spotify.exe");
    public static string SpotifyExe
    {
        get => _spotifyExe ?? DefaultSpotifyExe;
        set => _spotifyExe = value;
    }
    public static string SpotifyDir => Path.GetDirectoryName(SpotifyExe) ?? Path.Combine(AppData, "Spotify");
    public static string SpotifyPrefs => Path.Combine(SpotifyDir, "prefs");
    public static string SpotifyAppsDir => Path.Combine(SpotifyDir, "Apps");
    public static string SpotifyXpuiDir => Path.Combine(SpotifyAppsDir, "xpui");
    public static string SpotifyXpuiSpa => Path.Combine(SpotifyAppsDir, "xpui.spa");
    public static string SpicetifyDir => Path.Combine(LocalAppData, "spicetify");
    public static string SpicetifyExe => Path.Combine(SpicetifyDir, "spicetify.exe");
    public static string SpicetifyConfigDir => Path.Combine(AppData, "spicetify");
    public static string SpicetifyConfigFile => Path.Combine(SpicetifyConfigDir, "config-xpui.ini");
    public static string ExtensionConfigPath => Path.Combine(SpicetifyConfigDir, "Extensions", "repeat-lock.js");
    public static string InjectedExtensionPath => Path.Combine(SpotifyXpuiDir, "extensions", "repeat-lock.js");
    public static string BackupPath => Path.Combine(SpicetifyConfigDir, "Backup", "xpui.spa");
    public static string SettingsFile => Path.Combine(AppData, "SpotifyRepeatLock", "settings.json");

    [DllImport("shell32.dll")]
    private static extern int SHGetKnownFolderPath(ref Guid rfid, uint dwFlags, IntPtr hToken, out IntPtr ppszPath);

    public static string DownloadsDir
    {
        get
        {
            try
            {
                var id = new Guid("374DE290-123F-4565-9164-39C4925E467B");
                if (SHGetKnownFolderPath(ref id, 0, IntPtr.Zero, out IntPtr buffer) == 0 && buffer != IntPtr.Zero)
                {
                    try
                    {
                        string? path = Marshal.PtrToStringUni(buffer);
                        if (!string.IsNullOrWhiteSpace(path) && Directory.Exists(path)) return path!;
                    }
                    finally
                    {
                        Marshal.FreeCoTaskMem(buffer);
                    }
                }
            }
            catch
            {
            }
            string fallback = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            if (Directory.Exists(fallback)) return fallback;
            return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        }
    }
}

public sealed class ProgressUpdate
{
    public string? StatusKey { get; init; }
    public string? LogLine { get; init; }
}

public sealed class InstallerException : Exception
{
    public string ErrorKey { get; }
    public string Detail { get; }

    public InstallerException(string errorKey, string detail) : base(detail)
    {
        ErrorKey = errorKey;
        Detail = detail;
    }
}

public sealed class StatusInfo
{
    public bool SpotifyInstalled { get; set; }
    public bool SpicetifyReady { get; set; }
    public bool ExtensionInstalled { get; set; }
    public string InstalledLanguage { get; set; } = "";
    public bool? InstalledControlMenu { get; set; }
    public bool? InstalledControlIcons { get; set; }
    public bool? InstalledNativeMenu { get; set; }
    public string InstalledCustomHash { get; set; } = "";
    public bool CanUninstall { get; set; }
}