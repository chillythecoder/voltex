using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Voltex.Editor.Controls;

public sealed class PixelCanvas : Control
{
    private const int GridSize = 16;
    private readonly string?[,] _pixels = new string?[GridSize, GridSize];
    private string _activeColor = "#20D7F4";
    public PixelCanvas()
    {
        for (var y = 4; y < 12; y++) for (var x = 5; x < 11; x++) _pixels[x, y] = "#20D7F4";
        for (var x = 6; x < 10; x++) _pixels[x, 5] = "#FFFFFF";
        PointerPressed += Paint;
        PointerMoved += PaintWhilePressed;
    }
    private void Paint(object? sender, PointerPressedEventArgs e) { DrawAt(e.GetPosition(this)); }
    private void PaintWhilePressed(object? sender, PointerEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) DrawAt(e.GetPosition(this));
    }
    private void DrawAt(Point point)
    {
        var cell = Math.Min(Bounds.Width, Bounds.Height) / GridSize;
        if (cell <= 0) return;
        var x = (int)(point.X / cell); var y = (int)(point.Y / cell);
        if (x >= 0 && x < GridSize && y >= 0 && y < GridSize) { _pixels[x, y] = _activeColor; InvalidateVisual(); }
    }
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        context.DrawRectangle(new SolidColorBrush(Color.Parse("#171D29")), null, Bounds);
        var cell = Math.Min(Bounds.Width, Bounds.Height) / GridSize;
        for (var y = 0; y < GridSize; y++) for (var x = 0; x < GridSize; x++)
        {
            var shade = (x + y) % 2 == 0 ? "#252D3A" : "#1D2531";
            context.DrawRectangle(new SolidColorBrush(Color.Parse(_pixels[x, y] ?? shade)), null, new Rect(x * cell, y * cell, cell - 1, cell - 1));
        }
    }
}
