using System.Numerics;
using Voltex.Core.Engine;

public sealed class PlayerController : SceneComponent
{
    public float RunSpeed { get; set; } = 180;
    public float JumpImpulse { get; set; } = 360;
    public bool CanDoubleJump { get; set; }

    public override void OnUpdate(float deltaSeconds)
    {
        // Read the Horizontal and Jump actions from your project's Input2D map.
        // Update the attached Rigidbody2D velocity here.
    }
}
