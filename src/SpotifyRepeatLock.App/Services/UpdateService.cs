using System.Net.Http;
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
        client.DefaultRequestHeaders.UserAgent.ParseAdd("SpotifyRepeatLock/2.3.1");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    public static async Task<UpdateCheckResult> CheckLatestAsync(bool includePrereleases = false, CancellationToken ct = default)
    {
        try
        {
            string endpoint = includePrereleases
                ? "https://api.github.com/repos/CHTTSWIT/SpotifyRepeatLock/releases?per_page=30"
                : "https://api.github.com/repos/CHTTSWIT/SpotifyRepeatLock/releases/latest";
            using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            using var response = await Http.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
            var root = JsonCodec.Parse(await response.Content.ReadAsStringAsync());
            string tag = "";
            string url = "";
            if (includePrereleases)
            {
                if (root.Kind != JsonNode.NodeKind.Array) throw new InvalidOperationException("Unexpected update response.");
                foreach (var release in root.Items)
                {
                    if (release.Kind != JsonNode.NodeKind.Object) continue;
                    if (release.TryGet("draft", out var draftProp) && draftProp.Kind == JsonNode.NodeKind.Bool && draftProp.BoolValue) continue;
                    string candidateTag = release.TryGet("tag_name", out var tagProp) && tagProp.Kind == JsonNode.NodeKind.String ? tagProp.StringValue : "";
                    if (string.IsNullOrWhiteSpace(candidateTag)) continue;
                    if (string.IsNullOrWhiteSpace(tag) || IsNewer(candidateTag, tag))
                    {
                        tag = candidateTag.Trim();
                        url = release.TryGet("html_url", out var urlProp) && urlProp.Kind == JsonNode.NodeKind.String ? urlProp.StringValue : "";
                    }
                }
            }
            else
            {
                if (root.Kind != JsonNode.NodeKind.Object) throw new InvalidOperationException("Unexpected update response.");
                tag = root.TryGet("tag_name", out var tagProp) && tagProp.Kind == JsonNode.NodeKind.String ? tagProp.StringValue : "";
                url = root.TryGet("html_url", out var urlProp) && urlProp.Kind == JsonNode.NodeKind.String ? urlProp.StringValue : "";
            }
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
        return remote.Value.CompareTo(current.Value) > 0;
    }

    private readonly record struct ParsedVersion(Version Core, string? Pre, string[] PreParts) : IComparable<ParsedVersion>
    {
        public int CompareTo(ParsedVersion other)
        {
            int core = Core.CompareTo(other.Core);
            if (core != 0) return core;
            if (Pre == null && other.Pre == null) return 0;
            if (Pre == null) return 1;
            if (other.Pre == null) return -1;
            int len = Math.Min(PreParts.Length, other.PreParts.Length);
            for (int i = 0; i < len; i++)
            {
                int cmp = CompareIdentifier(PreParts[i], other.PreParts[i]);
                if (cmp != 0) return cmp;
            }
            return PreParts.Length.CompareTo(other.PreParts.Length);
        }

        private static int CompareIdentifier(string a, string b)
        {
            bool aNum = long.TryParse(a, out long av);
            bool bNum = long.TryParse(b, out long bv);
            if (aNum && bNum) return av.CompareTo(bv);
            if (aNum) return -1;
            if (bNum) return 1;
            return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
        }
    }

    private static ParsedVersion? ParseVersion(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var match = Regex.Match(value.Trim(), "^v?(\\d+)(?:\\.(\\d+))?(?:\\.(\\d+))?(?:-([0-9A-Za-z.-]+))?", RegexOptions.IgnoreCase);
        if (!match.Success) return null;
        int major = int.Parse(match.Groups[1].Value);
        int minor = match.Groups[2].Success ? int.Parse(match.Groups[2].Value) : 0;
        int build = match.Groups[3].Success ? int.Parse(match.Groups[3].Value) : 0;
        string? pre = match.Groups[4].Success ? match.Groups[4].Value : null;
        string[] parts = pre == null ? Array.Empty<string>() : pre.Split('.');
        return new ParsedVersion(new Version(major, minor, build), pre, parts);
    }
}