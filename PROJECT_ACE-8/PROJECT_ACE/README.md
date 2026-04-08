# PROJECT_ACE-8 / PROJECT_ACE

This folder is the current integrated implementation of Airborne Renegade.

If you only want to understand one version of the simulator, start here.

## What this build contains

This build pulls together the project’s major ideas into one Unity package:

- an aircraft controller built on Rigidbody physics
- aircraft characteristic calculations for lift, drag, speed, and torque
- separate scripts for engine, wheels, and moving surfaces
- avionics-style systems for radar, RWR, targeting pod, and warnings
- weapons and stores behavior
- enemy SAM logic
- network output to external dashboards / computers
- integration with external HOTAS hardware

## Why this version matters

Earlier project folders are useful historically, but this one is where the repo stops being just a set of experiments and starts looking like a connected simulator stack.

The code here shows the project’s actual architectural pattern:

- hardware controllers provide raw control state
- Unity turns that state into aircraft input
- the aircraft controller applies forces, torques, and surface motion
- avionics and weapons scripts layer mission behavior on top
- external computers receive telemetry, pod imagery, and status data

## Important folders

- [Assets/ACE/Code](Assets/ACE/Code/README.md) — code overview
- `Assets/ACE/Scenes` — mission scenes and test scenes
- `Assets/ACE/Prefabs` — aircraft, missile, and mission prefabs
- `Assets/ACE/Art` — materials, textures, UI, and media assets

## The core runtime chain

A useful simplified chain is:

`HOTAS firmware -> HOTAS.cs -> BaseAirplaneInput -> AirplaneController -> Engines / Wheels / ControlSurfaces / AirplaneCharacteristics`

Then on top of that:

`Flight state -> Radar / RWR / TGP / Weapon system / Status output / Warning systems`

## What to read next

- [Code overview](Assets/ACE/Code/README.md)
