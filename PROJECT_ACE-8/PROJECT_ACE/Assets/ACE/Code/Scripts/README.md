# Scripts overview

The `Scripts` folder contains the project’s mission, vehicle, avionics, and hardware subsystems.

## Subsystems

### Aircraft operation
- [Input](Input/README.md)
- [HOTAS](HOTAS/README.md)
- [Engine](Engine/README.md)
- [ControlSurfaces](ControlSurfaces/README.md)
- [Wheels](Wheels/README.md)
- [FlightSystem](FlightSystem/README.md)

### Sensors and avionics
- [Sensors overview](Sensors/README.md)
- [Radar](Sensors/Radar/README.md)
- [RWR](Sensors/RWRSystem/README.md)
- [Targeting pod](Sensors/TGTP/README.md)

### Combat and support
- [WeaponSystem](WeaponSystem/README.md)
- [StatusSystemManager](StatusSystemManager/README.md)
- [TerrainWarningSystem](TerrainWarningSystem/README.md)
- [CMDS](CMDS/README.md)
- [Enemy](Enemy/README.md)

## How to read the folder

These scripts are mostly horizontal modules. Each one usually owns a single responsibility:

- one script reads hardware
- one script maps inputs
- one script exports status
- one script scans radar
- one script controls the pod
- one script fires a missile

That makes the code easier to extend in a prototype setting.

## Common patterns used here

Across the folder, the project repeatedly uses:

- Unity trigger volumes for detection
- GameObject tags as classification data
- background threads for network transmission
- strings as status / telemetry packets
- Inspector references for wiring scripts together

## Why that matters

The project behaves like a cockpit-and-mission stack built on top of Unity, not like a single arcade controller. This folder is where most of that identity lives.
