# VOLTEX — 1.0 Zero

![Voltex](assets/branding/voltex-logo.png)

**A 2D game creation studio for pixel games, platformers, and small game worlds.**

Voltex is a Windows desktop application with a separate Hub and Editor. It combines a project hub, scene editor, C# scripting workflow, pixel-art tools, tile maps, animation, audio, UI authoring, plugins, and multi-platform game-export targets.

> Voltex is an independent project inspired by the all-in-one creative workflow of fantasy consoles and the extensibility of full game engines. It is not affiliated with or endorsed by PICO-8, Lexaloffle, Unity, or Toby Fox.

## Current release line

| Version | Channel | Notes |
|---|---|---|
| **1.0 Zero** | First public foundation | Project hub, editor shell, Core scene/component model, C# compilation hooks, plugin API, starter 2D platformer template, and CI build pipelines. |

The repository is a foundation release, not a claim that every roadmap tool is already production-complete. The sections below distinguish the shipped foundation from planned editor depth.

## What is in this repository

- **Voltex Hub** — create/open projects, browse installed engine versions, and check GitHub releases for updates.
- **Voltex Editor** — scene/game workspace with Hierarchy, Inspector, project file browser, component quick-add, script launch, and dedicated Sprite, Animation, Tilemap, Audio, UI, and Texture workspaces.
- **Voltex Core** — project format, scenes, entities, 2D components, asset indexing, pixel sprite documents, tile maps, animation clips, materials, C# script compilation, plugin loading, and build request model.
- **Voltex CLI** — create, inspect, and build projects from a terminal.
- **Android game-player template** — starter host for the future Android game export pipeline; it is not the Voltex editor or Hub.
- **2D Platformer template** — sample scene, player controller, pickup script, and starter pixel assets.
- **GitHub Actions** — validates and packages the Windows Hub and Editor; game exporters are separate targets.

## Feature map

### Built into the 1.0 Zero foundation

- C# solution and shared engine Core.
- Project manifest (`project.voltex.json`) and scene JSON format.
- Scene objects and component model.
- 2D transform, sprite renderer, rigid body, box/circle collider, camera, animator, audio source, tilemap, character-controller, area, parallax, and script component types.
- Editor play preview with keyboard movement, jump input, gravity, and basic downward landing on static box platforms.
- Component factory registry for Inspector integration.
- C# script compilation service using Roslyn.
- Plugin interface and isolated assembly load contexts.
- Pixel sprite document model with palette, layers, frames, and pixel editing operations.
- Tilemap data model and animation clip model.
- Texture/material assignment model for cube, sphere, and block preview targets.
- Asset discovery and project creation helpers.
- Desktop build command abstraction and CI packaging workflows.
- GitHub release lookup for update/version discovery.

### Editor systems being expanded

The editor UI includes workspaces and integration points for the following. Some are currently starter surfaces and require further implementation before they should be treated as finished production tools:

- Full dockable panel layout and saved workspace layouts.
- Full sprite editor with selection, line, rectangle, fill, palette, onion-skin, layers, and frame timeline.
- Tilemap painting, collision painting, autotile rules, and multiple map layers.
- Animation timeline with keyframes, playback, and sprite-sheet export.
- Audio sequencer, sound-effect editor, mixer, and preview.
- UI canvas with anchors, containers, buttons, labels, images, and input controls.
- 2D physics contacts, collision layers/masks, joints, raycasts, and platformer helpers.
- Texture import/drop workflow and textured 3D primitive preview (cube, sphere, block).
- Asset packs, model libraries, plugin browser, and community project gallery.
- In-editor game view, profiler, debugger, and build profiles.

## Publish to GitHub

The prepared repository name is `chillythecoder/voltex`. Run the script in [GitHub setup](docs/GITHUB_SETUP.md) from your PC to create the GitHub repository and push the source using your own GitHub CLI sign-in.

## Requirements

- Windows 10/11 x64 to run the Voltex Hub and Editor
- .NET 10 SDK to build Voltex from source or publish desktop game projects
- Android SDK + Java 17 for Android game exports (once project-specific Android packaging is implemented)
- Linux build environment and AppImage tooling for `.AppImage` exports
- Visual Studio Code or another editor is optional; Voltex can open `.cs` files in VS Code, Notepad, or the OS default editor.

## Build from source

```bash
git clone https://github.com/chillythecoder/voltex.git
cd voltex
dotnet restore Voltex.sln
dotnet build Voltex.sln -c Release
```

Run the Hub:

```bash
dotnet run --project src/Voltex.Hub
```

Run the Editor directly:

```bash
dotnet run --project src/Voltex.Editor -- "path/to/project-folder"
```

Create a project with the CLI:

```bash
dotnet run --project src/Voltex.Cli -- new "My Pixel Platformer" ./MyPixelPlatformer
```

Build a game project (the target project must contain a buildable .NET game/player host):

```bash
dotnet run --project src/Voltex.Cli -- build ./MyPixelPlatformer --rid win-x64
```

## First project walkthrough

1. Start **Voltex Hub**.
2. Choose **New Project** and select **2D Platformer**.
3. Open the project in Voltex Editor.
4. Select an object in the Hierarchy and add components in the Inspector.
5. Right-click the Project panel to create folders or C# scripts.
6. Press **Play** and use **A/D** or the arrow keys to move; press **Space** to jump. The 1.0 Zero physics preview currently handles gravity and basic platform landing.
7. Double-click a `.cs` script to open it externally. Set `VOLTEX_CODE_EDITOR` to the full executable path to choose VS Code or another editor; otherwise Voltex opens the OS-associated editor and falls back to `code` / Notepad.
8. Use the Sprite, Animation, Tilemap, Audio, UI, and Texture workspaces as the asset authoring areas mature.

## Project layout

```text
MyGame/
├── project.voltex.json
├── Scenes/
│   └── Main.scene.json
├── Assets/
│   ├── Sprites/
│   ├── Textures/
│   ├── Maps/
│   ├── Audio/
│   ├── UI/
│   └── Scripts/
└── Plugins/
```

## Plugins

See [Plugin API](docs/PLUGIN_API.md). Plugins are `.dll` assemblies placed in a project's `Plugins/` folder. Each plugin implements `IVoltexPlugin` and can register component factories or editor actions through `PluginContext`.

Only install plugins from sources you trust. Plugins execute managed code with the permissions of the Voltex process; the loader is an extensibility mechanism, not a security sandbox.

## Voltex application vs. game exports

**Voltex itself is a Windows desktop application.** You install and run `Voltex Hub.exe` to manage engine versions and projects, then open `Voltex Editor.exe` to make games. The Hub and Editor are separate Windows programs. Voltex is not intended to be installed on Android as an APK.

Games created in Voltex are meant to be exported separately from the Windows editor:

| Game export target | Expected output | Notes |
|---|---|---|
| Windows x64 | `.exe` plus game data | Self-contained desktop game package |
| Linux x64 | `.AppImage` | Portable Linux application image |
| macOS | `.app` bundle (optionally zipped) | Separate Intel and Apple Silicon builds |
| Android | `.apk` | Installs the game on Android devices |

The export pipeline is a foundation: Windows publishing is wired through the .NET publish service; Android uses a separate game-player template; Linux AppImage creation and complete project-specific player packaging still need implementation. The Android template is **not** a Voltex mobile editor and is not included in the Voltex Windows installer.

## Voltex Windows release package

The GitHub Actions release workflow packages the actual engine for Windows x64. The archive contains:

- `VoltexHub.exe` — project and engine-version manager
- `Editor/Voltex.Editor.exe` — game editor
- Required runtime files and branding assets

Game export targets are configured within a game project and do not change the platform on which the Voltex editor runs. The release archive is currently a portable package, not a signed installer.

## Auto-updates and version Hub

The Hub queries the latest release from `chillythecoder/voltex` and can identify available versions. A project can pin its engine version in `project.voltex.json`. Version downloads become available when matching release assets have been published. The initial source checkout labels the development version **1.0 Zero**.

## Contributing

Read [CONTRIBUTING.md](CONTRIBUTING.md), review [ROADMAP.md](docs/ROADMAP.md), and open an issue for bugs or proposals.

## License

MIT. See [LICENSE](LICENSE).
