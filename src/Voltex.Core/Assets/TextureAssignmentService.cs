namespace Voltex.Core.Assets;

public sealed record TextureDropResult(bool Applied, string TargetName, string Message);

public sealed class TextureAssignmentService
{
    public TextureDropResult Assign(string projectRoot, string texturePath, PrimitiveTarget target, MaterialAsset material)
    {
        ArgumentNullException.ThrowIfNull(material);
        var fullPath = Path.GetFullPath(Path.Combine(projectRoot, texturePath));
        if (!File.Exists(fullPath)) return new(false, target.ToString(), $"Texture was not found: {texturePath}");
        material.ApplyTexture(Path.GetRelativePath(projectRoot, fullPath).Replace('\\', '/'), target);
        return new(true, target.ToString(), $"Assigned {Path.GetFileName(texturePath)} to {target} material preview.");
    }
}
