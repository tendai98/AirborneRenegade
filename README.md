# Airborne Renegade

Airborne Renegade is a prototype combat flight-sim project built in Unity and supported by separate HOTAS firmware. This README pack is deliberately **code-first**: it explains what the major scripts do, how the subsystems talk to each other, and why the project is structured the way it is.

The repo contains many historical Unity project snapshots (`PROJECT_ACE-1` through `PROJECT_ACE-9`) plus hardware controller firmware under `HOTAS_SYSTEM_CODE`. The **final build** is [`PROJECT_ACE-9`](PROJECT_ACE-9/README.md): the source behind the last game and FLCS builds, plus a bench that runs the whole stack on one PC. Playable Linux builds are on the [`final-build` release](https://github.com/tendai98/AirborneRenegade/releases/tag/final-build).

The code walkthrough below was written against `PROJECT_ACE-8/PROJECT_ACE`; PROJECT_ACE-9 keeps the same structure and adds the scripts listed in its README.

## What this documentation is trying to do

This is **not** mainly a navigation guide. It is a technical walkthrough of the project as a collection of working subsystems:

- flight physics and aircraft state
- engine, throttle, fuel, and startup logic
- control surfaces and landing gear
- wheels and ground handling
- HOTAS integration
- radar, RWR, and targeting pod logic
- stores management, gun, and missile behavior
- cockpit/status export to other computers
- terrain warning and countermeasures
- enemy SAM behavior

## Architecture at a glance

The project behaves like a small distributed simulation system rather than a single isolated Unity scene.

1. **External controls**  
   Separate microcontroller code reads the sidestick and throttle hardware and exposes the state to Unity.

2. **Input integration layer**  
   Unity scripts read keyboard input or HOTAS data, normalize it, and turn it into pitch/roll/yaw/throttle/brake/flap intent.

3. **Aircraft core**  
   `AirplaneController` coordinates engines, wheels, control surfaces, and aerodynamic characteristics.

4. **Avionics and mission systems**  
   Radar, RWR, targeting pod, terrain warning, and stores management operate as separate scripts hanging off the aircraft.

5. **Display / companion computer output**  
   Several scripts continuously export state over UDP or TCP to external computers, dashboards, or display devices.

## Read the project in this order

### 1. Current integrated build
- [PROJECT_ACE-8 / PROJECT_ACE README](PROJECT_ACE-8/PROJECT_ACE/README.md)

### 2. Code architecture
- [Code overview](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/README.md)
- [Controller](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Controller/README.md)
- [Characteristics](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Characteristics/README.md)
- [Scripts overview](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/README.md)

### 3. Flight and vehicle subsystems
- [Input](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/Input/README.md)
- [HOTAS integration](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/HOTAS/README.md)
- [Engine](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/Engine/README.md)
- [Control surfaces](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/ControlSurfaces/README.md)
- [Wheels](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/Wheels/README.md)
- [Flight data export](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/FlightSystem/README.md)

### 4. Sensors and mission systems
- [Sensors overview](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/Sensors/README.md)
- [Radar](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/Sensors/Radar/README.md)
- [RWR](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/Sensors/RWRSystem/README.md)
- [Targeting pod / EO sensor](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/Sensors/TGTP/README.md)

### 5. Weapons and support systems
- [Weapon system](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/WeaponSystem/README.md)
- [Status export](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/StatusSystemManager/README.md)
- [Terrain warning](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/TerrainWarningSystem/README.md)
- [Countermeasures](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/CMDS/README.md)
- [Enemy / S300X](PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/Enemy/README.md)

### 6. Hardware controller firmware
- [HOTAS system code](HOTAS_SYSTEM_CODE/README.md)

## How to think about the code

A good mental model for this repo is:

- **MonoBehaviours as modules**
- **tags and simple string protocols as interfaces**
- **threads plus sockets as the external I/O layer**
- **inspector wiring instead of heavy framework code**
- **prototype-first realism rather than production-grade architecture**

That means the project is easy to follow once you accept that each script usually owns one clear responsibility, but it also means a lot of state is distributed across components, Unity Inspector references, GameObject tags, and ad-hoc network messages.

## Versioning note

The older `PROJECT_ACE-*` folders are valuable because they show the feature buildup over time, but the most complete picture of the system is in `PROJECT_ACE-8/PROJECT_ACE`. For documentation aimed at understanding the codebase, start there first.

## Honest notes

This project reads like a serious prototype, not a polished engine framework. That matters:

- several systems use hard-coded IP addresses and ports
- multiple scripts spin their own threads for network transmission
- some keyboard paths are active while HOTAS paths exist but are commented out
- several systems use string tags and encoded status strings instead of typed message contracts
- some features are clearly “good enough to prove the subsystem” rather than final implementations

That is not a flaw in the documentation. It is part of what the code is.
