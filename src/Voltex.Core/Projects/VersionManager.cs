using System.IO.Compression;
using System.Formats.Tar;
using Voltex.Core.Updates;

namespace Voltex.Core.Projects;

public sealed class VersionManager(string? installRoot = null)
{
    public string InstallRoot { get; } = installRoot ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Voltex", "versions");
    public IReadOnlyList<string> GetInstalledVersions()
    {
        if (!Directory.Exists(InstallRoot)) return [];
        return Directory.GetDirectories(InstallRoot).Select(Path.GetFileName).Where(x => x is not null).Cast<string>().OrderDescending().ToArray();
    }

    public async Task InstallReleaseAsync(VoltexRelease release, string assetName, CancellationToken cancellationToken = default)
    {
        var asset = release.Assets.FirstOrDefault(a => string.Equals(a.Name, assetName, StringComparison.OrdinalIgnoreCase))
            ?? throw new FileNotFoundException($"The release does not contain '{assetName}'.");
        Directory.CreateDirectory(InstallRoot);
        var destination = Path.Combine(InstallRoot, Sanitize(release.TagName));
        var staging = destination + ".staging";
        if (Directory.Exists(staging)) Directory.Delete(staging, true);
        Directory.CreateDirectory(staging);
        using var http = new HttpClient();
        using var response = await http.GetAsync(asset.DownloadUrl, cancellationToken);
        response.EnsureSuccessStatusCode();
        var archivePath = Path.Combine(InstallRoot, asset.Name);
        await using (var file = File.Create(archivePath))
            await response.Content.CopyToAsync(file, cancellationToken);
        if (asset.Name.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase))
        {
            await using var source = File.OpenRead(archivePath);
            await using var gzip = new GZipStream(source, CompressionMode.Decompress);
            TarFile.ExtractToDirectory(gzip, staging, overwriteFiles: true);
        }
        else
        {
            ZipFile.ExtractToDirectory(archivePath, staging, overwriteFiles: true);
        }
        File.Delete(archivePath);
        if (Directory.Exists(destination)) Directory.Delete(destination, true);
        Directory.Move(staging, destination);
    }

    private static string Sanitize(string value) => string.Concat(value.Select(c => char.IsLetterOrDigit(c) || c is '.' or '-' or '_' ? c : '-'));
}
