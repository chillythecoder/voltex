# Voltex Plugin API

A plugin is a .NET class library targeting `net10.0` and referencing `Voltex.Core`. Build the plugin and copy its DLL (plus private dependencies) into the game's `Plugins/` directory.

```csharp
using Voltex.Core.Engine;
using Voltex.Core.Plugins;

public sealed class ExamplePlugin : IVoltexPlugin
{
    public string Id => "sample.example";
    public string Name => "Example Plugin";
    public string Version => "1.0.0";

    public void Initialize(PluginContext context)
    {
        context.RegisterComponent("Health", () => new HealthComponent());
        context.RegisterEditorAction("Print plugin loaded", () => Console.WriteLine("Plugin ready"));
    }
}

public sealed class HealthComponent : SceneComponent
{
    public int MaxHealth { get; set; } = 100;
    public int CurrentHealth { get; set; } = 100;
}
```

`PluginContext` currently exposes custom component factories and editor actions. More extension points will be added for importers, build steps, inspectors, and dock panels.

**Security:** plugins run in-process with the permissions of the editor/game. Loading a plugin does not sandbox it. Prefer trusted and source-available plugins.
