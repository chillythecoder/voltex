namespace Voltex.Core.Build;

public enum BuildTarget { WindowsX64, MacOSArm64, MacOSX64, LinuxX64, AndroidArm64 }
public sealed class BuildRequest
{
    public string ProjectPath { get; set; } = "";
    public string ProjectFile { get; set; } = "";
    public string OutputDirectory { get; set; } = "Builds";
    public BuildTarget Target { get; set; } = BuildTarget.WindowsX64;
    public bool SelfContained { get; set; } = true;
    public string Configuration { get; set; } = "Release";
}
public sealed record BuildResult(bool Success, int ExitCode, string Output, string Error);
