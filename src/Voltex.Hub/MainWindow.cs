
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Voltex.Core.Projects;
using Voltex.Core.Updates;

namespace Voltex.Hub;

public sealed class MainWindow : Window
{
    private readonly TextBox _name = new()
    {
        Text = "My Pixel Game",
        PlaceholderText = "Project name"
    };

    private readonly TextBox _path = new()
    {
        Text = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "VoltexProjects",
            "My Pixel Game")
    };

    private readonly ComboBox _template = new()
    {
        ItemsSource = new[] { "2D Platformer", "Blank 2D" },
        SelectedIndex = 0
    };

    private readonly TextBlock _status = new()
    {
        Text = "Welcome to Voltex 1.0 Zero",
        Foreground = Brush("#A6B5C7")
    };

    private readonly ListBox _versions = new() { Height = 130 };
    private readonly ReleaseClient _releases = new();

    private IReadOnlyList<VoltexRelease> _remoteReleases = [];

    public MainWindow()
    {
        Title = "Voltex Hub";
        Width = 1100;
        Height = 760;
        MinWidth = 900;
        MinHeight = 620;
        Background = Brush("#0B1018");

        _versions.ItemTemplate = new FuncDataTemplate<HubVersionEntry>(
            (entry, _) => new TextBlock
            {
                Text = entry.Display,
                Foreground = Brush("#DDEAF5"),
                Margin = new Thickness(6, 4)
            },
            true);

        RefreshVersionEntries();

        Content = BuildUi();

        Opened += async (_, _) => await CheckForUpdatesAsync(false);
    }

    private Control BuildUi()
    {
        var root = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("300,*")
        };

        var side = new StackPanel
        {
            Spacing = 18,
            Margin = new Thickness(0),
            Width = 300
        };

        var logoPath = Path.Combine(
            AppContext.BaseDirectory,
            "assets",
            "voltex-logo.png");

        Control logoControl = File.Exists(logoPath)
            ? new Image
            {
                Source = new Bitmap(logoPath),
                Width = 220,
                Height = 74,
                Stretch = Stretch.Uniform
            }
            : new TextBlock
            {
                Text = "VOLTEX",
                FontSize = 28,
                FontWeight = FontWeight.Bold,
                Foreground = Brush("#EAFBFF")
            };

        side.Children.Add(new Border
        {
            Background = Brush("#0C121C"),
            Padding = new Thickness(24, 28),
            Child = new StackPanel
            {
                Spacing = 8,
                Children =
                {
                    logoControl,
                    new TextBlock
                    {
                        Text = "GAME CREATION HUB",
                        FontSize = 10,
                        Foreground = Brush("#36D4EE")
                    }
                }
            }
        });

        side.Children.Add(new TextBlock
        {
            Text = "INSTALLATIONS",
            Foreground = Brush("#8FA0B4"),
            FontSize = 11,
            Margin = new Thickness(20, 4, 0, 0)
        });

        side.Children.Add(_versions);

        side.Children.Add(HubButton(
            "Check for Updates",
            async (_, _) => await CheckForUpdatesAsync(true)));

        side.Children.Add(HubButton(
            "Install Selected Version",
            async (_, _) => await InstallSelectedVersionAsync()));

        side.Children.Add(HubButton(
            "Open Project Directory",
            (_, _) => OpenFolder(
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments),
                    "VoltexProjects"))));

        side.Children.Add(new TextBlock
        {
            Text = "Voltex 1.0 Zero\nWindows · macOS · Linux\nAndroid APK target",
            Foreground = Brush("#8393A7"),
            Margin = new Thickness(20, 20, 16, 0),
            FontSize = 12
        });

        var sidePanel = new Border
        {
            Background = Brush("#101824"),
            Child = side
        };

        Grid.SetColumn(sidePanel, 0);
        root.Children.Add(sidePanel);

        var content = new StackPanel
        {
            Margin = new Thickness(36),
            Spacing = 18
        };

        content.Children.Add(new TextBlock
        {
            Text = "Create something",
            FontSize = 30,
            FontWeight = FontWeight.Bold,
            Foreground = Brush("#F2F8FF")
        });

        content.Children.Add(new TextBlock
        {
            Text = "Start a pixel game project or continue building an existing world.",
            Foreground = Brush("#92A2B5")
        });

        content.Children.Add(Card(
            "NEW PROJECT",
            new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    new TextBlock
                    {
                        Text = "Project name",
                        Foreground = Brush("#A9B7C8")
                    },
                    _name,

                    new TextBlock
                    {
                        Text = "Project folder",
                        Foreground = Brush("#A9B7C8")
                    },
                    _path,

                    new TextBlock
                    {
                        Text = "Template",
                        Foreground = Brush("#A9B7C8")
                    },
                    _template,

                    HubButton(
                        "Create Project",
                        async (_, _) => await CreateProjectAsync())
                }
            }));

        content.Children.Add(Card(
            "OPEN A PROJECT",
            new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    new TextBlock
                    {
                        Text = "Open a folder containing project.voltex.json.",
                        Foreground = Brush("#92A2B5")
                    },

                    HubButton(
                        "Open Existing Project",
                        async (_, _) => await OpenProjectAsync())
                }
            }));

        content.Children.Add(Card(
            "GET STARTED",
            new StackPanel
            {
                Spacing = 8,
                Children =
                {
                    new TextBlock
                    {
                        Text = "2D Platformer · Sprite animation · Tilemaps · C# scripts · Plugins · Build profiles",
                        TextWrapping = TextWrapping.Wrap,
                        Foreground = Brush("#C0CEDD")
                    },

                    new TextBlock
                    {
                        Text = "The Hub checks the Voltex GitHub releases feed for new engine versions. Published release assets can be installed from this panel.",
                        TextWrapping = TextWrapping.Wrap,
                        Foreground = Brush("#8698AC"),
                        FontSize = 12
                    }
                }
            }));

        content.Children.Add(_status);

        var scroll = new ScrollViewer
        {
            Content = content
        };

        Grid.SetColumn(scroll, 1);
        root.Children.Add(scroll);

        return root;
    }

    private Border Card(string heading, Control content)
    {
        var layout = new StackPanel
        {
            Spacing = 12
        };

        layout.Children.Add(new TextBlock
        {
            Text = heading,
            FontSize = 11,
            FontWeight = FontWeight.Bold,
            Foreground = Brush("#39D1E9")
        });

        layout.Children.Add(content);

        return new Border
        {
            Background = Brush("#131D2A"),
            BorderBrush = Brush("#2B3B4D"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(18),
            Child = layout
        };
    }

    private Button HubButton(
        string text,
        EventHandler<Avalonia.Interactivity.RoutedEventArgs> handler)
    {
        var button = new Button
        {
            Content = text,
            HorizontalAlignment = HorizontalAlignment.Left,
            Padding = new Thickness(14, 9),
            Background = Brush("#1D3447"),
            Foreground = Brush("#EAFBFF"),
            BorderBrush = Brush("#3B6076")
        };

        button.Click += handler;

        return button;
    }

    private async Task CreateProjectAsync()
    {
        try
        {
            var template = _template.SelectedItem?.ToString()
                ?? "2D Platformer";

            var project = await ProjectService.CreateAsync(
                _name.Text ?? "My Pixel Game",
                _path.Text ?? "",
                template);

            _status.Text =
                $"Created {project.Manifest.Name}. Opening Voltex Editor…";

            LaunchEditor(project.RootPath);
        }
        catch (Exception ex)
        {
            _status.Text = "Project creation failed: " + ex.Message;
        }
    }

    private Task OpenProjectAsync()
    {
        var path = _path.Text ?? "";

        if (!File.Exists(
            Path.Combine(path, VoltexProject.ManifestFileName)))
        {
            _status.Text =
                "Choose a project folder in the Project folder field first.";

            return Task.CompletedTask;
        }

        LaunchEditor(path);

        return Task.CompletedTask;
    }

    private static void LaunchEditor(string projectPath)
    {
        var executableName = OperatingSystem.IsWindows()
            ? "Voltex.Editor.exe"
            : "Voltex.Editor";

        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, executableName),

            Path.Combine(
                AppContext.BaseDirectory,
                "Editor",
                executableName),

            Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "../../../VoltexEditor.app/Contents/MacOS/Voltex.Editor"))
        };

        var editor = candidates.FirstOrDefault(File.Exists);

        try
        {
            if (editor is not null)
            {
                Process.Start(
                    new ProcessStartInfo(
                        editor,
                        $"\"{projectPath}\"")
                    {
                        UseShellExecute = true
                    });
            }
            else
            {
                Process.Start(
                    new ProcessStartInfo(
                        "dotnet",
                        $"run --project \"{Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../Voltex.Editor"))}\" -- \"{projectPath}\"")
                    {
                        UseShellExecute = true
                    });
            }
        }
        catch
        {
        }
    }

    private async Task CheckForUpdatesAsync(bool showStatus)
    {
        try
        {
            var releases = await _releases.GetReleasesAsync();

            _remoteReleases = releases;

            RefreshVersionEntries();

            if (releases.Count == 0)
            {
                if (showStatus)
                {
                    _status.Text =
                        "No published Voltex releases were found yet. The Hub is ready for the first 1.0 Zero release.";
                }

                return;
            }

            var latest = releases[0];

            _status.Text =
                $"Latest release: {latest.Name} ({latest.TagName}) · {latest.PublishedAt:yyyy-MM-dd}";
        }
        catch (Exception ex)
        {
            if (showStatus)
            {
                _status.Text = "Update check failed: " + ex.Message;
            }
        }
    }

    private void RefreshVersionEntries()
    {
        var entries = new List<HubVersionEntry>
        {
            new("1.0 Zero · Development", null)
        };

        foreach (var installed in new VersionManager().GetInstalledVersions())
        {
            entries.Add(new HubVersionEntry(
                $"{installed} · Installed",
                null));
        }

        foreach (var release in _remoteReleases)
        {
            entries.Add(new HubVersionEntry(
                $"{release.TagName} · {release.Name} · Available",
                release));
        }

        _versions.ItemsSource = entries;
    }

    private async Task InstallSelectedVersionAsync()
    {
        if (_versions.SelectedItem is not HubVersionEntry selected
            || selected.Release is null)
        {
            _status.Text =
                "Select an available published release first.";

            return;
        }

        try
        {
            var release = selected.Release;

            var assetName = OperatingSystem.IsWindows()
                ? "Voltex-win-x64.zip"
                : OperatingSystem.IsMacOS()
                    ? (System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture
                        == System.Runtime.InteropServices.Architecture.Arm64
                            ? "Voltex-osx-arm64.zip"
                            : "Voltex-osx-x64.zip")
                    : "Voltex-linux-x64.tar.gz";

            await new VersionManager().InstallReleaseAsync(
                release,
                assetName);

            _status.Text =
                $"Installed {release.TagName}. The version is available in the local Voltex versions folder.";
        }
        catch (Exception ex)
        {
            _status.Text = "Version install failed: " + ex.Message;
        }
    }

    private static void OpenFolder(string path)
    {
        Directory.CreateDirectory(path);

        try
        {
            Process.Start(
                new ProcessStartInfo(path)
                {
                    UseShellExecute = true
                });
        }
        catch
        {
        }
    }

    private sealed record HubVersionEntry(
        string Display,
        VoltexRelease? Release);

    private static IBrush Brush(string color)
    {
        return new SolidColorBrush(Color.Parse(color));
    }
}
