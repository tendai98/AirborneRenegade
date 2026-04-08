# Airborne Renegade

Airborne Renegade is a prototype flight simulator / combat-systems project built in Unity and supported by separate HOTAS hardware code. This repository is not a single clean Unity project with one linear codebase; it is a project history. The folders capture different stages of the simulator as new systems were introduced, reorganized, or split into dedicated builds.

This documentation pack is written to help you understand the repository **as an evolving system**, not just as a collection of folders. It focuses on the **code**, **core subsystems**, **feature growth**, and the assets that support them.

Project site: <https://airbornerenegade.tendaibhebhe.com/>

## How to read this repo

The repo makes the most sense if you read it in this order:

1. **Latest integrated build**
   - [`PROJECT_ACE-8/PROJECT_ACE/README.md`](PROJECT_ACE-8/PROJECT_ACE/README.md)
   - This is the best place to understand the project as a whole.

2. **Subsystem breakdown of the latest build**
   - [`PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/README.md`](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/README.md)
   - [`PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/README.md`](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/README.md)
   - [`PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/README.md`](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/README.md)
   - [`PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Art/README.md`](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Art/README.md)
   - [`PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Prefabs/README.md`](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Prefabs/README.md)

3. **Hardware interface**
   - [`HOTAS_SYSTEM_CODE/README.md`](HOTAS_SYSTEM_CODE/README.md)

4. **Repository evolution**
   - [`PROJECT_ACE-1/README.md`](PROJECT_ACE-1/README.md)
   - [`PROJECT_ACE-2/README.md`](PROJECT_ACE-2/README.md)
   - [`PROJECT_ACE-3/README.md`](PROJECT_ACE-3/README.md)
   - [`PROJECT_ACE-4/README.md`](PROJECT_ACE-4/README.md)
   - [`PROJECT_ACE-5/ACE_FLCS/README.md`](PROJECT_ACE-5/ACE_FLCS/README.md)
   - [`PROJECT_ACE-6/ACE_FLCS/README.md`](PROJECT_ACE-6/ACE_FLCS/README.md)
   - [`PROJECT_ACE-7/README.md`](PROJECT_ACE-7/README.md)

## Repository map

### HOTAS_SYSTEM_CODE
Contains the side-stick controller firmware. This is the hardware-facing part of the project: analog stick axes, mode switches, slew controls, and button state packaging for the simulator.

### PROJECT_ACE-1 to PROJECT_ACE-4
These appear to be earlier Unity snapshots where the project is still organized around a compact `ACE` package. The important story in these folders is not polish; it is the emergence of the base flight model, airplane controller, and input structure.

### PROJECT_ACE-5 and PROJECT_ACE-6
These introduce an `ACE_FLCS` project layout. These folders are useful if you want to inspect the point where the project becomes more explicitly focused on the flight-control-computer side of the simulator.

### PROJECT_ACE-7
Acts like a bridge folder, containing both `ACE_FLCS` and `PROJECT_ACE`. Read this as a transitional stage where multiple branches of the simulator architecture were being carried at the same time.

### PROJECT_ACE-8/PROJECT_ACE
This is the most complete and most useful build in the repository. It contains the strongest evidence of an integrated combat-simulator architecture:
- airplane physics and characteristics
- engines and control surfaces
- wheels / landing gear interaction
- input abstraction and HOTAS integration
- flight-system data export
- status system export
- radar, RWR, and targeting pod logic
- terrain warning
- countermeasures
- weapons and stores management
- enemy SAM / radar behavior
- scenes, art, audio, images, and prefabs

## Core architecture

Airborne Renegade is best understood as **several interacting layers**:

### 1. Vehicle simulation layer
This is where the aircraft body, rigidbody handling, characteristics, thrust, drag, lift, pitch, roll, yaw, braking, and control-surface motion are defined.

### 2. Pilot input layer
This layer normalizes keyboard and HOTAS inputs into simulator controls such as pitch, roll, yaw, throttle, flaps, wheel brakes, gear actions, sensor slewing, and trim behavior.

### 3. Avionics and situational awareness layer
This includes radar scanning, radar-warning-receiver behavior, targeting pod slewing, and warning logic such as pull-up / altitude alerts.

### 4. Combat and stores layer
This layer decides what is loaded, what is armed, what mode the aircraft is in, and how weapons are released.

### 5. External system / telemetry layer
Some systems export aircraft state or cockpit-like data over UDP or HTTP-adjacent interfaces. This matters because the project is bigger than an isolated Unity scene; it behaves more like a simulator platform with external displays or companion modules.

### 6. Threat / mission layer
Enemy radar and SAM systems create a hostile environment for the player aircraft, enabling air-to-air and air-to-ground mission scenarios.

## What is actually important in this repo

This repo contains a lot of Unity project structure, but the real value is in the custom code and the way it is split into aircraft subsystems. The key files and folders to understand are:

- `Assets/ACE/Code/Characteristics`
- `Assets/ACE/Code/Controller`
- `Assets/ACE/Code/Scripts/CMDS`
- `Assets/ACE/Code/Scripts/ControlSurfaces`
- `Assets/ACE/Code/Scripts/Enemy`
- `Assets/ACE/Code/Scripts/Engine`
- `Assets/ACE/Code/Scripts/FlightSystem`
- `Assets/ACE/Code/Scripts/HOTAS`
- `Assets/ACE/Code/Scripts/Input`
- `Assets/ACE/Code/Scripts/Sensors`
- `Assets/ACE/Code/Scripts/StatusSystemManager`
- `Assets/ACE/Code/Scripts/TerrainWarningSystem`
- `Assets/ACE/Code/Scripts/WeaponSystem`
- `Assets/ACE/Code/Scripts/Wheels`

## Suggested documentation path

If you only want the shortest useful path:

- Start here: [`PROJECT_ACE-8/PROJECT_ACE/README.md`](PROJECT_ACE-8/PROJECT_ACE/README.md)
- Then read: [`PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/README.md`](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/README.md)
- Then read: [`HOTAS_SYSTEM_CODE/README.md`](HOTAS_SYSTEM_CODE/README.md)

If you want the history:

- Start with [`PROJECT_ACE-1/README.md`](PROJECT_ACE-1/README.md)
- Jump to [`PROJECT_ACE-5/ACE_FLCS/README.md`](PROJECT_ACE-5/ACE_FLCS/README.md)
- Then end with [`PROJECT_ACE-8/PROJECT_ACE/README.md`](PROJECT_ACE-8/PROJECT_ACE/README.md)

## Notes on repo style

This repository appears to preserve working versions and experiments rather than being trimmed into a single canonical source tree. That means:
- duplicated ideas across versions are expected
- some systems move between layouts
- some folders are more useful as historical checkpoints than as active codebases

That is normal for an R&D-heavy personal simulator project.

## Documentation index

- [`HOTAS_SYSTEM_CODE/README.md`](HOTAS_SYSTEM_CODE/README.md)
- [`PROJECT_ACE-1/README.md`](PROJECT_ACE-1/README.md)
- [`PROJECT_ACE-2/README.md`](PROJECT_ACE-2/README.md)
- [`PROJECT_ACE-3/README.md`](PROJECT_ACE-3/README.md)
- [`PROJECT_ACE-4/README.md`](PROJECT_ACE-4/README.md)
- [`PROJECT_ACE-5/ACE_FLCS/README.md`](PROJECT_ACE-5/ACE_FLCS/README.md)
- [`PROJECT_ACE-6/ACE_FLCS/README.md`](PROJECT_ACE-6/ACE_FLCS/README.md)
- [`PROJECT_ACE-7/README.md`](PROJECT_ACE-7/README.md)
- [`PROJECT_ACE-8/PROJECT_ACE/README.md`](PROJECT_ACE-8/PROJECT_ACE/README.md)
- [`PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/README.md`](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/README.md)
- [`PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/README.md`](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/README.md)
- [`PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/README.md`](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/README.md)
- [`PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Art/README.md`](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Art/README.md)
- [`PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Prefabs/README.md`](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Prefabs/README.md)
