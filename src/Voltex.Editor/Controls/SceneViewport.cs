using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Voltex.Core.Engine;

namespace Voltex.Editor.Controls;

public sealed class SceneViewport : Control
{
    private readonly Dictionary<string, Bitmap> _textureCache = new(StringComparer.OrdinalIgnoreCase);
    public Scene? Scene { get; set; }
    public string? ProjectRoot { get; set; }
    public Guid? SelectedObjectId { get; set; }
    public bool ShowGrid { get; set; } = true;
    public int WorldWidth { get; set; } = 320;
    public int WorldHeight { get; set; } = 180;

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        context.DrawRectangle(new SolidColorBrush(Color.Parse("#11151E")), null, Bounds);
        if (Bounds.Width <= 1 || Bounds.Height <= 1) return;

        var scale = Math.Min(Bounds.Width / WorldWidth, Bounds.Height / WorldHeight);
        var origin = new Point((Bounds.Width - WorldWidth * scale) / 2, (Bounds.Height - WorldHeight * scale) / 2);
        var worldRect = new Rect(origin.X, origin.Y, WorldWidth * scale, WorldHeight * scale);
        context.DrawRectangle(new SolidColorBrush(Color.Parse("#0D1118")), null, worldRect);

        if (ShowGrid)
        {
            var thin = new Pen(new SolidColorBrush(Color.Parse("#202A37")), 1);
            var thick = new Pen(new SolidColorBrush(Color.Parse("#2B394A")), 1);
            for (var x = 0; x <= WorldWidth; x += 16)
                context.DrawLine(x % 80 == 0 ? thick : thin, new Point(origin.X + x * scale, origin.Y), new Point(origin.X + x * scale, origin.Y + WorldHeight * scale));
            for (var y = 0; y <= WorldHeight; y += 16)
                context.DrawLine(y % 80 == 0 ? thick : thin, new Point(origin.X, origin.Y + y * scale), new Point(origin.X + WorldWidth * scale, origin.Y + y * scale));
        }

        if (Scene is null) return;
        foreach (var gameObject in Scene.Objects.Where(o => o.Active).OrderBy(o => o.GetComponent<SpriteRenderer2D>()?.SortingOrder ?? 0))
        {
            var sprite = gameObject.GetComponent<SpriteRenderer2D>();
            var box = gameObject.GetComponent<BoxCollider2D>();
            var circle = gameObject.GetComponent<CircleCollider2D>();
            var position = gameObject.Transform.Position;
            var width = sprite is not null ? 16f : box?.Size.X ?? (circle is not null ? circle.Radius * 2 : 10f);
            var height = sprite is not null ? 16f : box?.Size.Y ?? (circle is not null ? circle.Radius * 2 : 10f);
            var centerX = position.X + (box?.Offset.X ?? circle?.Offset.X ?? 0);
            var centerY = position.Y + (box?.Offset.Y ?? circle?.Offset.Y ?? 0);
            var destination = new Rect(
                origin.X + (centerX - width / 2f) * scale,
                origin.Y + (centerY - height / 2f) * scale,
                Math.Max(1, width * scale), Math.Max(1, height * scale));

            if (sprite?.Sprite is { Length: > 0 } spritePath && TryGetTexture(spritePath, out var bitmap))
            {
                context.DrawImage(bitmap, new Rect(0, 0, bitmap.Size.Width, bitmap.Size.Height), destination);
            }
            else if (box is not null)
            {
                var color = gameObject.GetComponent<Rigidbody2D>() is null ? "#536B80" : "#20BBD8";
                context.DrawRectangle(new SolidColorBrush(Color.Parse(color)), null, destination);
            }
            else if (sprite is not null || circle is not null)
            {
                context.DrawEllipse(new SolidColorBrush(Color.Parse("#20D7F4")), null,
                    new Point(destination.X + destination.Width / 2, destination.Y + destination.Height / 2),
                    destination.Width / 2, destination.Height / 2);
            }

            if (SelectedObjectId == gameObject.Id)
                context.DrawRectangle(null, new Pen(new SolidColorBrush(Color.Parse("#F3D27A")), 2), destination);
        }
    }

    private bool TryGetTexture(string relativePath, out Bitmap bitmap)
    {
        bitmap = null!;
        if (string.IsNullOrWhiteSpace(ProjectRoot)) return false;
        var path = Path.GetFullPath(Path.Combine(ProjectRoot, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        if (!File.Exists(path)) return false;
        if (!_textureCache.TryGetValue(path, out bitmap!))
        {
            try { bitmap = new Bitmap(path); _textureCache[path] = bitmap; }
            catch { return false; }
        }
        return true;
    }
}
