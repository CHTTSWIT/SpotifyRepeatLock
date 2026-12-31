using System;
using System.IO;
using System.Text;
using System.Xml;

namespace SpotifyRepeatLock.Services;

internal static class ConfigBootstrap
{
    private const string DpiSwitch = "Switch.System.Windows.DoNotScaleForDpiChanges";
    private const string DefaultConfig = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<configuration>\r\n  <runtime>\r\n    <AppContextSwitchOverrides value=\"Switch.System.Windows.DoNotScaleForDpiChanges=false\" />\r\n  </runtime>\r\n</configuration>\r\n";

    public static void Apply()
    {
        try
        {
            AppContext.SetSwitch(DpiSwitch, false);
        }
        catch
        {
        }
        var path = AppDataConfigPath();
        if (path == null) return;
        try
        {
            EnsureConfig(path);
        }
        catch
        {
        }
        try
        {
            if (File.Exists(path)) ApplyFile(path);
        }
        catch
        {
        }
    }

    private static string AppDataConfigPath()
    {
        try
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if (string.IsNullOrEmpty(appData)) return null;
            return Path.Combine(Path.Combine(appData, "SpotifyRepeatLock"), ConfigName());
        }
        catch
        {
            return null;
        }
    }

    private static string ConfigName()
    {
        try
        {
            var configName = Path.GetFileName(Environment.GetCommandLineArgs()[0] ?? "") + ".config";
            if (configName == ".config") configName = "SpotifyRepeatLock.exe.config";
            return configName;
        }
        catch
        {
            return "SpotifyRepeatLock.exe.config";
        }
    }

    private static void EnsureConfig(string path)
    {
        if (File.Exists(path)) return;
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        string source = null;
        try
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            if (!string.IsNullOrEmpty(baseDir)) source = Path.Combine(baseDir, ConfigName());
        }
        catch
        {
        }
        if (!string.IsNullOrEmpty(source) && File.Exists(source)) File.Copy(source, path, false);
        else File.WriteAllText(path, DefaultConfig, new UTF8Encoding(false));
    }

    private static void ApplyFile(string path)
    {
        var doc = new XmlDocument();
        doc.Load(path);
        var runtime = doc.SelectSingleNode("/configuration/runtime") as XmlElement;
        if (runtime == null) return;
        foreach (XmlNode node in runtime.SelectNodes("AppContextSwitchOverrides"))
        {
            var el = node as XmlElement;
            if (el == null) continue;
            var raw = el.GetAttribute("value");
            if (string.IsNullOrEmpty(raw)) continue;
            foreach (var part in raw.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var item = part.Trim();
                var idx = item.IndexOf('=');
                if (idx <= 0) continue;
                var name = item.Substring(0, idx).Trim();
                var val = item.Substring(idx + 1).Trim();
                bool on;
                if (string.Equals(val, "true", StringComparison.OrdinalIgnoreCase)) on = true;
                else if (string.Equals(val, "false", StringComparison.OrdinalIgnoreCase)) on = false;
                else continue;
                if (name.Length > 0) AppContext.SetSwitch(name, on);
            }
        }
    }
}
