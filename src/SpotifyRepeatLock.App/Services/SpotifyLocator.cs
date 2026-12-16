using System.IO;
using Microsoft.Win32;

namespace SpotifyRepeatLock.Services;

public static class SpotifyLocator
{
    public const string OfficialInstallerUrl = "https://download.scdn.co/SpotifySetup.exe";

    public static bool IsValidInstall(string? exePath)
    {
        if (string.IsNullOrWhiteSpace(exePath)) return false;
        try
        {
            if (!File.Exists(exePath)) return false;
            string? dir = Path.GetDirectoryName(exePath);
            return !string.IsNullOrEmpty(dir) && File.Exists(Path.Combine(dir, "Spotify.dll"));
        }
        catch
        {
            return false;
        }
    }

    public static void ApplyCached(string? cachedPath)
    {
        if (IsValidInstall(cachedPath)) Paths.SpotifyExe = Path.GetFullPath(cachedPath!);
        else if (IsValidInstall(Paths.DefaultSpotifyExe)) Paths.SpotifyExe = Paths.DefaultSpotifyExe;
    }

    public static Task<string?> FindInstalledAsync(CancellationToken ct = default)
    {
        return Task.Run(() => FindInstalled(ct), ct);
    }

    public static string? FindQuick()
    {
        foreach (string candidate in QuickCandidates())
        {
            if (IsValidInstall(candidate)) return Path.GetFullPath(candidate);
        }
        return null;
    }

    private static string? FindInstalled(CancellationToken ct)
    {
        string? quick = FindQuick();
        if (quick != null) return quick;
        return SearchAllDrives(ct);
    }

    private static IEnumerable<string> QuickCandidates()
    {
        yield return Paths.DefaultSpotifyExe;
        foreach (string location in new[] { @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Spotify", @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\Spotify" })
        {
            foreach (RegistryKey root in new[] { Registry.CurrentUser, Registry.LocalMachine })
            {
                using RegistryKey? key = TryOpen(root, location);
                if (key == null) continue;
                string? installLocation = key.GetValue("InstallLocation") as string;
                if (!string.IsNullOrWhiteSpace(installLocation))
                {
                    yield return Path.Combine(installLocation.Trim().Trim('"'), "Spotify.exe");
                }
                string? displayIcon = key.GetValue("DisplayIcon") as string;
                if (!string.IsNullOrWhiteSpace(displayIcon))
                {
                    string iconPath = displayIcon.Trim().Trim('"').Split(',')[0].Trim().Trim('"');
                    if (iconPath.EndsWith("Spotify.exe", StringComparison.OrdinalIgnoreCase)) yield return iconPath;
                }
            }
        }
        foreach (RegistryKey root in new[] { Registry.CurrentUser, Registry.LocalMachine })
        {
            using RegistryKey? key = TryOpen(root, @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\Spotify.exe");
            if (key?.GetValue("") is string appPath && !string.IsNullOrWhiteSpace(appPath))
            {
                yield return appPath.Trim().Trim('"');
            }
        }
    }

    private static RegistryKey? TryOpen(RegistryKey root, string path)
    {
        try
        {
            return root.OpenSubKey(path);
        }
        catch
        {
            return null;
        }
    }

    private static string? SearchAllDrives(CancellationToken ct)
    {
        List<string> roots = new();
        try
        {
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                try
                {
                    if (drive.IsReady && (drive.DriveType == DriveType.Fixed || drive.DriveType == DriveType.Removable))
                    {
                        roots.Add(drive.RootDirectory.FullName);
                    }
                }
                catch
                {
                }
            }
        }
        catch
        {
        }
        return SearchRoots(roots, ct);
    }

    public static string? SearchRoots(IEnumerable<string> roots, CancellationToken ct = default)
    {
        List<string> rootList = new();
        foreach (string root in roots)
        {
            try
            {
                if (Directory.Exists(root)) rootList.Add(Path.GetFullPath(root));
            }
            catch
            {
            }
        }
        if (rootList.Count == 0) return null;

        HashSet<string> skipNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "$Recycle.Bin", "System Volume Information", "WinSxS", "Installer", "SoftwareDistribution",
            "servicing", "Package Cache", "node_modules", ".git", "Cache", "Code Cache", "GPUCache",
            "Temp", "CrashDumps", "Microsoft.NET", "assembly"
        };

        string? found = null;
        try
        {
            Parallel.ForEach(rootList, new ParallelOptions { CancellationToken = ct, MaxDegreeOfParallelism = Math.Min(rootList.Count, 4) }, root =>
            {
                Stack<string> stack = new();
                stack.Push(root);
                while (stack.Count > 0)
                {
                    if (Volatile.Read(ref found) != null) return;
                    ct.ThrowIfCancellationRequested();
                    string dir = stack.Pop();
                    try
                    {
                        string candidate = Path.Combine(dir, "Spotify.exe");
                        if (File.Exists(candidate) && IsValidInstall(candidate))
                        {
                            Interlocked.CompareExchange(ref found, Path.GetFullPath(candidate), null);
                            return;
                        }
                        foreach (string sub in Directory.EnumerateDirectories(dir))
                        {
                            try
                            {
                                FileAttributes attributes = File.GetAttributes(sub);
                                if ((attributes & FileAttributes.ReparsePoint) != 0) continue;
                                string name = Path.GetFileName(sub);
                                if (skipNames.Contains(name)) continue;
                                if (string.Equals(dir, root, StringComparison.OrdinalIgnoreCase) && name.Equals("Windows", StringComparison.OrdinalIgnoreCase)) continue;
                                stack.Push(sub);
                            }
                            catch
                            {
                            }
                        }
                    }
                    catch
                    {
                    }
                }
            });
        }
        catch (OperationCanceledException)
        {
        }
        return found;
    }
}