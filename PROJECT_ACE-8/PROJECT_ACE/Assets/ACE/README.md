# Assets / ACE

This folder is the main custom content package for the latest Airborne Renegade build.

## What this folder contains

- `Art`
- `Code`
- `Prefabs`
- `Scenes`

This is a clean and useful split. It keeps the simulator understandable by separating:

- presentation assets
- executable simulator logic
- reusable world objects
- mission contexts

## Folder guide

### `Art`
Contains audio, images, materials, and object-side art assets used by the simulator.

Read:
- [`Art/README.md`](Art/README.md)

### `Code`
Contains the real simulator logic. This is where the aircraft model, input handling, sensors, weapons, and mission systems live.

Read:
- [`Code/README.md`](Code/README.md)

### `Prefabs`
Contains reusable configured game objects such as the player aircraft, missiles, enemy aircraft, and SAM units.

Read:
- [`Prefabs/README.md`](Prefabs/README.md)

### `Scenes`
Contains mission scenes. The visible scene names strongly suggest at least:
- air-to-air mission content
- air-to-ground mission content

## Why this folder matters

If someone asked “where is the real Airborne Renegade project in this repo?”, this folder would be the shortest honest answer.

Everything else helps support it, explain it, or show how it evolved.
