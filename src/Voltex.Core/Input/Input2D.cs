namespace Voltex.Core.Input;

public static class Input2D
{
    private static readonly object Gate = new();
    private static readonly HashSet<string> Down = new(StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<string> Pressed = new(StringComparer.OrdinalIgnoreCase);

    public static void SetAction(string action, bool isDown)
    {
        lock (Gate)
        {
            if (isDown)
            {
                if (Down.Add(action)) Pressed.Add(action);
            }
            else Down.Remove(action);
        }
    }

    public static bool IsDown(string action) { lock (Gate) return Down.Contains(action); }
    public static bool ConsumePressed(string action)
    {
        lock (Gate) return Pressed.Remove(action);
    }
    public static float GetAxis(string negativeAction, string positiveAction) => (IsDown(positiveAction) ? 1f : 0f) - (IsDown(negativeAction) ? 1f : 0f);
    public static void Clear()
    {
        lock (Gate) { Down.Clear(); Pressed.Clear(); }
    }
}
