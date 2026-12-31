using System.IO;
using System.Runtime.InteropServices;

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
    public string AccentColor { get; set; } = "#38BDF8";
    public bool AccentCustomEnabled { get; set; } = true;
    public string AppIconColorMode { get; set; } = "theme";
    public bool AppIconCustomEnabled { get; set; } = true;
    public string CustomIconColor { get; set; } = "#1ED760";
    public double UiScale { get; set; } = 0.85;
    public bool UiScaleEnabled { get; set; } = true;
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
                var data = DecodeSettings(json);
                if (data != null)
                {
                    if (data.Language != "SZH" && data.Language != "TZH" && data.Language != "EN") data.Language = "";
                    data.MenuCustom ??= new MenuConfig();
                    data.MenuProfiles ??= new List<MenuProfile>();
                    data.MenuProfiles = data.MenuProfiles.Where(p => p != null && !string.IsNullOrWhiteSpace(p.Name)).ToList();
                    foreach (var profile in data.MenuProfiles) profile.Config ??= new MenuConfig();
                    data.ActiveMenuProfile ??= "";
                    if (data.ThemeStandardMode is not ("dark" or "light" or "system")) data.ThemeStandardMode = "dark";
                    if (data.ThemeMode is not ("dark" or "light" or "system")) data.ThemeMode = data.ThemeStandardMode;
                    data.ThemeStandardMode = data.ThemeMode;
                    data.AccentColor = ThemeService.NormalizeHex(data.AccentColor) ?? "";
                    if (data.AppIconColorMode is not ("accent" or "brand" or "custom")) data.AppIconColorMode = "accent";
                    data.CustomIconColor = ThemeService.NormalizeHex(data.CustomIconColor) ?? ThemeService.DefaultAccent;
                    double[] scales = { 0.5, 0.75, 0.85, 0.95, 1.0 };
                    if (double.IsNaN(data.UiScale) || double.IsInfinity(data.UiScale)) data.UiScale = 1.0;
                    data.UiScale = scales.OrderBy(s => Math.Abs(s - data.UiScale)).First();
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
            var json = EncodeSettings(settings);
            File.WriteAllText(Paths.SettingsFile, json);
        }
        catch
        {
        }
    }

    private static AppSettings DecodeSettings(string json)
    {
        var root = JsonCodec.Parse(json);
        if (root.Kind == JsonNode.NodeKind.Null) return null;
        if (root.Kind != JsonNode.NodeKind.Object) throw new FormatException("Settings root must be an object.");
        var s = new AppSettings();
        s.Language = ReadString(root, "Language", s.Language);
        s.EnableControlMenu = ReadBool(root, "EnableControlMenu", s.EnableControlMenu);
        s.EnableControlIcons = ReadBool(root, "EnableControlIcons", s.EnableControlIcons);
        s.EnableNativeMenu = ReadBool(root, "EnableNativeMenu", s.EnableNativeMenu);
        s.SpotifyPath = ReadString(root, "SpotifyPath", s.SpotifyPath);
        s.MenuCustom = ReadMenuConfig(root, "MenuCustom") ?? new MenuConfig();
        s.MenuProfiles = ReadMenuProfiles(root);
        s.ActiveMenuProfile = ReadString(root, "ActiveMenuProfile", s.ActiveMenuProfile);
        s.ThemeMode = ReadString(root, "ThemeMode", s.ThemeMode);
        s.ThemeStandardMode = ReadString(root, "ThemeStandardMode", s.ThemeStandardMode);
        s.AccentColor = ReadString(root, "AccentColor", s.AccentColor);
        s.AccentCustomEnabled = ReadBool(root, "AccentCustomEnabled", s.AccentCustomEnabled);
        s.AppIconColorMode = ReadString(root, "AppIconColorMode", s.AppIconColorMode);
        s.AppIconCustomEnabled = ReadBool(root, "AppIconCustomEnabled", s.AppIconCustomEnabled);
        s.CustomIconColor = ReadString(root, "CustomIconColor", s.CustomIconColor);
        s.UiScale = ReadDouble(root, "UiScale", s.UiScale);
        s.UiScaleEnabled = ReadBool(root, "UiScaleEnabled", s.UiScaleEnabled);
        s.AnimationsEnabled = ReadBool(root, "AnimationsEnabled", s.AnimationsEnabled);
        s.AnimationSpeed = ReadString(root, "AnimationSpeed", s.AnimationSpeed);
        s.PageTransition = ReadString(root, "PageTransition", s.PageTransition);
        s.StartupAnimation = ReadBool(root, "StartupAnimation", s.StartupAnimation);
        s.ColorPickerMode = ReadString(root, "ColorPickerMode", s.ColorPickerMode);
        s.SavedColors = ReadStringList(root, "SavedColors");
        return s;
    }

    private static string EncodeSettings(AppSettings s)
    {
        var root = JsonNode.Obj();
        root.Add("Language", s.Language ?? "");
        root.Add("EnableControlMenu", s.EnableControlMenu);
        root.Add("EnableControlIcons", s.EnableControlIcons);
        root.Add("EnableNativeMenu", s.EnableNativeMenu);
        root.Add("SpotifyPath", s.SpotifyPath ?? "");
        root.Add("MenuCustom", EncodeMenuConfig(s.MenuCustom ?? new MenuConfig()));
        var profiles = JsonNode.Arr();
        foreach (var profile in s.MenuProfiles ?? new List<MenuProfile>())
        {
            if (profile == null) continue;
            profiles.Items.Add(JsonNode.Obj().Add("Name", profile.Name ?? "").Add("Config", EncodeMenuConfig(profile.Config ?? new MenuConfig())));
        }
        root.Add("MenuProfiles", profiles);
        root.Add("ActiveMenuProfile", s.ActiveMenuProfile ?? "");
        root.Add("ThemeMode", s.ThemeMode ?? "");
        root.Add("ThemeStandardMode", s.ThemeStandardMode ?? "");
        root.Add("AccentColor", s.AccentColor ?? "");
        root.Add("AccentCustomEnabled", s.AccentCustomEnabled);
        root.Add("AppIconColorMode", s.AppIconColorMode ?? "");
        root.Add("AppIconCustomEnabled", s.AppIconCustomEnabled);
        root.Add("CustomIconColor", s.CustomIconColor ?? "");
        root.Add("UiScale", s.UiScale);
        root.Add("UiScaleEnabled", s.UiScaleEnabled);
        root.Add("AnimationsEnabled", s.AnimationsEnabled);
        root.Add("AnimationSpeed", s.AnimationSpeed ?? "");
        root.Add("PageTransition", s.PageTransition ?? "");
        root.Add("StartupAnimation", s.StartupAnimation);
        root.Add("ColorPickerMode", s.ColorPickerMode ?? "");
        var saved = JsonNode.Arr();
        foreach (var color in s.SavedColors ?? new List<string>())
        {
            saved.Items.Add(color == null ? JsonNode.Null() : JsonNode.Str(color));
        }
        root.Add("SavedColors", saved);
        return JsonCodec.Write(root, true);
    }

    private static JsonNode EncodeMenuConfig(MenuConfig c)
    {
        return JsonNode.Obj()
            .Add("ControlTitle", c.ControlTitle ?? "")
            .Add("ControlTitleIcon", c.ControlTitleIcon ?? "")
            .Add("ControlOne", c.ControlOne ?? "")
            .Add("ControlOneIcon", c.ControlOneIcon ?? "")
            .Add("ControlContext", c.ControlContext ?? "")
            .Add("ControlContextIcon", c.ControlContextIcon ?? "")
            .Add("NativeTitle", c.NativeTitle ?? "")
            .Add("NativeTitleIcon", c.NativeTitleIcon ?? "")
            .Add("NativeOne", c.NativeOne ?? "")
            .Add("NativeOneIcon", c.NativeOneIcon ?? "")
            .Add("NativeContext", c.NativeContext ?? "")
            .Add("NativeContextIcon", c.NativeContextIcon ?? "");
    }

    private static MenuConfig ReadMenuConfig(JsonNode root, string name)
    {
        if (!root.TryGet(name, StringComparison.OrdinalIgnoreCase, out var node) || node.Kind == JsonNode.NodeKind.Null) return null;
        if (node.Kind != JsonNode.NodeKind.Object) throw new FormatException("Menu config must be an object.");
        return new MenuConfig
        {
            ControlTitle = ReadString(node, "ControlTitle", ""),
            ControlTitleIcon = ReadString(node, "ControlTitleIcon", ""),
            ControlOne = ReadString(node, "ControlOne", ""),
            ControlOneIcon = ReadString(node, "ControlOneIcon", ""),
            ControlContext = ReadString(node, "ControlContext", ""),
            ControlContextIcon = ReadString(node, "ControlContextIcon", ""),
            NativeTitle = ReadString(node, "NativeTitle", ""),
            NativeTitleIcon = ReadString(node, "NativeTitleIcon", ""),
            NativeOne = ReadString(node, "NativeOne", ""),
            NativeOneIcon = ReadString(node, "NativeOneIcon", ""),
            NativeContext = ReadString(node, "NativeContext", ""),
            NativeContextIcon = ReadString(node, "NativeContextIcon", "")
        };
    }

    private static List<MenuProfile> ReadMenuProfiles(JsonNode root)
    {
        var profiles = new List<MenuProfile>();
        if (!root.TryGet("MenuProfiles", StringComparison.OrdinalIgnoreCase, out var node) || node.Kind == JsonNode.NodeKind.Null) return profiles;
        if (node.Kind != JsonNode.NodeKind.Array) throw new FormatException("Menu profiles must be an array.");
        foreach (var item in node.Items)
        {
            if (item.Kind == JsonNode.NodeKind.Null) continue;
            if (item.Kind != JsonNode.NodeKind.Object) throw new FormatException("Menu profile must be an object.");
            profiles.Add(new MenuProfile
            {
                Name = ReadString(item, "Name", ""),
                Config = ReadMenuConfig(item, "Config")
            });
        }
        return profiles;
    }

    private static List<string> ReadStringList(JsonNode root, string name)
    {
        var list = new List<string>();
        if (!root.TryGet(name, StringComparison.OrdinalIgnoreCase, out var node) || node.Kind == JsonNode.NodeKind.Null) return list;
        if (node.Kind != JsonNode.NodeKind.Array) throw new FormatException("Expected string array.");
        foreach (var item in node.Items)
        {
            if (item.Kind == JsonNode.NodeKind.Null) list.Add(null);
            else if (item.Kind == JsonNode.NodeKind.String) list.Add(item.StringValue);
            else throw new FormatException("Expected string array item.");
        }
        return list;
    }

    private static string ReadString(JsonNode obj, string name, string fallback)
    {
        if (!obj.TryGet(name, StringComparison.OrdinalIgnoreCase, out var node) || node.Kind == JsonNode.NodeKind.Null) return fallback;
        if (node.Kind != JsonNode.NodeKind.String) throw new FormatException("Expected string property.");
        return node.StringValue;
    }

    private static bool ReadBool(JsonNode obj, string name, bool fallback)
    {
        if (!obj.TryGet(name, StringComparison.OrdinalIgnoreCase, out var node)) return fallback;
        if (node.Kind != JsonNode.NodeKind.Bool) throw new FormatException("Expected boolean property.");
        return node.BoolValue;
    }

    private static double ReadDouble(JsonNode obj, string name, double fallback)
    {
        if (!obj.TryGet(name, StringComparison.OrdinalIgnoreCase, out var node)) return fallback;
        if (node.Kind != JsonNode.NodeKind.Number) throw new FormatException("Expected number property.");
        return node.NumberValue;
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