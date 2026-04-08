# Assets / ACE / Code / Scripts

This folder is where Airborne Renegade becomes a real multi-system simulator.

The project is no longer only about flying the aircraft. At this point it also models pilot interaction, avionics, mission warnings, threats, and weapons.

## Subsystem map

- `CMDS`
- `ControlSurfaces`
- `Enemy`
- `Engine`
- `FlightSystem`
- `HOTAS`
- `Input`
- `Other`
- `Sensors`
- `StatusSystemManager`
- `TerrainWarningSystem`
- `WeaponSystem`
- `Wheels`

## 1. Input and pilot interaction

### `Input/BaseAirplaneInput.cs`
This is the control abstraction layer.

It exposes the main pilot control values used by the simulator, such as:
- pitch
- roll
- yaw
- throttle
- flaps
- air brakes
- wheel brakes

It also contains logic related to:
- sticky throttle behavior
- landing gear state and visuals
- trim mode
- sensor slew state
- keyboard mappings
- HOTAS-linked parameter handling

This file is important because it prevents the rest of the aircraft code from caring whether the pilot is using a keyboard or custom hardware.

### `HOTAS/HOTAS.cs`
This is the runtime bridge to external control hardware.

It polls:
- a throttle module over HTTP
- a sidestick source over UDP

It stores the state arrays and refreshes them on a repeating interval. This is one of the clearest examples that Airborne Renegade is designed to work with external devices and not only with in-engine input.

Read together with:
- [`../../../../../../HOTAS_SYSTEM_CODE/README.md`](../../../../../../HOTAS_SYSTEM_CODE/README.md)

## 2. Flight-system export and aircraft status

### `FlightSystem/FlightSystem.cs`
This script packages aircraft and HUD-related state into outbound messages. That includes values such as:
- altitude
- airspeed
- pitch / roll / yaw
- trim and sensor-related state

This strongly suggests a separate display, companion application, or external flight-computer style consumer.

### `StatusSystemManager/StatusManager.cs`
This is a narrower aircraft-status export path. It publishes items such as:
- fuel
- EPU state
- RPM
- rudder / elevator / flap state

Think of this as a more aircraft-system-focused telemetry stream.

## 3. Engine and vehicle hardware behavior

### `Engine/Engine.cs`
Handles engine startup, EPU behavior, fuel-linked operation, audio coupling, and thrust generation from throttle input.

### `ControlSurfaces/ControlSurfaces.cs`
Handles animated / functional surface response for:
- elevators
- flaps
- air brakes
- related surface geometry behavior

### `Wheels/Wheels.cs`
Connects wheel colliders to visible wheel transforms and handles braking / steering style interactions.

These three folders make up the “aircraft hardware behavior” layer of the simulator.

## 4. Warnings, survivability, and cockpit-state awareness

### `TerrainWarningSystem/TerrainWarningSystem.cs`
Provides altitude / pull-up warning behavior.

### `CMDS/CMDS.cs`
This folder represents countermeasure / defensive-system logic. Even if you do not read it first, its presence matters because it shows the simulator thinking beyond raw aircraft movement and into combat survivability.

## 5. Sensors and targeting

### `Sensors/Radar/Radar.cs`
Implements radar scan behavior, target detection, threat lists, locking behavior, and radar mode switching.

### `Sensors/RWRSystem/RWR.cs`
Implements radar warning receiver behavior, including:
- contact awareness
- radar lock warnings
- missile lock warnings
- bearing reporting

### `Sensors/TGTP/TargetingPodController.cs`
Implements targeting pod slewing and view / camera control behavior.

### `Sensors/TGTP/DataBridge.cs`
Acts as part of the targeting data / sensor path and should be read alongside the targeting pod controller.

Taken together, these files form the situational-awareness stack.

## 6. Weapons and stores

### `WeaponSystem/StoresManagementSystem.cs`
Tracks what the aircraft is carrying and what is available to fire. This includes store counts and inventory-style state.

### `WeaponSystem/WeaponsControlSystem.cs`
Acts as the release / mode / master-arm side of the combat system.

### Missile and gun classes
The folder also contains weapon object behavior classes such as:
- `AAMissile.cs`
- `AGMissile.cs`
- `HARMissile.cs`
- `MachineGun.cs`

This split is good design:
- one layer tracks what is loaded and selected
- another layer decides how the weapon system behaves
- individual weapon objects implement their own behavior

## 7. Enemy systems

### `Enemy/S300X`
This folder contains hostile SAM-related logic such as:
- launcher behavior
- radar behavior
- homing / targeting support

This matters because the simulator is not only a cockpit toy. It includes active hostile systems that create tactical interaction.

## 8. The bigger picture

The most important idea in this folder is that Airborne Renegade has moved into **subsystem architecture**.

You are not looking at one giant “player controller” script. You are looking at a simulator divided into interacting domains:
- pilot input
- aircraft behavior
- sensor awareness
- warning systems
- weapons
- threats
- telemetry / external interfaces

That is what makes this folder the core of the repo.

## Best files to start with

If you want the quickest high-value code tour:

1. `Input/BaseAirplaneInput.cs`
2. `HOTAS/HOTAS.cs`
3. `FlightSystem/FlightSystem.cs`
4. `Engine/Engine.cs`
5. `Sensors/Radar/Radar.cs`
6. `Sensors/RWRSystem/RWR.cs`
7. `Sensors/TGTP/TargetingPodController.cs`
8. `WeaponSystem/StoresManagementSystem.cs`
9. `WeaponSystem/WeaponsControlSystem.cs`
10. `Enemy/S300X/*`

That sequence gives you the pilot -> aircraft -> awareness -> weapons -> threat loop.
