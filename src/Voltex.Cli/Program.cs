using Voltex.Core.Build;
using Voltex.Core.Projects;

if (args.Length == 0) { Help(); return; }
try
{
    switch (args[0].ToLowerInvariant())
    {
        case "new" when args.Length >= 3:
            var project = await ProjectService.CreateAsync(args[1], args[2]);
            Console.WriteLine($"Created {project.Manifest.Name} at {project.RootPath}");
            break;
        case "info" when args.Length >= 2:
            var info = await VoltexProject.LoadAsync(args[1]);
            Console.WriteLine($"{info.Manifest.Name}\nEngine: {info.Manifest.DisplayVersion}\nPath: {info.RootPath}\nStartup scene: {info.Manifest.StartupScene}");
            break;
        case "build" when args.Length >= 2:
            var root = Path.GetFullPath(args[1]);
            var host = Directory.GetFiles(root, "*.csproj", SearchOption.TopDirectoryOnly).FirstOrDefault();
            if (host is null) throw new FileNotFoundException("No .csproj game host was found in the project root. Add a .NET player host before building.");
            var rid = args.Skip(2).FirstOrDefault(a => a.StartsWith("--rid="))?.Split('=', 2)[1] ?? "win-x64";
            var target = rid switch { "win-x64" => BuildTarget.WindowsX64, "osx-x64" => BuildTarget.MacOSX64, "osx-arm64" => BuildTarget.MacOSArm64, "linux-x64" => BuildTarget.LinuxX64, "android-arm64" => BuildTarget.AndroidArm64, _ => throw new ArgumentException("Unsupported RID: " + rid) };
            var result = await new BuildService().PublishAsync(new BuildRequest { ProjectPath = root, ProjectFile = host, Target = target });
            Console.WriteLine(result.Output); Console.Error.WriteLine(result.Error); Environment.ExitCode = result.ExitCode;
            break;
        default: Help(); break;
    }
}
catch (Exception ex) { Console.Error.WriteLine(ex.Message); Environment.ExitCode = 1; }

static void Help()
{
    Console.WriteLine("Voltex CLI 1.0 Zero\n  voltex new <name> <directory>\n  voltex info <project-folder-or-manifest>\n  voltex build <project-folder> [--rid=win-x64|osx-arm64|osx-x64|linux-x64|android-arm64]");
}
