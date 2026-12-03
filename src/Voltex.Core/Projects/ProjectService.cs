using System.Text.Json;
using Voltex.Core.Engine;

namespace Voltex.Core.Projects;

public static class ProjectService
{
    public static async Task<VoltexProject> CreateAsync(string name, string directory, string template = "2D Platformer", CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Project name is required.", nameof(name));
        var root = Path.GetFullPath(directory);
        Directory.CreateDirectory(root);
        foreach (var folder in new[] { "Scenes", "Assets/Sprites", "Assets/Textures", "Assets/Maps", "Assets/Audio", "Assets/UI", "Assets/Models", "Assets/Fonts", "Assets/Scripts", "Plugins", "Builds" })
            Directory.CreateDirectory(Path.Combine(root, folder));

        var manifest = new ProjectManifest { Name = name.Trim(), Template = template };
        var manifestPath = Path.Combine(root, VoltexProject.ManifestFileName);
        await File.WriteAllTextAsync(manifestPath, System.Text.Json.JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }), cancellationToken);
        var project = await VoltexProject.LoadAsync(manifestPath, cancellationToken);
        var scene = new Scene { Name = "Main" };
        if (!template.Equals("Blank 2D", StringComparison.OrdinalIgnoreCase))
        {
            var player = scene.CreateObject("Player");
            player.Transform.Position = new System.Numerics.Vector2(48, 48);
            player.AddComponent<SpriteRenderer2D>().Sprite = "Assets/Sprites/player.png";
            player.AddComponent<Rigidbody2D>();
            player.AddComponent<BoxCollider2D>().Size = new System.Numerics.Vector2(14, 14);
            player.AddComponent<CharacterController2D>();
            player.AddComponent<ScriptComponent>().ScriptPath = "Assets/Scripts/PlayerController.cs";
            var ground = scene.CreateObject("Ground");
            ground.Transform.Position = new System.Numerics.Vector2(160, 160);
            ground.AddComponent<BoxCollider2D>().Size = new System.Numerics.Vector2(320, 24);
            var coin = scene.CreateObject("Coin");
            coin.Transform.Position = new System.Numerics.Vector2(180, 110);
            coin.AddComponent<SpriteRenderer2D>().Sprite = "Assets/Sprites/coin.png";
            coin.AddComponent<CircleCollider2D>().IsTrigger = true;
            coin.AddComponent<Area2D>();
        }
        var camera = scene.CreateObject("Main Camera");
        camera.AddComponent<Camera2D>();
        await File.WriteAllTextAsync(Path.Combine(root, "Scenes", "Main.scene.json"), JsonSerializer.Serialize(scene, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }), cancellationToken);
        await File.WriteAllTextAsync(Path.Combine(root, "Assets", "UI", "Main.ui.json"), """
{
  "Name": "Main UI",
  "Width": 320,
  "Height": 180,
  "Elements": []
}
""", cancellationToken);
        await File.WriteAllTextAsync(Path.Combine(root, "Assets", "Maps", "Level01.tilemap.json"), """
{
  "Name": "Level 01",
  "Width": 32,
  "Height": 18,
  "TileWidth": 16,
  "TileHeight": 16,
  "Cells": [],
  "Layers": [{ "Name": "Ground", "Visible": true, "Collision": true }]
}
""", cancellationToken);

        await File.WriteAllTextAsync(Path.Combine(root, "Assets", "Scripts", "PlayerController.cs"), StarterScripts.PlayerController, cancellationToken);
        await File.WriteAllTextAsync(Path.Combine(root, "Assets", "Scripts", "CoinPickup.cs"), StarterScripts.CoinPickup, cancellationToken);
        CopyEmbeddedAsset("player.png", Path.Combine(root, "Assets", "Sprites", "player.png"));
        CopyEmbeddedAsset("coin.png", Path.Combine(root, "Assets", "Sprites", "coin.png"));
        CopyEmbeddedAsset("checker.png", Path.Combine(root, "Assets", "Textures", "checker.png"));
        await File.WriteAllTextAsync(Path.Combine(root, "README.md"), $"# {name}\n\nCreated with Voltex 1.0 Zero.\n\nOpen `project.voltex.json` in Voltex Hub or Editor.\n", cancellationToken);
        return project;
    }

    private static void CopyEmbeddedAsset(string fileName, string destination)
    {
        var resourceName = $"Voltex.Core.Templates.{fileName}";
        using var stream = typeof(ProjectService).Assembly.GetManifestResourceStream(resourceName);
        if (stream is null) throw new FileNotFoundException($"Embedded starter asset '{fileName}' was not found.");
        using var output = File.Create(destination);
        stream.CopyTo(output);
    }
}

internal static class StarterScripts
{
    public const string PlayerController = """
using System.Numerics;
using Voltex.Core.Engine;

// Starter script. Attach this to the Player object in the Inspector.
public sealed class PlayerController : SceneComponent
{
    public float MoveSpeed { get; set; } = 180f;
    public float JumpForce { get; set; } = 360f;

    public override void OnUpdate(float deltaSeconds)
    {
        // Connect this logic to the active Voltex input context in your game host.
        // Example: var axis = Input2D.GetAxis("Horizontal");
    }
}
""";

    public const string CoinPickup = """
using Voltex.Core.Engine;

public sealed class CoinPickup : SceneComponent
{
    public int Value { get; set; } = 1;
    public bool Collected { get; private set; }

    public void Collect()
    {
        if (Collected) return;
        Collected = true;
        // Add your score/event call here, then disable or remove this object.
    }
}
""";
}
