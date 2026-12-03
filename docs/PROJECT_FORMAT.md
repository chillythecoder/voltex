# Project and asset formats

- `project.voltex.json`: project name, engine version, startup scene, render resolution, pixel-perfect flag, and build targets.
- `*.scene.json`: serialized scene metadata and object/component data.
- `*.sprite.json`: editable sprite document metadata, palette, layers, and frame pixel indices.
- `*.anim.json`: animation clip with FPS, looping, and keyframes.
- `*.tilemap.json`: map size, tile dimensions, cell IDs, and layers.
- `*.material.json`: material settings including texture reference, tint, and nearest/linear filtering.

PNG is recommended for pixel sprites and texture assets. WAV/OGG are recommended for source audio. Imported assets are copied into `Assets/` so project paths remain portable.
