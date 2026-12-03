namespace Voltex.Core.Assets;

public sealed class SpriteDocumentEditor
{
    public void SetPixel(SpriteDocument document, int frameIndex, int x, int y, int paletteIndex)
    {
        Validate(document, frameIndex, x, y);
        if (paletteIndex < -1 || paletteIndex >= document.Palette.Count) throw new ArgumentOutOfRangeException(nameof(paletteIndex));
        var frame = document.Frames[frameIndex];
        EnsurePixels(document, frame);
        frame.Pixels[y * document.Width + x] = paletteIndex;
    }

    public int GetPixel(SpriteDocument document, int frameIndex, int x, int y)
    {
        Validate(document, frameIndex, x, y);
        var frame = document.Frames[frameIndex];
        EnsurePixels(document, frame);
        return frame.Pixels[y * document.Width + x];
    }

    public void AddFrame(SpriteDocument document, int sourceFrame = 0)
    {
        if (document.Frames.Count == 0) document.Frames.Add(new SpriteFrame { Pixels = Enumerable.Repeat(-1, document.Width * document.Height).ToArray() });
        sourceFrame = Math.Clamp(sourceFrame, 0, document.Frames.Count - 1);
        var source = document.Frames[sourceFrame];
        EnsurePixels(document, source);
        document.Frames.Add(new SpriteFrame { DurationMs = source.DurationMs, Pixels = source.Pixels.ToArray() });
    }

    public void AddLayer(SpriteDocument document, string name) => document.Layers.Add(new SpriteLayer { Name = string.IsNullOrWhiteSpace(name) ? $"Layer {document.Layers.Count + 1}" : name });

    private static void Validate(SpriteDocument document, int frameIndex, int x, int y)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (x < 0 || x >= document.Width || y < 0 || y >= document.Height) throw new ArgumentOutOfRangeException(nameof(x), "Pixel is outside the sprite canvas.");
        if (frameIndex < 0 || frameIndex >= document.Frames.Count) throw new ArgumentOutOfRangeException(nameof(frameIndex));
    }

    private static void EnsurePixels(SpriteDocument document, SpriteFrame frame)
    {
        if (frame.Pixels.Length == document.Width * document.Height) return;
        var resized = Enumerable.Repeat(-1, document.Width * document.Height).ToArray();
        Array.Copy(frame.Pixels, resized, Math.Min(frame.Pixels.Length, resized.Length));
        frame.Pixels = resized;
    }
}
