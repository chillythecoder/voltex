using Voltex.Core.Physics;

namespace Voltex.Core.Engine;

public sealed class SceneRuntime(Scene scene)
{
    public Scene Scene { get; } = scene ?? throw new ArgumentNullException(nameof(scene));
    public PhysicsWorld2D Physics { get; } = new();
    public bool IsRunning { get; private set; }
    public void Start()
    {
        IsRunning = true;
        foreach (var component in Scene.Objects.SelectMany(o => o.Components).Where(c => c.Enabled)) component.OnAwake();
    }
    public void Update(float deltaSeconds)
    {
        if (!IsRunning) return;
        foreach (var component in Scene.Objects.Where(o => o.Active).SelectMany(o => o.Components).Where(c => c.Enabled)) component.OnUpdate(deltaSeconds);
        Physics.Gravity = Scene.Gravity;
        Physics.Step(Scene, deltaSeconds);
    }
    public void Stop() => IsRunning = false;
}
