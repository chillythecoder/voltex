using Voltex.Core.Engine;

public sealed class CoinPickup : SceneComponent
{
    public int ScoreValue { get; set; } = 10;
    public bool Collected { get; private set; }
    public void Collect() { if (Collected) return; Collected = true; Enabled = false; }
}
