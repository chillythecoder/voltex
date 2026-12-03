namespace Voltex.Core.Assets;

public sealed class AssetDatabase(string projectRoot)
{
    private static readonly HashSet<string> Supported = new(StringComparer.OrdinalIgnoreCase)
    { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".wav", ".mp3", ".ogg", ".ttf", ".otf", ".json", ".cs", ".fbx", ".obj", ".gltf", ".glb" };

    public IReadOnlyList<AssetEntry> Refresh()
    {
        if (!Directory.Exists(Path.Combine(projectRoot, "Assets"))) return [];
        return Directory.EnumerateFiles(Path.Combine(projectRoot, "Assets"), "*", SearchOption.AllDirectories)
            .Where(p => Supported.Contains(Path.GetExtension(p)))
            .Select(p => new FileInfo(p))
            .OrderBy(f => f.FullName)
            .Select(f => new AssetEntry(f.Name, Path.GetRelativePath(projectRoot, f.FullName).Replace('\\', '/'), f.Extension, f.Length))
            .ToArray();
    }
}
