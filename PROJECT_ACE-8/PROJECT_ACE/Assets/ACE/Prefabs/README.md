# Assets / ACE / Prefabs

This folder contains reusable configured objects for the latest Airborne Renegade build.

## Why prefabs matter here

For a simulator like this, prefabs are where code and assets become usable mission objects.

A prefab answers questions like:
- what aircraft is spawned?
- what threat system is placed in the scene?
- what missile object is actually fired?
- what is the player platform versus the threat platform?

## Main prefab groups visible in this repo

### Airplane
- `F16F.prefab`

This appears to be the main player-aircraft style platform in the latest build.

### Enemies
This folder includes hostile and mission-side prefabs such as:
- `MIG29.prefab`
- `SU33.prefab`
- `S300_Missle_Launcher.prefab`
- `S300_Radar_Unit.prefab`
- `SAMMissile.prefab`
- additional R-series prefabs

This gives the project real mission-side variety and supports both airborne and ground-based threats.

### Missiles
The missile folder includes:
- `AAM.prefab`
- `AGM.prefab`
- `HARM.prefab`
- `RocketMotor.prefab`
- `SAMRocket.prefab`

This cleanly mirrors the weapons-system code and makes the stores / launch logic easier to reason about.

## Why this folder is useful

The prefab structure is one of the clearest ways to see what the simulator is trying to support at the mission level:

- fighter aircraft
- ground-based radar and SAM systems
- missile classes for different roles
- reusable configured world objects instead of one-off scene-only logic

## Read next

- [`../Code/Scripts/README.md`](../Code/Scripts/README.md)
- [`../Art/README.md`](../Art/README.md)

Those folders explain the behavior and presentation that these prefabs are built from.
