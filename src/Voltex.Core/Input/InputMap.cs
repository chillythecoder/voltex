namespace Voltex.Core.Input;

public sealed class InputMap
{
    public string Name { get; set; } = "Default";
    public List<InputAction> Actions { get; set; } =
    [
        new InputAction { Name = "MoveLeft", Bindings = ["A", "Left"] },
        new InputAction { Name = "MoveRight", Bindings = ["D", "Right"] },
        new InputAction { Name = "Jump", Bindings = ["Space", "GamepadSouth"] },
        new InputAction { Name = "Interact", Bindings = ["E", "GamepadWest"] }
    ];
}

public sealed class InputAction
{
    public string Name { get; set; } = "Action";
    public List<string> Bindings { get; set; } = [];
    public float DeadZone { get; set; } = 0.15f;
}
