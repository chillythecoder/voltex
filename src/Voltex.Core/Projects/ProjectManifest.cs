using System.Text.Json;
using System.Text.Json.Serialization;

namespace Voltex.Core.Projects;

public sealed class ProjectManifest
{
    public string Name { get; set; } = "New Voltex Game";
    public string EngineVersion { get; set; } = "1.0.0";
    public string DisplayVersion { get; set; } = "1.0 Zero";
    public string Template { get; set; } = "2D Platformer";
    public string StartupScene { get; set; } = "Scenes/Main.scene.json";
    public string ScriptLanguage { get; set; } = "C#";
    public int TargetWidth { get; set; } = 320;
    public int TargetHeight { get; set; } = 180;
    public bool PixelPerfect { get; set; } = true;
    public string[] BuildTargets { get; set; } = ["win-x64", "osx-x64", "linux-x64", "android-arm64"];
}

public sealed class VoltexProject
{
    public const string ManifestFileName = "project.voltex.json";
    public string RootPath { get; }
    public ProjectManifest Manifest { get; private set; }
    private VoltexProject(string rootPath, ProjectManifest manifest) { RootPath = rootPath; Manifest = manifest; }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task<VoltexProject> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        var fullPath = Directory.Exists(path) ? Path.Combine(path, ManifestFileName) : path;
        if (!File.Exists(fullPath)) throw new FileNotFoundException("A Voltex project manifest could not be found.", fullPath);
        var json = await File.ReadAllTextAsync(fullPath, cancellationToken);
        var manifest = JsonSerializer.Deserialize<ProjectManifest>(json, JsonOptions)
            ?? throw new InvalidDataException("The project manifest is empty or invalid.");
        return new VoltexProject(Path.GetDirectoryName(Path.GetFullPath(fullPath))!, manifest);
    }

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(RootPath);
        var json = JsonSerializer.Serialize(Manifest, JsonOptions);
        await File.WriteAllTextAsync(Path.Combine(RootPath, ManifestFileName), json, cancellationToken);
    }
}
