using System.IO;
using System.Text.Json;

namespace SpotifyRepeatLock.Services;

public sealed class AppSettings
{
    public string Language { get; set; } = "";
    public bool EnableControlMenu { get; set; } = true;
    public bool EnableControlIcons { get; set; }
    public bool EnableNativeMenu { get; set; } = true;
    public string SpotifyPath { get; set; } = "";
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
    public bool CanUninstall { get; set; }
}