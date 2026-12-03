using System.Net.Http.Headers;
using System.Text.Json;

namespace Voltex.Core.Updates;

public sealed record ReleaseAsset(string Name, string DownloadUrl, long Size);
public sealed record VoltexRelease(string TagName, string Name, string HtmlUrl, DateTimeOffset PublishedAt, IReadOnlyList<ReleaseAsset> Assets);

public sealed class ReleaseClient(HttpClient? httpClient = null)
{
    private readonly HttpClient _http = httpClient ?? new HttpClient();
    private const string ReleasesEndpoint = "https://api.github.com/repos/chillythecoder/voltex/releases";

    public async Task<IReadOnlyList<VoltexRelease>> GetReleasesAsync(CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, ReleasesEndpoint);
        request.Headers.UserAgent.Add(new ProductInfoHeaderValue("VoltexHub", "1.0"));
        using var response = await _http.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode) return [];
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        return document.RootElement.EnumerateArray().Select(item => new VoltexRelease(
            item.TryGetProperty("tag_name", out var tag) ? tag.GetString() ?? "" : "",
            item.TryGetProperty("name", out var name) ? name.GetString() ?? "" : "",
            item.TryGetProperty("html_url", out var url) ? url.GetString() ?? "" : "",
            item.TryGetProperty("published_at", out var date) && DateTimeOffset.TryParse(date.GetString(), out var parsed) ? parsed : DateTimeOffset.MinValue,
            item.TryGetProperty("assets", out var assets) ? assets.EnumerateArray().Select(a => new ReleaseAsset(
                a.GetProperty("name").GetString() ?? "",
                a.GetProperty("browser_download_url").GetString() ?? "",
                a.GetProperty("size").GetInt64())).ToArray() : []
        )).ToArray();
    }
}
