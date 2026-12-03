using System.Numerics;
using Voltex.Core.Engine;

namespace Voltex.Core.Physics;

public sealed class PhysicsWorld2D
{
    public Vector2 Gravity { get; set; } = new(0, 980);

    // Integrates dynamic bodies. Collision detection/response is an upcoming 1.x system.
    public void Step(Scene scene, float deltaSeconds)
    {
        ArgumentNullException.ThrowIfNull(scene);
        if (deltaSeconds <= 0 || deltaSeconds > 0.25f) return;
        var staticPlatforms = scene.Objects
            .Where(o => o.Active && o.GetComponent<Rigidbody2D>() is null)
            .Select(o => (Object: o, Collider: o.GetComponent<BoxCollider2D>()))
            .Where(x => x.Collider is { Enabled: true, IsTrigger: false })
            .ToArray();

        foreach (var gameObject in scene.Objects.Where(o => o.Active))
        {
            var body = gameObject.GetComponent<Rigidbody2D>();
            if (body is null || !body.Enabled || body.IsKinematic) continue;
            body.IsGrounded = false;
            var collider = gameObject.GetComponent<BoxCollider2D>();
            var previousPosition = gameObject.Transform.Position;
            body.Velocity += Gravity * body.GravityScale * deltaSeconds;
            gameObject.Transform.Position += body.Velocity * deltaSeconds;

            // Starter platformer collision: downward landing on static, axis-aligned box platforms.
            if (collider is null || collider.IsTrigger || body.Velocity.Y < 0) continue;
            var current = gameObject.Transform.Position;
            var previousBottom = previousPosition.Y + collider.Offset.Y + collider.Size.Y * 0.5f;
            var currentBottom = current.Y + collider.Offset.Y + collider.Size.Y * 0.5f;
            var left = current.X + collider.Offset.X - collider.Size.X * 0.5f;
            var right = current.X + collider.Offset.X + collider.Size.X * 0.5f;
            foreach (var platform in staticPlatforms)
            {
                var platformCollider = platform.Collider!;
                var platformPosition = platform.Object.Transform.Position;
                var platformTop = platformPosition.Y + platformCollider.Offset.Y - platformCollider.Size.Y * 0.5f;
                var platformLeft = platformPosition.X + platformCollider.Offset.X - platformCollider.Size.X * 0.5f;
                var platformRight = platformPosition.X + platformCollider.Offset.X + platformCollider.Size.X * 0.5f;
                var overlapsX = right > platformLeft && left < platformRight;
                var crossedTop = previousBottom <= platformTop + 2f && currentBottom >= platformTop;
                if (!overlapsX || !crossedTop) continue;
                gameObject.Transform.Position = new Vector2(current.X, platformTop - collider.Offset.Y - collider.Size.Y * 0.5f);
                body.Velocity = new Vector2(body.Velocity.X, 0);
                body.IsGrounded = true;
                break;
            }
        }
    }
}
