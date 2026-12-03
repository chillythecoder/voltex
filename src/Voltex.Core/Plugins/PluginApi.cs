using System.Reflection;
using System.Runtime.Loader;
using Voltex.Core.Engine;

namespace Voltex.Core.Plugins;

public interface IVoltexPlugin
{
    string Id { get; }
    string Name { get; }
    string Version { get; }
    void Initialize(PluginContext context);
    void Shutdown() { }
}

public sealed class PluginContext
{
    private readonly List<(string Name, Action Action)> _actions = [];
    public IReadOnlyList<(string Name, Action Action)> Actions => _actions;
    public void RegisterComponent(string displayName, Func<SceneComponent> factory) => ComponentRegistry.Register(displayName, factory);
    public void RegisterEditorAction(string displayName, Action action) => _actions.Add((displayName, action));
}

public sealed class PluginManager : IDisposable
{
    private readonly List<(AssemblyLoadContext Context, IVoltexPlugin Plugin)> _loaded = [];
    public IReadOnlyList<IVoltexPlugin> LoadedPlugins => _loaded.Select(x => x.Plugin).ToArray();

    public IReadOnlyList<string> LoadFromDirectory(string directory, PluginContext context)
    {
        var errors = new List<string>();
        if (!Directory.Exists(directory)) return errors;
        foreach (var dll in Directory.EnumerateFiles(directory, "*.dll", SearchOption.TopDirectoryOnly))
        {
            AssemblyLoadContext? loadContext = null;
            try
            {
                loadContext = new AssemblyLoadContext($"VoltexPlugin:{Path.GetFileNameWithoutExtension(dll)}", isCollectible: true);
                var assembly = loadContext.LoadFromAssemblyPath(Path.GetFullPath(dll));
                var pluginTypes = assembly.GetTypes().Where(t => !t.IsAbstract && typeof(IVoltexPlugin).IsAssignableFrom(t));
                foreach (var type in pluginTypes)
                {
                    if (Activator.CreateInstance(type) is not IVoltexPlugin plugin) continue;
                    plugin.Initialize(context);
                    _loaded.Add((loadContext, plugin));
                }
            }
            catch (Exception ex)
            {
                errors.Add($"{Path.GetFileName(dll)}: {ex.GetBaseException().Message}");
                loadContext?.Unload();
            }
        }
        return errors;
    }

    public void Dispose()
    {
        foreach (var (context, plugin) in _loaded.AsEnumerable().Reverse())
        {
            try { plugin.Shutdown(); } catch { /* Continue unloading other plugins. */ }
            context.Unload();
        }
        _loaded.Clear();
    }
}
