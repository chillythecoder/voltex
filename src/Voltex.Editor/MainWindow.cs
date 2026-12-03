
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Voltex.Core.Assets;
using Voltex.Core.Engine;
using Voltex.Core.Input;
using Voltex.Core.Plugins;
using Voltex.Core.Projects;
using Voltex.Editor.Controls;

namespace Voltex.Editor;

public sealed class MainWindow : Window
{
    private readonly TextBlock _projectName = new() { Text = "NO PROJECT OPEN", Foreground = Brush("#94A3B8"), FontSize = 11 };
    private readonly ListBox _assets = new();
    private readonly ListBox _hierarchy = new();
    private readonly StackPanel _inspector = new() { Spacing = 10, Margin = new Thickness(12) };
    private readonly TextBlock _status = new() { Text = "Ready · Voltex 1.0 Zero", Foreground = Brush("#9AA7B8"), FontSize = 11 };
    private string? _projectRoot;
    private GameObject? _selected;
    private Scene _scene = new();
    private readonly SceneViewport _sceneViewport = new() { ShowGrid = true };
    private readonly SceneViewport _gameViewport = new() { ShowGrid = false };
    private readonly DispatcherTimer _playTimer = new() { Interval = TimeSpan.FromMilliseconds(16) };
    private SceneRuntime? _runtime;
    private readonly PluginManager _plugins = new();

    public MainWindow()
    {
        Title = "Voltex Editor — 1.0 Zero";
        Width = 1500;
        Height = 940;
        MinWidth = 1050;
        MinHeight = 700;
        Background = Brush("#0E121A");

        _sceneViewport.Scene = _scene;
        _gameViewport.Scene = _scene;
        _playTimer.Tick += (_, _) => AdvanceFrame();
        KeyDown += HandleGameKeyDown;
        KeyUp += HandleGameKeyUp;
        Content = BuildLayout();

        Opened += async (_, _) => await LoadProjectFromArgsAsync();
        Closed += (_, _) =>
        {
            _playTimer.Stop();
            Input2D.Clear();
            _plugins.Dispose();
        };
    }

    private Control BuildLayout()
    {
        var root = new DockPanel();

        var topBar = BuildTopBar();
        DockPanel.SetDock(topBar, Dock.Top);
        root.Children.Add(topBar);

        var footer = new Border
        {
            Background = Brush("#0C1017"),
            Padding = new Thickness(12, 6)
        };
        footer.Child = _status;
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(footer);

        var main = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("230,*,300"),
            RowDefinitions = new RowDefinitions("*,190")
        };

        var left = Panel("HIERARCHY", _hierarchy);
        Grid.SetColumn(left, 0);
        Grid.SetRow(left, 0);
        main.Children.Add(left);

        var center = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*")
        };

        var tabs = new TabControl();
        tabs.Items.Add(new TabItem { Header = "Scene", Content = _sceneViewport });
        tabs.Items.Add(new TabItem { Header = "Game", Content = _gameViewport });
        tabs.Items.Add(new TabItem { Header = "Sprite", Content = new PixelCanvas() });
        tabs.Items.Add(new TabItem { Header = "Animation", Content = ToolSurface("ANIMATION TIMELINE", "Frames · keyframes · playback · onion skin") });
        tabs.Items.Add(new TabItem { Header = "Tilemap", Content = ToolSurface("TILEMAP PAINTER", "Tile palette · layers · collision painting · autotile rules") });
        tabs.Items.Add(new TabItem { Header = "Audio", Content = ToolSurface("AUDIO WORKSPACE", "Waveform · sound effects · music patterns · mixer") });
        tabs.Items.Add(new TabItem { Header = "UI", Content = ToolSurface("UI CANVAS", "Canvas · anchors · buttons · labels · images · input controls") });
        tabs.Items.Add(new TabItem { Header = "Texture", Content = ToolSurface("TEXTURE / MATERIAL WORKSPACE", "Import a texture and assign it to a cube, sphere, or block preview target.") });

        Grid.SetRow(tabs, 1);
        center.Children.Add(tabs);

        var sceneToolbar = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Margin = new Thickness(8)
        };

        sceneToolbar.Children.Add(ActionButton("Play", (_, _) => StartPlayMode()));
        sceneToolbar.Children.Add(ActionButton("Pause", (_, _) => PausePlayMode()));
        sceneToolbar.Children.Add(ActionButton("Step", (_, _) => StepFrame()));
        sceneToolbar.Children.Add(ActionButton("2D", (_, _) => SetStatus("2D scene view selected.")));
        sceneToolbar.Children.Add(ActionButton("Import Asset", async (_, _) => await ImportAssetAsync()));

        Grid.SetRow(sceneToolbar, 0);
        center.Children.Add(sceneToolbar);

        Grid.SetColumn(center, 1);
        Grid.SetRow(center, 0);
        main.Children.Add(center);

        var inspectorPanel = Panel("INSPECTOR", _inspector);
        Grid.SetColumn(inspectorPanel, 2);
        Grid.SetRow(inspectorPanel, 0);
        main.Children.Add(inspectorPanel);

        var projectPanel = Panel("PROJECT · ASSETS", _assets);
        Grid.SetColumn(projectPanel, 0);
        Grid.SetColumnSpan(projectPanel, 3);
        Grid.SetRow(projectPanel, 1);
        main.Children.Add(projectPanel);

        root.Children.Add(main);
        return root;
    }

    private Control BuildTopBar()
    {
        var bar = new Border
        {
            Background = Brush("#101722"),
            Padding = new Thickness(10, 7),
            BorderBrush = Brush("#283342"),
            BorderThickness = new Thickness(0, 0, 0, 1)
        };

        var row = new DockPanel();

        var logoPath = Path.Combine(AppContext.BaseDirectory, "assets", "voltex-logo.png");

        Control logo = File.Exists(logoPath)
            ? new Image
            {
                Source = new Bitmap(logoPath),
                Width = 138,
                Height = 42,
                Stretch = Stretch.Uniform,
                Margin = new Thickness(4, 0, 18, 0)
            }
            : new TextBlock
            {
                Text = "VOLTEX",
                FontSize = 17,
                FontWeight = FontWeight.Bold,
                Foreground = Brush("#EAFBFF"),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(6, 0, 22, 0)
            };

        DockPanel.SetDock(logo, Dock.Left);
        row.Children.Add(logo);

        var right = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 7,
            VerticalAlignment = VerticalAlignment.Center
        };

        right.Children.Add(_projectName);
        right.Children.Add(ActionButton("Open C# in VS Code / Notepad", async (_, _) => await OpenSelectedScriptAsync()));
        right.Children.Add(ActionButton("Save Scene", async (_, _) => await SaveSceneAsync()));
        right.Children.Add(ActionButton("Build", (_, _) => SetStatus("Choose a build profile in Build Settings to publish for Windows, macOS, Linux, or Android.")));

        DockPanel.SetDock(right, Dock.Right);
        row.Children.Add(right);

        bar.Child = row;
        return bar;
    }

    private Control Panel(string title, Control body)
    {
        var stack = new DockPanel();

        var heading = new Border
        {
            Background = Brush("#171F2B"),
            Padding = new Thickness(10, 8)
        };

        heading.Child = new TextBlock
        {
            Text = title,
            FontSize = 11,
            FontWeight = FontWeight.Bold,
            Foreground = Brush("#AEBBCB")
        };

        DockPanel.SetDock(heading, Dock.Top);
        stack.Children.Add(heading);

        if (body == _assets)
        {
            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                Margin = new Thickness(8, 6)
            };

            buttons.Children.Add(ActionButton("New Folder", async (_, _) => await CreateFolderAsync()));
            buttons.Children.Add(ActionButton("New C# Script", async (_, _) => await CreateScriptAsync()));

            DockPanel.SetDock(buttons, Dock.Top);
            stack.Children.Add(buttons);

            var context = new ContextMenu();

            var newFolder = new MenuItem { Header = "Create Folder" };
            newFolder.Click += async (_, _) => await CreateFolderAsync();
            context.Items.Add(newFolder);

            var newScript = new MenuItem { Header = "Create C# Script" };
            newScript.Click += async (_, _) => await CreateScriptAsync();
            context.Items.Add(newScript);

            var refresh = new MenuItem { Header = "Refresh" };
            refresh.Click += (_, _) => RefreshAssets();
            context.Items.Add(refresh);

            _assets.ContextMenu = context;
            _assets.DoubleTapped += async (_, _) => await OpenSelectedScriptAsync();
        }
        else if (body == _hierarchy)
        {
            body.Margin = new Thickness(6);

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 5,
                Margin = new Thickness(6)
            };

            buttons.Children.Add(ActionButton("+ Object", (_, _) => AddObject("Game Object")));
            buttons.Children.Add(ActionButton("+ Camera", (_, _) => AddObject("Camera")));

            DockPanel.SetDock(buttons, Dock.Bottom);
            stack.Children.Add(buttons);

            _hierarchy.SelectionChanged += (_, _) =>
            {
                _selected = _hierarchy.SelectedItem is GameObject go ? go : null;
                _sceneViewport.SelectedObjectId = _selected?.Id;
                RefreshInspector();
                _sceneViewport.InvalidateVisual();
            };
        }

        stack.Children.Add(body);

        return new Border
        {
            Background = Brush("#141A24"),
            BorderBrush = Brush("#273242"),
            BorderThickness = new Thickness(0, 0, 1, 0),
            Child = stack
        };
    }

    private Control ToolSurface(string heading, string description)
    {
        var panel = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = 12,
            MaxWidth = 600
        };

        panel.Children.Add(new TextBlock
        {
            Text = heading,
            FontSize = 18,
            FontWeight = FontWeight.Bold,
            Foreground = Brush("#EAFBFF"),
            HorizontalAlignment = HorizontalAlignment.Center
        });

        panel.Children.Add(new TextBlock
        {
            Text = description,
            TextWrapping = TextWrapping.Wrap,
            Foreground = Brush("#97A8BB"),
            HorizontalAlignment = HorizontalAlignment.Center,
            TextAlignment = TextAlignment.Center
        });

        return new Border
        {
            Background = Brush("#11151E"),
            Child = panel
        };
    }

    private Button ActionButton(string label, EventHandler<RoutedEventArgs> handler)
    {
        var button = new Button
        {
            Content = label,
            Padding = new Thickness(10, 6),
            Background = Brush("#202C3A"),
            Foreground = Brush("#E9F7FF"),
            BorderBrush = Brush("#35485B")
        };

        button.Click += handler;
        return button;
    }

    private async Task LoadProjectFromArgsAsync()
    {
        var args = Environment.GetCommandLineArgs().Skip(1).ToArray();
        var candidate = args.FirstOrDefault(a => File.Exists(a) || Directory.Exists(a));

        if (candidate is null)
            return;

        try
        {
            var project = await VoltexProject.LoadAsync(candidate);

            _projectRoot = project.RootPath;
            _projectName.Text = project.Manifest.Name;
            _sceneViewport.ProjectRoot = _projectRoot;
            _gameViewport.ProjectRoot = _projectRoot;

            var scenePath = Path.Combine(
                _projectRoot,
                project.Manifest.StartupScene.Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(scenePath))
            {
                _scene = System.Text.Json.JsonSerializer.Deserialize<Scene>(
                    await File.ReadAllTextAsync(scenePath),
                    new System.Text.Json.JsonSerializerOptions { IncludeFields = true }) ?? new Scene();
            }

            _runtime = null;
            _sceneViewport.Scene = _scene;
            _gameViewport.Scene = _scene;
            _sceneViewport.InvalidateVisual();
            _gameViewport.InvalidateVisual();

            var errors = _plugins.LoadFromDirectory(
                Path.Combine(_projectRoot, "Plugins"),
                new PluginContext());

            SetStatus(errors.Count == 0
                ? $"Loaded {project.Manifest.Name} · {project.Manifest.DisplayVersion}"
                : string.Join(" | ", errors));

            RefreshHierarchy();
            RefreshAssets();
        }
        catch (Exception ex)
        {
            SetStatus($"Could not open project: {ex.Message}");
        }
    }

    private void StartPlayMode()
    {
        if (_projectRoot is null)
        {
            SetStatus("Open a project before entering Play mode.");
            return;
        }

        if (_runtime is null)
        {
            _runtime = new SceneRuntime(_scene);
            _runtime.Start();
        }

        _playTimer.Start();
        SetStatus("Play mode · A/D or Arrow keys to move · Space to jump");
        Focus();
    }

    private void PausePlayMode()
    {
        _playTimer.Stop();
        SetStatus("Play mode paused.");
    }

    private void StepFrame()
    {
        if (_runtime is null)
        {
            if (_projectRoot is null)
            {
                SetStatus("Open a project before stepping the game.");
                return;
            }

            _runtime = new SceneRuntime(_scene);
            _runtime.Start();
        }

        _runtime.Update(1f / 60f);
        _sceneViewport.InvalidateVisual();
        _gameViewport.InvalidateVisual();
        SetStatus("Advanced one simulation frame.");
    }

    private void AdvanceFrame()
    {
        _runtime?.Update(1f / 60f);
        _sceneViewport.InvalidateVisual();
        _gameViewport.InvalidateVisual();
    }

    private static string? ActionForKey(Key key) => key switch
    {
        Key.A or Key.Left => "MoveLeft",
        Key.D or Key.Right => "MoveRight",
        Key.Space or Key.W or Key.Up => "Jump",
        _ => null
    };

    private void HandleGameKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Source is TextBox)
            return;

        var action = ActionForKey(e.Key);
        if (action is null)
            return;

        Input2D.SetAction(action, true);
        e.Handled = true;
    }

    private void HandleGameKeyUp(object? sender, KeyEventArgs e)
    {
        if (e.Source is TextBox)
            return;

        var action = ActionForKey(e.Key);
        if (action is null)
            return;

        Input2D.SetAction(action, false);
        e.Handled = true;
    }

    private void AddObject(string name)
    {
        var go = _scene.CreateObject(name);

        if (name.Contains("Camera", StringComparison.OrdinalIgnoreCase))
            go.AddComponent<Camera2D>();
        else
        {
            go.AddComponent<SpriteRenderer2D>();
            go.AddComponent<BoxCollider2D>();
        }

        RefreshHierarchy();
        _hierarchy.SelectedItem = go;
        _sceneViewport.InvalidateVisual();
        _gameViewport.InvalidateVisual();
        SetStatus($"Created {name}.");
    }

    private void RefreshHierarchy()
    {
        _hierarchy.ItemsSource = null;
        _hierarchy.ItemsSource = _scene.Objects;

        _hierarchy.ItemTemplate = new FuncDataTemplate<GameObject>(
            (item, _) => new TextBlock
            {
                Text = item.Name,
                Foreground = Brush("#D8E6F3"),
                Margin = new Thickness(6, 5)
            },
            true);
    }

    private void RefreshInspector()
    {
        _inspector.Children.Clear();

        _inspector.Children.Add(new TextBlock
        {
            Text = "OBJECT",
            FontWeight = FontWeight.Bold,
            Foreground = Brush("#AAB8C8"),
            FontSize = 11
        });

        if (_selected is null)
        {
            _inspector.Children.Add(new TextBlock
            {
                Text = "Select an object in the Hierarchy.",
                Foreground = Brush("#8392A4")
            });
            return;
        }

        var name = new TextBox { Text = _selected.Name };
        name.LostFocus += (_, _) =>
        {
            _selected.Name = name.Text ?? "Game Object";
            RefreshHierarchy();
        };

        _inspector.Children.Add(new TextBlock
        {
            Text = "Name",
            Foreground = Brush("#8FA2B7")
        });
        _inspector.Children.Add(name);

        AddTransformEditor("Position X", _selected.Transform.Position.X,
            value => _selected.Transform.Position = new System.Numerics.Vector2(value, _selected.Transform.Position.Y));

        AddTransformEditor("Position Y", _selected.Transform.Position.Y,
            value => _selected.Transform.Position = new System.Numerics.Vector2(_selected.Transform.Position.X, value));

        AddTransformEditor("Scale X", _selected.Transform.Scale.X,
            value => _selected.Transform.Scale = new System.Numerics.Vector2(value, _selected.Transform.Scale.Y));

        AddTransformEditor("Scale Y", _selected.Transform.Scale.Y,
            value => _selected.Transform.Scale = new System.Numerics.Vector2(_selected.Transform.Scale.X, value));

        AddTransformEditor("Rotation", _selected.Transform.RotationDegrees,
            value => _selected.Transform.RotationDegrees = value);

        _inspector.Children.Add(new TextBlock
        {
            Text = "COMPONENTS",
            FontWeight = FontWeight.Bold,
            Foreground = Brush("#AAB8C8"),
            FontSize = 11,
            Margin = new Thickness(0, 8, 0, 0)
        });

        foreach (var component in _selected.Components)
            _inspector.Children.Add(BuildComponentInspector(component));

        var add = new ComboBox
        {
            ItemsSource = ComponentRegistry.RegisteredNames,
            SelectedIndex = 0
        };

        _inspector.Children.Add(add);

        _inspector.Children.Add(ActionButton("Add Component", (_, _) =>
        {
            if (add.SelectedItem is string componentName)
            {
                var component = ComponentRegistry.Create(componentName);
                _selected.AddComponent(component);
                RefreshInspector();
                SetStatus($"Added {componentName}.");
            }
        }));
    }

    private void AddTransformEditor(string label, float value, Action<float> update)
    {
        _inspector.Children.Add(new TextBlock
        {
            Text = label,
            Foreground = Brush("#8FA2B7"),
            FontSize = 11
        });

        var box = new TextBox { Text = value.ToString("0.##") };

        box.LostFocus += (_, _) =>
        {
            if (float.TryParse(box.Text, out var parsed))
            {
                update(parsed);
                _sceneViewport.InvalidateVisual();
                _gameViewport.InvalidateVisual();
            }
        };

        _inspector.Children.Add(box);
    }

    private Control BuildComponentInspector(SceneComponent component)
    {
        var body = new StackPanel { Spacing = 5 };

        body.Children.Add(new TextBlock
        {
            Text = component.GetType().Name,
            Foreground = Brush("#EAF4FF"),
            FontWeight = FontWeight.SemiBold
        });

        foreach (var property in component.GetType().GetProperties()
                     .Where(p => p.CanRead && p.CanWrite && p.Name is not "Id"))
        {
            if (property.PropertyType == typeof(bool))
            {
                var check = new CheckBox
                {
                    Content = property.Name,
                    IsChecked = (bool)(property.GetValue(component) ?? false),
                    Foreground = Brush("#B9C7D6")
                };

                check.Click += (_, _) =>
                    property.SetValue(component, check.IsChecked ?? false);

                body.Children.Add(check);
            }
            else if (property.PropertyType == typeof(string)
                     || property.PropertyType == typeof(int)
                     || property.PropertyType == typeof(float)
                     || property.PropertyType == typeof(double))
            {
                body.Children.Add(new TextBlock
                {
                    Text = property.Name,
                    Foreground = Brush("#8193A8"),
                    FontSize = 10
                });

                var editor = new TextBox
                {
                    Text = Convert.ToString(
                        property.GetValue(component),
                        System.Globalization.CultureInfo.InvariantCulture) ?? ""
                };

                editor.LostFocus += (_, _) =>
                {
                    try
                    {
                        object? value =
                            property.PropertyType == typeof(string) ? editor.Text :
                            property.PropertyType == typeof(int) ? int.Parse(editor.Text ?? "0", System.Globalization.CultureInfo.InvariantCulture) :
                            property.PropertyType == typeof(float) ? float.Parse(editor.Text ?? "0", System.Globalization.CultureInfo.InvariantCulture) :
                            double.Parse(editor.Text ?? "0", System.Globalization.CultureInfo.InvariantCulture);

                        property.SetValue(component, value);
                        _sceneViewport.InvalidateVisual();
                        _gameViewport.InvalidateVisual();
                    }
                    catch
                    {
                        editor.Text = Convert.ToString(
                            property.GetValue(component),
                            System.Globalization.CultureInfo.InvariantCulture);
                    }
                };

                body.Children.Add(editor);
            }
        }

        var remove = new Button
        {
            Content = "Remove Component",
            Background = Brush("#3A252B"),
            Foreground = Brush("#FFDDE1"),
            Padding = new Thickness(7, 4)
        };

        remove.Click += (_, _) =>
        {
            _selected?.RemoveComponent(component);
            RefreshInspector();
        };

        body.Children.Add(remove);

        return new Border
        {
            Background = Brush("#1B2532"),
            BorderBrush = Brush("#334356"),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(8),
            Child = body
        };
    }

    private void RefreshAssets()
    {
        if (_projectRoot is null)
            return;

        var db = new AssetDatabase(_projectRoot);
        _assets.ItemsSource = db.Refresh()
            .Select(a => $"{a.RelativePath}   ·   {a.SizeBytes / 1024.0:0.#} KB")
            .ToArray();

        _assets.ItemTemplate = new FuncDataTemplate<string>(
            (item, _) => new TextBlock
            {
                Text = item,
                Foreground = Brush("#D8E6F3"),
                Margin = new Thickness(8, 4)
            },
            true);
    }

    private async Task CreateFolderAsync()
    {
        if (_projectRoot is null)
        {
            SetStatus("Open a project first.");
            return;
        }

        var path = Path.Combine(_projectRoot, "Assets", "New Folder");
        var index = 1;

        while (Directory.Exists(path))
            path = Path.Combine(_projectRoot, "Assets", $"New Folder {index++}");

        Directory.CreateDirectory(path);
        RefreshAssets();
        SetStatus("Created folder " + Path.GetFileName(path));

        await Task.CompletedTask;
    }

    private async Task CreateScriptAsync()
    {
        if (_projectRoot is null)
        {
            SetStatus("Open a project first.");
            return;
        }

        var folder = Path.Combine(_projectRoot, "Assets", "Scripts");
        Directory.CreateDirectory(folder);

        var path = Path.Combine(folder, "NewScript.cs");
        var i = 1;

        while (File.Exists(path))
            path = Path.Combine(folder, $"NewScript{i++}.cs");

        var className = Path.GetFileNameWithoutExtension(path);

        var scriptText = $$"""
using Voltex.Core.Engine;
using Voltex.Core.Input;

public sealed class {{className}} : SceneComponent
{
    public override void OnUpdate(float deltaSeconds)
    {
    }
}
""";

        await File.WriteAllTextAsync(path, scriptText);
        RefreshAssets();
        SetStatus("Created " + Path.GetFileName(path));
        OpenExternal(path);
    }

    private async Task ImportAssetAsync()
    {
        if (_projectRoot is null)
        {
            SetStatus("Open a project first.");
            return;
        }

        var files = await StorageProvider.OpenFilePickerAsync(
            new Avalonia.Platform.Storage.FilePickerOpenOptions
            {
                Title = "Import asset",
                AllowMultiple = true
            });

        foreach (var file in files)
        {
            var source = file.TryGetLocalPath();
            if (source is null)
                continue;

            var destination = Path.Combine(
                _projectRoot,
                "Assets",
                Path.GetFileName(source));

            File.Copy(source, destination, overwrite: true);
        }

        RefreshAssets();
        SetStatus($"Imported {files.Count} asset(s).");
    }

    private Task OpenSelectedScriptAsync()
    {
        if (_projectRoot is null)
            return Task.CompletedTask;

        var selected = _assets.SelectedItem?.ToString();
        var file = selected?.Split('·')[0].Trim();

        if (file is null || !file.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
        {
            file = Directory.EnumerateFiles(
                Path.Combine(_projectRoot, "Assets", "Scripts"),
                "*.cs").FirstOrDefault();
        }

        if (file is null)
        {
            SetStatus("Select a C# script in Project, or create one first.");
            return Task.CompletedTask;
        }

        var path = Path.IsPathRooted(file)
            ? file
            : Path.Combine(_projectRoot, file.Replace('/', Path.DirectorySeparatorChar));

        OpenExternal(path);
        return Task.CompletedTask;
    }

    private static void OpenExternal(string path)
    {
        var configured = Environment.GetEnvironmentVariable("VOLTEX_CODE_EDITOR");

        try
        {
            if (!string.IsNullOrWhiteSpace(configured) && File.Exists(configured))
                Process.Start(new ProcessStartInfo(configured, $"\"{path}\"") { UseShellExecute = true });
            else
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch
        {
            try
            {
                Process.Start(new ProcessStartInfo("code", $"\"{path}\"") { UseShellExecute = true });
            }
            catch
            {
                try
                {
                    Process.Start(new ProcessStartInfo("notepad", $"\"{path}\"") { UseShellExecute = true });
                }
                catch { }
            }
        }
    }

    private async Task SaveSceneAsync()
    {
        if (_projectRoot is null)
        {
            SetStatus("Open a project first.");
            return;
        }

        var path = Path.Combine(_projectRoot, "Scenes", "Main.scene.json");
        var options = new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true,
            IncludeFields = true
        };

        await File.WriteAllTextAsync(
            path,
            System.Text.Json.JsonSerializer.Serialize(_scene, options));

        SetStatus("Saved Scenes/Main.scene.json");
    }

    private void SetStatus(string text) => _status.Text = text;

    private static IBrush Brush(string color) =>
        new SolidColorBrush(Color.Parse(color));
}
