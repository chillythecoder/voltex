using System.Text.Json.Serialization;

namespace Voltex.Core.UI;

public sealed class UiDocument
{
    public string Name { get; set; } = "Main UI";
    public int Width { get; set; } = 320;
    public int Height { get; set; } = 180;
    public List<UiElement> Elements { get; set; } = [];
}

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$element")]
[JsonDerivedType(typeof(UiButton), "UiButton")]
[JsonDerivedType(typeof(UiLabel), "UiLabel")]
[JsonDerivedType(typeof(UiImage), "UiImage")]
[JsonDerivedType(typeof(UiPanel), "UiPanel")]
[JsonDerivedType(typeof(UiInputField), "UiInputField")]
public abstract class UiElement
{
    public string Name { get; set; } = "UI Element";
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; } = 64;
    public float Height { get; set; } = 24;
    public string Anchor { get; set; } = "TopLeft";
}

public sealed class UiButton : UiElement { public string Text { get; set; } = "Button"; public string OnClickEvent { get; set; } = ""; }
public sealed class UiLabel : UiElement { public string Text { get; set; } = "Label"; public int FontSize { get; set; } = 12; }
public sealed class UiImage : UiElement { public string? TexturePath { get; set; } }
public sealed class UiPanel : UiElement { public string Background { get; set; } = "#172232"; public List<UiElement> Children { get; set; } = []; }
public sealed class UiInputField : UiElement { public string Placeholder { get; set; } = "Enter text"; }
