namespace Voltex.Core.Assets;

public sealed record AssetEntry(string Name, string RelativePath, string Extension, long SizeBytes);

public sealed class SpriteDocument
{
    public string Name { get; set; } = "Sprite";
    public int Width { get; set; } = 16;
    public int Height { get; set; } = 16;
    public List<string> Palette { get; set; } = ["#0B1021", "#FFFFFF", "#20D7F4", "#FFCE6A"];
    public List<SpriteLayer> Layers { get; set; } = [new SpriteLayer { Name = "Layer 1" }];
    public List<SpriteFrame> Frames { get; set; } = [new SpriteFrame { DurationMs = 120 }];
}

public sealed class SpriteLayer
{
    public string Name { get; set; } = "Layer";
    public bool Visible { get; set; } = true;
    public bool Locked { get; set; }
}

public sealed class SpriteFrame
{
    public int DurationMs { get; set; } = 120;
    // Palette indices: -1 is transparent.
    public int[] Pixels { get; set; } = [];
}

public sealed class AnimationClip
{
    public string Name { get; set; } = "New Animation";
    public bool Loop { get; set; } = true;
    public float FramesPerSecond { get; set; } = 12;
    public List<AnimationKeyframe> Keyframes { get; set; } = [];
}

public sealed record AnimationKeyframe(int Frame, string SpritePath, float Duration = 1f);

public sealed class TileMapDocument
{
    public string Name { get; set; } = "Tilemap";
    public int Width { get; set; } = 64;
    public int Height { get; set; } = 32;
    public int TileWidth { get; set; } = 16;
    public int TileHeight { get; set; } = 16;
    public int[] Cells { get; set; } = [];
    public List<TileLayer> Layers { get; set; } = [new TileLayer { Name = "Ground" }];
}

public sealed class TileLayer
{
    public string Name { get; set; } = "Layer";
    public bool Visible { get; set; } = true;
    public bool Collision { get; set; }
}

public enum PrimitiveTarget { Cube, Sphere, Block }
public sealed class MaterialAsset
{
    public string Name { get; set; } = "New Material";
    public string? TexturePath { get; set; }
    public string Tint { get; set; } = "#FFFFFF";
    public string Filter { get; set; } = "Nearest";
    public void ApplyTexture(string texturePath, PrimitiveTarget target)
    {
        if (string.IsNullOrWhiteSpace(texturePath)) throw new ArgumentException("Texture path is required.", nameof(texturePath));
        TexturePath = texturePath;
        Name = $"{Path.GetFileNameWithoutExtension(texturePath)}_{target}";
    }
}
