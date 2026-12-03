using System.Diagnostics;

namespace Voltex.Core.Build;

public sealed class BuildService
{
    public async Task<BuildResult> PublishAsync(BuildRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.ProjectFile) || !File.Exists(request.ProjectFile))
            return new BuildResult(false, 2, "", "The selected game host project file does not exist.");
        var rid = request.Target switch
        {
            BuildTarget.WindowsX64 => "win-x64",
            BuildTarget.MacOSArm64 => "osx-arm64",
            BuildTarget.MacOSX64 => "osx-x64",
            BuildTarget.LinuxX64 => "linux-x64",
            BuildTarget.AndroidArm64 => "android-arm64",
            _ => throw new ArgumentOutOfRangeException(nameof(request.Target))
        };
        var output = Path.GetFullPath(Path.Combine(request.ProjectPath, request.OutputDirectory, rid));
        Directory.CreateDirectory(output);
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = request.ProjectPath,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        start.ArgumentList.Add("publish");
        start.ArgumentList.Add(request.ProjectFile);
        start.ArgumentList.Add("-c"); start.ArgumentList.Add(request.Configuration);
        start.ArgumentList.Add("-r"); start.ArgumentList.Add(rid);
        start.ArgumentList.Add("-o"); start.ArgumentList.Add(output);
        start.ArgumentList.Add("--self-contained"); start.ArgumentList.Add(request.SelfContained ? "true" : "false");
        if (request.Target == BuildTarget.AndroidArm64)
        {
            start.ArgumentList.Add("-f");
            start.ArgumentList.Add("net10.0-android");
        }

        using var process = new Process { StartInfo = start };
        process.Start();
        var stdout = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var stderr = process.StandardError.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);
        return new BuildResult(process.ExitCode == 0, process.ExitCode, await stdout, await stderr);
    }
}
