using System.Numerics;
using System.Text.Json.Serialization;
using Voltex.Core.Input;

namespace Voltex.Core.Engine;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$component")]
[JsonDerivedType(typeof(Transform2D), "Transform2D")]
[JsonDerivedType(typeof(SpriteRenderer2D), "SpriteRenderer2D")]
[JsonDerivedType(typeof(Rigidbody2D), "Rigidbody2D")]
[JsonDerivedType(typeof(BoxCollider2D), "BoxCollider2D")]
[JsonDerivedType(typeof(CircleCollider2D), "CircleCollider2D")]
[JsonDerivedType(typeof(Camera2D), "Camera2D")]
[JsonDerivedType(typeof(Animator2D), "Animator2D")]
[JsonDerivedType(typeof(AudioSource2D), "AudioSource2D")]
[JsonDerivedType(typeof(TilemapRenderer2D), "TilemapRenderer2D")]
[JsonDerivedType(typeof(ScriptComponent), "ScriptComponent")]
[JsonDerivedType(typeof(Canvas2D), "Canvas2D")]
[JsonDerivedType(typeof(CharacterController2D), "CharacterController2D")]
[JsonDerivedType(typeof(Area2D), "Area2D")]
[JsonDerivedType(typeof(OneWayPlatform2D), "OneWayPlatform2D")]
[JsonDerivedType(typeof(ParallaxLayer2D), "ParallaxLayer2D")]
public abstract class SceneComponent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    [JsonIgnore] public GameObject? Owner { get; internal set; }
    public bool Enabled { get; set; } = true;
    public virtual void OnAwake() { }
    public virtual void OnUpdate(float deltaSeconds) { }
    public virtual void OnDraw() { }
}

public sealed class Transform2D : SceneComponent
{
    public Vector2 Position { get; set; }
    public Vector2 Scale { get; set; } = Vector2.One;
    public float RotationDegrees { get; set; }
    public Vector2 Origin { get; set; }
}

public sealed class SpriteRenderer2D : SceneComponent
{
    public string? Sprite { get; set; }
    public string Tint { get; set; } = "#FFFFFF";
    public int SortingOrder { get; set; }
    public bool FlipX { get; set; }
    public bool FlipY { get; set; }
}

public sealed class Rigidbody2D : SceneComponent
{
    public Vector2 Velocity { get; set; }
    public float GravityScale { get; set; } = 1f;
    public float Mass { get; set; } = 1f;
    public bool FreezeRotation { get; set; }
    public bool IsKinematic { get; set; }
    public bool IsGrounded { get; set; }
}

public sealed class BoxCollider2D : SceneComponent
{
    public Vector2 Size { get; set; } = Vector2.One;
    public Vector2 Offset { get; set; }
    public bool IsTrigger { get; set; }
    public string Layer { get; set; } = "Default";
}

public sealed class CircleCollider2D : SceneComponent
{
    public float Radius { get; set; } = 0.5f;
    public Vector2 Offset { get; set; }
    public bool IsTrigger { get; set; }
    public string Layer { get; set; } = "Default";
}

public sealed class Camera2D : SceneComponent
{
    public bool Primary { get; set; } = true;
    public float Zoom { get; set; } = 1f;
    public Vector2 FollowOffset { get; set; }
    public string ClearColor { get; set; } = "#171B25";
}

public sealed class Animator2D : SceneComponent
{
    public string? ControllerPath { get; set; }
    public string? DefaultClip { get; set; }
    public bool Loop { get; set; } = true;
    public float Speed { get; set; } = 1f;
}

public sealed class AudioSource2D : SceneComponent
{
    public string? ClipPath { get; set; }
    public float Volume { get; set; } = 1f;
    public bool Loop { get; set; }
    public bool PlayOnAwake { get; set; }
}

public sealed class TilemapRenderer2D : SceneComponent
{
    public string? TilemapPath { get; set; }
    public int SortingOrder { get; set; }
}

public sealed class ScriptComponent : SceneComponent
{
    public string? ScriptPath { get; set; }
    public bool RunInEditor { get; set; }
}

public sealed class Canvas2D : SceneComponent
{
    public Vector2 ReferenceResolution { get; set; } = new(1280, 720);
    public bool PixelPerfect { get; set; } = true;
}

public sealed class CharacterController2D : SceneComponent
{
    private int _jumpsUsed;
    public float MoveSpeed { get; set; } = 180f;
    public float JumpSpeed { get; set; } = 360f;
    public float Acceleration { get; set; } = 1800f;
    public float AirControl { get; set; } = 0.65f;
    public bool AllowDoubleJump { get; set; }

    public override void OnUpdate(float deltaSeconds)
    {
        var body = Owner?.GetComponent<Rigidbody2D>();
        if (body is null || body.IsKinematic) return;
        if (body.IsGrounded) _jumpsUsed = 0;
        var axis = Input2D.GetAxis("MoveLeft", "MoveRight");
        var control = body.IsGrounded ? 1f : AirControl;
        var target = axis * MoveSpeed;
        var change = Acceleration * control * deltaSeconds;
        var nextX = Math.Clamp(target, body.Velocity.X - change, body.Velocity.X + change);
        body.Velocity = new System.Numerics.Vector2(nextX, body.Velocity.Y);
        if (Input2D.ConsumePressed("Jump") && (_jumpsUsed == 0 || (AllowDoubleJump && _jumpsUsed < 2)))
        {
            body.Velocity = new System.Numerics.Vector2(body.Velocity.X, -JumpSpeed);
            body.IsGrounded = false;
            _jumpsUsed++;
        }
    }
}

public sealed class Area2D : SceneComponent
{
    public bool Monitorable { get; set; } = true;
    public bool Monitoring { get; set; } = true;
    public string EventName { get; set; } = "OnBodyEntered";
}

public sealed class OneWayPlatform2D : SceneComponent
{
    public float PlatformMargin { get; set; } = 8f;
}

public sealed class ParallaxLayer2D : SceneComponent
{
    public Vector2 ScrollScale { get; set; } = new(0.5f, 0.5f);
    public float ZIndex { get; set; } = -1f;
}

public sealed class GameObject
{
    private readonly List<SceneComponent> _components = [];
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "Game Object";
    public bool Active { get; set; } = true;
    public Transform2D Transform { get; set; } = new();
    public List<SceneComponent> Components
    {
        get => _components;
        set
        {
            _components.Clear();
            if (value is null) return;
            foreach (var component in value) { component.Owner = this; _components.Add(component); }
        }
    }

    public T AddComponent<T>() where T : SceneComponent, new()
    {
        var component = new T { Owner = this };
        _components.Add(component);
        return component;
    }

    public SceneComponent AddComponent(SceneComponent component)
    {
        ArgumentNullException.ThrowIfNull(component);
        component.Owner = this;
        _components.Add(component);
        return component;
    }

    public T? GetComponent<T>() where T : SceneComponent => _components.OfType<T>().FirstOrDefault();
    public bool RemoveComponent(SceneComponent component) => _components.Remove(component);
}

public sealed class Scene
{
    public string Name { get; set; } = "Main Scene";
    public List<GameObject> Objects { get; set; } = [];
    public Vector2 Gravity { get; set; } = new(0, 980);
    public GameObject CreateObject(string name)
    {
        var gameObject = new GameObject { Name = name };
        Objects.Add(gameObject);
        return gameObject;
    }
}

public static class ComponentRegistry
{
    private static readonly Dictionary<string, Func<SceneComponent>> Factories = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Transform 2D"] = () => new Transform2D(),
        ["Sprite Renderer 2D"] = () => new SpriteRenderer2D(),
        ["Rigidbody 2D"] = () => new Rigidbody2D(),
        ["Box Collider 2D"] = () => new BoxCollider2D(),
        ["Circle Collider 2D"] = () => new CircleCollider2D(),
        ["Camera 2D"] = () => new Camera2D(),
        ["Animator 2D"] = () => new Animator2D(),
        ["Audio Source 2D"] = () => new AudioSource2D(),
        ["Tilemap Renderer 2D"] = () => new TilemapRenderer2D(),
        ["C# Script"] = () => new ScriptComponent(),
        ["Canvas 2D"] = () => new Canvas2D(),
        ["Character Controller 2D"] = () => new CharacterController2D(),
        ["Area 2D"] = () => new Area2D(),
        ["One Way Platform 2D"] = () => new OneWayPlatform2D(),
        ["Parallax Layer 2D"] = () => new ParallaxLayer2D()
    };

    public static IReadOnlyCollection<string> RegisteredNames => Factories.Keys.Order().ToArray();
    public static void Register(string name, Func<SceneComponent> factory) => Factories[name] = factory;
    public static SceneComponent Create(string name) => Factories.TryGetValue(name, out var factory)
        ? factory()
        : throw new KeyNotFoundException($"No component is registered as '{name}'.");
}
