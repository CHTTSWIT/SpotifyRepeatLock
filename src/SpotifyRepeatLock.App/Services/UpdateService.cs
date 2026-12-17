using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SpotifyRepeatLock.Services;

public sealed class UpdateCheckResult
{
    public bool Success { get; init; }
    public string LatestVersion { get; init; } = "";
    public string ReleaseUrl { get; init; } = "";
    public string Detail { get; init; } = "";
}

public static class UpdateService
{
    private static readonly HttpClient Http = CreateHttpClient();

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("SpotifyRepeatLock/2.3.0-beta.1");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    public static async Task<UpdateCheckResult> CheckLatestAsync(CancellationToken ct = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/repos/CHTTSWIT/SpotifyRepeatLock/releases/latest");
            using var response = await Http.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            string tag = doc.RootElement.TryGetProperty("tag_name", out var tagProp) ? tagProp.GetString() ?? "" : "";
            string url = doc.RootElement.TryGetProperty("html_url", out var urlProp) ? urlProp.GetString() ?? "" : "";
            if (string.IsNullOrWhiteSpace(tag))
            {
                return new UpdateCheckResult { Success = false, Detail = "Latest release tag is empty." };
            }
            return new UpdateCheckResult
            {
                Success = true,
                LatestVersion = tag.Trim(),
                ReleaseUrl = string.IsNullOrWhiteSpace(url) ? "https://github.com/CHTTSWIT/SpotifyRepeatLock/releases/latest" : url.Trim()
            };
        }
        catch (Exception ex)
        {
            return new UpdateCheckResult { Success = false, Detail = ex.Message };
        }
    }

    public static bool IsNewer(string? remoteVersion, string? currentVersion)
    {
        var remote = ParseVersion(remoteVersion);
        var current = ParseVersion(currentVersion);
        if (remote == null || current == null) return false;
        return remote > current;
    }

    private static Version? ParseVersion(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var match = Regex.Match(value.Trim(), "v?(\\d+)(?:\\.(\\d+))?(?:\\.(\\d+))?", RegexOptions.IgnoreCase);
        if (!match.Success) return null;
        int major = int.Parse(match.Groups[1].Value);
        int minor = match.Groups[2].Success ? int.Parse(match.Groups[2].Value) : 0;
        int build = match.Groups[3].Success ? int.Parse(match.Groups[3].Value) : 0;
        return new Version(major, minor, build);
    }
}