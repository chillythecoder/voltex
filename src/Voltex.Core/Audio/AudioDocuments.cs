namespace Voltex.Core.Audio;

public sealed class SoundEffectDocument
{
    public string Name { get; set; } = "New SFX";
    public int SampleRate { get; set; } = 44100;
    public int Channels { get; set; } = 1;
    public List<SoundKeyframe> Envelope { get; set; } = [new(0, 1f), new(1, 0f)];
    public List<SoundNote> Notes { get; set; } = [];
}

public sealed record SoundKeyframe(float Time, float Value);
public sealed record SoundNote(int Pitch, float Start, float Length, float Volume = 1f, string Wave = "Square");

public sealed class MusicPattern
{
    public string Name { get; set; } = "Pattern 1";
    public int Tempo { get; set; } = 120;
    public int Steps { get; set; } = 16;
    public List<MusicNote> Notes { get; set; } = [];
}

public sealed record MusicNote(int Channel, int Step, int Pitch, int Duration = 1, float Volume = 1f);
