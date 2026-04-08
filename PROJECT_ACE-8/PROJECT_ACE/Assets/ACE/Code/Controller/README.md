# Controller

Files:
- `AirplaneController.cs`
- `BaseRigidbodyController.cs`

## What this subsystem does

This is the top-level aircraft runtime coordinator.

It owns the Rigidbody-backed update loop and decides which lower-level aircraft subsystems are called every physics step.

## BaseRigidbodyController

`BaseRigidbodyController` is a thin base class.

### What it does
- requires a `Rigidbody`
- caches the rigidbody in `Start()`
- calls `HandlePhysics()` in `FixedUpdate()`

### Why it exists
It creates a clean split between:
- generic Rigidbody lifecycle
- aircraft-specific update logic

That lets `AirplaneController` stay focused on aircraft behavior rather than basic setup.

## AirplaneController

`AirplaneController` is the script that turns the aircraft into a composed system.

### Main references
- `BaseAirplaneInput input`
- `AirplaneCharacteristics characteristics`
- `List<Engine> engines`
- `List<Wheels> wheels`
- `List<ControlSurfaces> controlSurfaces`

### Start-up behavior
On startup it:
- sets the aircraft mass
- optionally moves the Rigidbody center of mass to a configured transform
- initializes `AirplaneCharacteristics`
- initializes each wheel

### Physics step behavior
On every physics step it runs, in order:
1. engines
2. wheels
3. control surfaces
4. aircraft characteristics

### Why that order makes sense
That order mirrors a prototype aircraft update chain:

- propulsion adds thrust
- wheels handle ground contact / brake / steer behavior
- control surfaces move the visible surfaces and control intent
- characteristic logic applies lift, drag, torque, and velocity shaping

## Important implementation detail

`AirplaneController` does **not** do the real physics math directly. It delegates.

That is an important architectural decision in this repo. The controller is not “the plane”; it is the scheduler and glue layer for smaller aircraft subsystems.

## Notable prototype behavior

The script updates mass in `Update()` based on speed:

- above a small speed threshold, mass is forced to a much larger value
- otherwise it uses the configured aircraft weight

That is a very prototype-style move. It suggests the author was using mass changes as a quick way to stabilize or bias behavior during certain phases of movement, rather than relying only on a more formal aerodynamic model.

## Why this folder matters

If you want to understand the aircraft as a system rather than as individual scripts, this is the first place to read.
