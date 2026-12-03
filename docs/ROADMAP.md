# Voltex Roadmap

## 1.0 Zero — foundation

- [x] C# solution and cross-platform Avalonia desktop shell
- [x] Hub shell and release feed lookup
- [x] Project manifest and starter project creation
- [x] Scene/component model and Inspector component registry
- [x] Asset browser indexing and folder/script creation hooks
- [x] Roslyn C# compile service
- [x] Plugin API and assembly loading
- [x] Sprite, frame, tilemap, material and animation data models
- [x] Windows/macOS/Linux release workflow and Android APK workflow scaffold

## 1.x — creator tools

- [ ] Fully interactive scene transform gizmos and viewport selection
- [ ] Runtime preview, input map, and 2D collision solver
- [ ] Sprite editor: pencil, eraser, line, rectangle, bucket, select, layers, palette, import/export
- [ ] Pixel-art animation timeline, onion skin, tags, playback and sprite-sheet export
- [ ] Tilemap painting, collision layers, autotiling and reusable tile palettes
- [ ] Sound-effect editor, music pattern sequencer, audio mixer and WAV/OGG export
- [ ] Texture browser with file drag/drop onto 3D cube/sphere/block material previews
- [ ] UI designer with anchors, layout containers, buttons, labels, images and input fields
- [ ] Full Inspector editing for every built-in component and custom plugin component
- [ ] Build profiles, export presets, Android signing configuration, desktop installers

## 2.x — ecosystem

- [ ] Dockable workspaces, shortcuts, undo/redo and command palette
- [ ] Plugin browser, asset/model library, project templates and package manager
- [ ] Community showcase / game browser with opt-in uploads
- [ ] Debugger, profiler, frame-step, logs and remote device preview
- [ ] Scene/prefab system, animation state machines and reusable UI themes
- [ ] Localization, save-data, input rebinding and accessibility helpers

## Design principles

1. Keep the 2D pixel workflow fast and discoverable.
2. Let beginners create a scene without leaving the editor.
3. Keep C# and external code editors first-class for advanced projects.
4. Make project files readable, portable, and version-control friendly.
5. Ship desktop builds first; make Android a supported export target with documented setup.
