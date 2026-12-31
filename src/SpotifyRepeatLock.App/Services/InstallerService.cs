using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace SpotifyRepeatLock.Services;

public static class InstallerService
{
    private static readonly HttpClient Http = CreateHttpClient();
    private static readonly Regex AnsiRegex = new("\\x1B\\[[0-9;?]*[ -/]*[@-~]", RegexOptions.Compiled);

    [DllImport("shell32.dll")]
    private static extern bool IsUserAnAdmin();

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("SpotifyRepeatLock/2.3.1");
        return client;
    }

    public static string NormalizeLanguage(string? value)
    {
        var v = (value ?? "").ToUpperInvariant();
        return v == "TZH" || v == "EN" ? v : "SZH";
    }

    public static StatusInfo GetStatus()
    {
        var status = new StatusInfo();
        status.SpotifyInstalled = File.Exists(Paths.SpotifyExe);
        status.SpicetifyReady = FindSpicetify() != null;
        bool configHasExtension = false;
        try
        {
            configHasExtension = File.Exists(Paths.SpicetifyConfigFile) && File.ReadAllText(Paths.SpicetifyConfigFile).IndexOf("repeat-lock.js", StringComparison.OrdinalIgnoreCase) >= 0;
        }
        catch
        {
        }
        bool extensionFile = File.Exists(Paths.ExtensionConfigPath);
        bool injectedFile = File.Exists(Paths.InjectedExtensionPath);
        bool backupStale = BackupIsStale();
        status.ExtensionInstalled = configHasExtension && extensionFile && injectedFile && !backupStale;
        if (status.ExtensionInstalled)
        {
            try
            {
                var text = File.ReadAllText(Paths.InjectedExtensionPath);
                var langMatch = Regex.Match(text, "INSTALL_LANG\\s*=\\s*\"([A-Z]+)\"");
                if (langMatch.Success) status.InstalledLanguage = langMatch.Groups[1].Value;
                var controlMatch = Regex.Match(text, "CONTROL_MENU_ENABLED\\s*=\\s*\"(true|false)\"");
                if (controlMatch.Success) status.InstalledControlMenu = controlMatch.Groups[1].Value == "true";
                var iconsMatch = Regex.Match(text, "CONTROL_ICONS_ENABLED\\s*=\\s*\"(true|false)\"");
                if (iconsMatch.Success) status.InstalledControlIcons = iconsMatch.Groups[1].Value == "true";
                var nativeMatch = Regex.Match(text, "NATIVE_MENU_ENABLED\\s*=\\s*\"(true|false)\"");
                if (nativeMatch.Success) status.InstalledNativeMenu = nativeMatch.Groups[1].Value == "true";
                var customHashMatch = Regex.Match(text, "CUSTOM_CONFIG_HASH\\s*=\\s*\"([0-9a-fA-F]+)\"");
                if (customHashMatch.Success) status.InstalledCustomHash = customHashMatch.Groups[1].Value.ToLowerInvariant();
            }
            catch
            {
            }
        }
        status.CanUninstall = Directory.Exists(Paths.SpicetifyDir) || Directory.Exists(Paths.SpicetifyConfigDir) || extensionFile || injectedFile;
        return status;
    }

    private static bool BackupIsStale()
    {
        try
        {
            if (!File.Exists(Paths.SpotifyPrefs) || !File.Exists(Paths.SpicetifyConfigFile)) return false;
            string prefs = File.ReadAllText(Paths.SpotifyPrefs);
            var prefsMatch = Regex.Match(prefs, "app\\.last-launched-version\\s*=\\s*\"([^\"]+)\"");
            if (!prefsMatch.Success) return false;
            string config = File.ReadAllText(Paths.SpicetifyConfigFile);
            var configMatch = Regex.Match(config, "(?m)^\\s*version\\s*=\\s*(.+?)\\s*$");
            if (!configMatch.Success) return true;
            return !string.Equals(prefsMatch.Groups[1].Value.Trim(), configMatch.Groups[1].Value.Trim(), StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    public static async Task InstallAsync(AppSettings settings, IProgress<ProgressUpdate> progress, CancellationToken ct = default)
    {
        progress.Report(new ProgressUpdate { StatusKey = "step.precheck" });
        if (!SpotifyLocator.IsValidInstall(Paths.SpotifyExe))
        {
            throw new InstallerException("error.spotify_missing", "Spotify.exe was not found on this computer.");
        }

        string template = ReadExtensionTemplate();
        string lang = NormalizeLanguage(settings.Language);
        string control = settings.EnableControlMenu ? "true" : "false";
        string controlIcons = settings.EnableControlIcons ? "true" : "false";
        string native = settings.EnableNativeMenu ? "true" : "false";
        string customJson = MenuCatalog.PayloadJson(settings.MenuCustom, lang);
        string customBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(customJson));
        string customHash = MenuCatalog.HashPayload(customJson);

        progress.Report(new ProgressUpdate { StatusKey = "step.closing" });
        KillSpotify();
        EmitLog(progress, "Spotify closed.");

        try
        {
            progress.Report(new ProgressUpdate { StatusKey = "step.spicetify.check" });
            string? spicetify = FindSpicetify();
            if (spicetify == null)
            {
#if OFFLINE_EDITION
                progress.Report(new ProgressUpdate { StatusKey = "step.spicetify.bundled" });
                EmitLog(progress, "Spicetify not found. Extracting the bundled offline Spicetify 2.46.7 package.");
                await ExtractBundledSpicetifyAsync(ct);
#else
                progress.Report(new ProgressUpdate { StatusKey = "step.spicetify.download" });
                EmitLog(progress, "Spicetify not found. Downloading the latest official release from GitHub.");
                await DownloadSpicetifyAsync(progress, ct);
#endif
                spicetify = Paths.SpicetifyExe;
                if (!File.Exists(spicetify))
                {
                    throw new InstallerException("error.spicetify_download", "spicetify.exe was not found after extraction.");
                }
                EmitLog(progress, "Spicetify runtime is ready.");
            }
            else
            {
                EmitLog(progress, "Spicetify runtime found: " + spicetify);
            }

            if (!string.Equals(Path.GetFullPath(Paths.SpotifyExe), Path.GetFullPath(Paths.DefaultSpotifyExe), StringComparison.OrdinalIgnoreCase))
            {
                EmitLog(progress, "Configuring Spicetify for Spotify at " + Paths.SpotifyDir);
                RunProcess(spicetify, SpicetifyArgs("config", "spotify_path", Paths.SpotifyDir), 60000);
                RunProcess(spicetify, SpicetifyArgs("config", "prefs_path", Path.Combine(Paths.SpotifyDir, "prefs")), 60000);
            }

            bool hadBackup = File.Exists(Paths.BackupPath);
            if (!hadBackup || BackupIsStale())
            {
                progress.Report(new ProgressUpdate { StatusKey = "step.backup" });
                EmitLog(progress, hadBackup ? "Spotify version changed. Refreshing Spotify backup." : "Creating Spotify backup.");
                var backupResult = RunProcess(spicetify, SpicetifyArgs("backup"), 180000);
                AppendOutput(progress, backupResult.Output);
                if (backupResult.ExitCode != 0 || !File.Exists(Paths.BackupPath))
                {
                    throw new InstallerException("error.backup", backupResult.Output);
                }
                EmitLog(progress, hadBackup ? "Spotify backup refreshed." : "Spotify backup created.");
            }
            else
            {
                EmitLog(progress, "Spotify backup is up to date.");
            }

            progress.Report(new ProgressUpdate { StatusKey = "step.write" });
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Paths.ExtensionConfigPath)!);
                string content = template.Replace("__SRL_LANG__", lang).Replace("__SRL_CONTROL_MENU__", control).Replace("__SRL_CONTROL_ICONS__", controlIcons).Replace("__SRL_NATIVE_MENU__", native).Replace("__SRL_CUSTOM_CONFIG_B64__", customBase64).Replace("__SRL_CUSTOM_HASH__", customHash);
                File.WriteAllText(Paths.ExtensionConfigPath, content, new UTF8Encoding(false));
            }
            catch (Exception ex)
            {
                throw new InstallerException("error.extension", ex.Message);
            }
            if (!File.Exists(Paths.ExtensionConfigPath))
            {
                throw new InstallerException("error.extension", "Extension file was not created.");
            }
            EmitLog(progress, "Extension script written: " + Paths.ExtensionConfigPath);

            progress.Report(new ProgressUpdate { StatusKey = "step.config" });
            var configResult = RunProcess(spicetify, SpicetifyArgs("config", "extensions", "repeat-lock.js"), 60000);
            AppendOutput(progress, configResult.Output);
            if (configResult.ExitCode != 0)
            {
                throw new InstallerException("error.config", configResult.Output);
            }
            EmitLog(progress, "Extension registered in Spicetify configuration.");

            progress.Report(new ProgressUpdate { StatusKey = "step.apply" });
            var applyResult = RunProcess(spicetify, SpicetifyArgs("apply"), 180000);
            AppendOutput(progress, applyResult.Output);
            if (applyResult.ExitCode != 0)
            {
                throw new InstallerException("error.apply", applyResult.Output);
            }
            EmitLog(progress, "Spicetify apply finished.");

            progress.Report(new ProgressUpdate { StatusKey = "step.verify" });
            if (!File.Exists(Paths.InjectedExtensionPath))
            {
                throw new InstallerException("error.inject", "Injected extension file was not found: " + Paths.InjectedExtensionPath);
            }
            EmitLog(progress, "Injected extension verified.");

            progress.Report(new ProgressUpdate { StatusKey = "step.start" });
            StartSpotify();
            EmitLog(progress, "Spotify started.");
            progress.Report(new ProgressUpdate { StatusKey = "done.install", LogLine = "[done] Installation complete." });
        }
        catch
        {
            StartSpotify();
            throw;
        }
    }

    public static Task UninstallAsync(IProgress<ProgressUpdate> progress, CancellationToken ct = default)
    {
        return Task.Run(() =>
        {
            progress.Report(new ProgressUpdate { StatusKey = "unstep.closing" });
            KillSpotify();
            EmitLog(progress, "Spotify closed.");

            progress.Report(new ProgressUpdate { StatusKey = "unstep.restore" });
            bool restored = false;
            string? spicetify = FindSpicetify();
            if (spicetify != null)
            {
                try
                {
                    var restoreResult = RunProcess(spicetify, SpicetifyArgs("restore"), 120000);
                    AppendOutput(progress, restoreResult.Output);
                    if (restoreResult.ExitCode == 0)
                    {
                        restored = true;
                        EmitLog(progress, "Spotify restored with spicetify restore.");
                    }
                    else
                    {
                        EmitLog(progress, "spicetify restore exited with code " + restoreResult.ExitCode + ". Trying manual restore.");
                    }
                }
                catch (Exception ex)
                {
                    EmitLog(progress, "spicetify restore failed: " + ex.Message);
                }
            }
            if (!restored && File.Exists(Paths.BackupPath))
            {
                try
                {
                    if (Directory.Exists(Paths.SpotifyXpuiDir)) Directory.Delete(Paths.SpotifyXpuiDir, true);
                    if (File.Exists(Paths.SpotifyXpuiSpa)) File.Delete(Paths.SpotifyXpuiSpa);
                    Directory.CreateDirectory(Paths.SpotifyAppsDir);
                    File.Copy(Paths.BackupPath, Paths.SpotifyXpuiSpa, true);
                    restored = true;
                    EmitLog(progress, "Spotify restored from backup file.");
                }
                catch (Exception ex)
                {
                    EmitLog(progress, "Manual restore failed: " + ex.Message);
                }
            }
            if (!restored)
            {
                TryCleanInjectedIndex(progress);
                EmitLog(progress, "No Spotify backup was available. Skipped client restore.");
            }

            progress.Report(new ProgressUpdate { StatusKey = "unstep.cleanup" });
            TryDeleteFile(Paths.ExtensionConfigPath, progress);
            TryDeleteFile(Paths.InjectedExtensionPath, progress);
            TryDeleteDirectory(Paths.SpicetifyDir, progress);
            TryDeleteDirectory(Paths.SpicetifyConfigDir, progress);
            EmitLog(progress, "Spicetify and extension files removed.");

            progress.Report(new ProgressUpdate { StatusKey = "unstep.start" });
            StartSpotify();
            progress.Report(new ProgressUpdate { StatusKey = "done.uninstall", LogLine = "[done] Uninstall complete." });
        }, ct);
    }

    private static string ReadExtensionTemplate()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("repeat-lock.js");
        if (stream == null)
        {
            throw new InstallerException("error.extension", "Embedded extension template is missing.");
        }
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static async Task DownloadSpicetifyAsync(IProgress<ProgressUpdate> progress, CancellationToken ct)
    {
        string zipPath = Path.Combine(Path.GetTempPath(), "srl-spicetify-" + Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/repos/spicetify/cli/releases/latest");
            request.Headers.Accept.ParseAdd("application/vnd.github+json");
            using var response = await Http.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
            var doc = JsonCodec.Parse(await response.Content.ReadAsStringAsync());
            string tag = doc.Kind == JsonNode.NodeKind.Object && doc.TryGet("tag_name", out var tagProp) && tagProp.Kind == JsonNode.NodeKind.String ? tagProp.StringValue : "";
            string version = tag.TrimStart('v', 'V');
            if (string.IsNullOrWhiteSpace(version))
            {
                throw new InvalidOperationException("Latest Spicetify release tag is empty.");
            }
            string arch = string.Equals(Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE"), "ARM64", StringComparison.OrdinalIgnoreCase) ? "arm64" : "x64";
            string url = "https://github.com/spicetify/cli/releases/download/v" + version + "/spicetify-" + version + "-windows-" + arch + ".zip";
            EmitLog(progress, "Downloading " + url);
            using var download = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
            download.EnsureSuccessStatusCode();
            using (var file = File.Create(zipPath))
            {
                await download.Content.CopyToAsync(file);
            }
            Directory.CreateDirectory(Paths.SpicetifyDir);
            ExtractZipOverwrite(zipPath, Paths.SpicetifyDir);
            EmitLog(progress, "Spicetify " + version + " extracted to " + Paths.SpicetifyDir);
        }
        catch (InstallerException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InstallerException("error.spicetify_download", ex.Message);
        }
        finally
        {
            try
            {
                if (File.Exists(zipPath)) File.Delete(zipPath);
            }
            catch
            {
            }
        }
    }

    private static Task ExtractBundledSpicetifyAsync(CancellationToken ct)
    {
#if OFFLINE_EDITION
        return Task.Run(() =>
        {
            string zipPath = Path.Combine(Path.GetTempPath(), "srl-spicetify-bundled-" + Guid.NewGuid().ToString("N") + ".zip");
            try
            {
                using var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("spicetify.zip");
                if (resource == null)
                {
                    throw new InstallerException("error.offline_bundle", "Embedded spicetify.zip resource is missing.");
                }
                using (var file = File.Create(zipPath))
                {
                    resource.CopyTo(file);
                }
                Directory.CreateDirectory(Paths.SpicetifyDir);
                ExtractZipOverwrite(zipPath, Paths.SpicetifyDir);
            }
            catch (InstallerException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InstallerException("error.offline_bundle", ex.Message);
            }
            finally
            {
                try
                {
                    if (File.Exists(zipPath)) File.Delete(zipPath);
                }
                catch
                {
                }
            }
        }, ct);
#else
        return Task.FromException(new InstallerException("error.offline_bundle", "Bundled Spicetify is only available in the Offline Full edition."));
#endif
    }

    private static string? FindSpicetify()
    {
        if (File.Exists(Paths.SpicetifyExe)) return Paths.SpicetifyExe;
        string? pathEnv = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrEmpty(pathEnv)) return null;
        foreach (var raw in pathEnv.Split(Path.PathSeparator))
        {
            string dir = raw.Trim().Trim('"');
            if (dir.Length == 0) continue;
            try
            {
                string candidate = Path.Combine(dir, "spicetify.exe");
                if (File.Exists(candidate)) return candidate;
            }
            catch
            {
            }
        }
        return null;
    }

    private static bool AdminMode()
    {
        try
        {
            return IsUserAnAdmin();
        }
        catch
        {
            return false;
        }
    }

    private static List<string> SpicetifyArgs(params string[] args)
    {
        var result = new List<string>();
        if (AdminMode()) result.Add("--bypass-admin");
        result.AddRange(args);
        return result;
    }

    private sealed record ProcessResult(int ExitCode, string Output);

    private static void ExtractZipOverwrite(string zipPath, string targetDir)
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "srl-unzip-" + Guid.NewGuid().ToString("N"));
        try
        {
            ZipFile.ExtractToDirectory(zipPath, tempDir);
            CopyDirectoryOverwrite(tempDir, targetDir);
        }
        finally
        {
            try
            {
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
            }
            catch
            {
            }
        }
    }

    private static void CopyDirectoryOverwrite(string sourceDir, string targetDir)
    {
        Directory.CreateDirectory(targetDir);
        foreach (var file in Directory.GetFiles(sourceDir))
        {
            File.Copy(file, Path.Combine(targetDir, Path.GetFileName(file)), true);
        }
        foreach (var dir in Directory.GetDirectories(sourceDir))
        {
            CopyDirectoryOverwrite(dir, Path.Combine(targetDir, Path.GetFileName(dir)));
        }
    }

    private static string QuoteArguments(IEnumerable<string> args)
    {
        var parts = new List<string>();
        foreach (var arg in args) parts.Add(QuoteArgument(arg));
        return string.Join(" ", parts);
    }

    private static string QuoteArgument(string arg)
    {
        if (string.IsNullOrEmpty(arg)) return "\"\"";
        if (arg.IndexOfAny(new[] { ' ', '\t', '\n', '\v', '"' }) < 0) return arg;
        var sb = new StringBuilder();
        sb.Append('"');
        int backslashes = 0;
        foreach (char c in arg)
        {
            if (c == '\\')
            {
                backslashes++;
                continue;
            }
            if (c == '"')
            {
                sb.Append('\\', backslashes * 2 + 1);
                sb.Append('"');
                backslashes = 0;
                continue;
            }
            if (backslashes > 0)
            {
                sb.Append('\\', backslashes);
                backslashes = 0;
            }
            sb.Append(c);
        }
        if (backslashes > 0) sb.Append('\\', backslashes * 2);
        sb.Append('"');
        return sb.ToString();
    }

    private static ProcessResult RunProcess(string fileName, IEnumerable<string> args, int timeoutMs)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = QuoteArguments(args),
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        using var process = new Process { StartInfo = startInfo };
        process.Start();
        var outTask = process.StandardOutput.ReadToEndAsync();
        var errTask = process.StandardError.ReadToEndAsync();
        if (!process.WaitForExit(timeoutMs))
        {
            try
            {
                process.Kill();
            }
            catch
            {
            }
            throw new InstallerException("error.generic", fileName + " timed out after " + timeoutMs + " ms.");
        }
        string outText = AnsiRegex.Replace(outTask.GetAwaiter().GetResult(), "");
        string errText = AnsiRegex.Replace(errTask.GetAwaiter().GetResult(), "");
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(outText)) parts.Add(outText.Trim());
        if (!string.IsNullOrWhiteSpace(errText)) parts.Add(errText.Trim());
        return new ProcessResult(process.ExitCode, string.Join(Environment.NewLine, parts));
    }

    private static void KillSpotify()
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "taskkill",
                Arguments = "/IM Spotify.exe /F",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            using var process = Process.Start(startInfo);
            process?.WaitForExit(5000);
        }
        catch
        {
        }
        var sw = Stopwatch.StartNew();
        while (SpotifyRunning() && sw.ElapsedMilliseconds < 15000)
        {
            Thread.Sleep(250);
        }
    }

    private static bool SpotifyRunning()
    {
        var processes = Process.GetProcessesByName("Spotify");
        try
        {
            return processes.Length > 0;
        }
        finally
        {
            foreach (var p in processes) p.Dispose();
        }
    }

    private static void StartSpotify()
    {
        try
        {
            if (!File.Exists(Paths.SpotifyExe)) return;
            if (SpotifyRunning()) return;
            Thread.Sleep(700);
            Process.Start(new ProcessStartInfo(Paths.SpotifyExe) { UseShellExecute = true });
        }
        catch
        {
        }
    }

    private static void AppendOutput(IProgress<ProgressUpdate> progress, string output)
    {
        if (string.IsNullOrWhiteSpace(output)) return;
        foreach (var line in output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            string cleaned = line.Trim();
            if (cleaned.Length == 0) continue;
            EmitLog(progress, "  " + cleaned);
        }
    }

    private static void EmitLog(IProgress<ProgressUpdate> progress, string line)
    {
        progress.Report(new ProgressUpdate { LogLine = line });
    }

    private static void TryDeleteFile(string path, IProgress<ProgressUpdate> progress)
    {
        try
        {
            if (File.Exists(path)) File.Delete(path);
        }
        catch (Exception ex)
        {
            EmitLog(progress, "Could not delete " + path + ": " + ex.Message);
        }
    }

    private static void TryDeleteDirectory(string path, IProgress<ProgressUpdate> progress)
    {
        try
        {
            if (Directory.Exists(path)) Directory.Delete(path, true);
        }
        catch (Exception ex)
        {
            EmitLog(progress, "Could not delete " + path + ": " + ex.Message);
        }
    }

    private static void TryCleanInjectedIndex(IProgress<ProgressUpdate> progress)
    {
        try
        {
            string index = Path.Combine(Paths.SpotifyXpuiDir, "index.html");
            if (!File.Exists(index)) return;
            string content = File.ReadAllText(index);
            string updated = Regex.Replace(content, "(?m)^.*extensions/repeat-lock\\.js.*\\r?\\n?", "");
            updated = updated.Replace("\"repeat-lock.js\",", "");
            if (!string.Equals(content, updated, StringComparison.Ordinal))
            {
                File.WriteAllText(index, updated, new UTF8Encoding(false));
                EmitLog(progress, "Removed extension references from injected index.html.");
            }
        }
        catch (Exception ex)
        {
            EmitLog(progress, "Could not clean index.html: " + ex.Message);
        }
    }
}