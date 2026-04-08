# Control surfaces

File:
- `ControlSurfaces.cs`

## What this subsystem does

This script drives the visible movement of aircraft surfaces.

It converts aircraft input into target surface angles for:

- elevators
- trailing-edge flaps
- leading-edge flaps
- air brakes

It also stores a rudder-derived yaw value that other systems can read.

## Important distinction

This script is mostly about **surface motion and presentation**, not about the main flight physics.

The aerodynamic torque is handled in `AirplaneCharacteristics.cs`.
This script makes the aircraft look and behave like it has real moving surfaces.

## How it works

### Step 1: choose the input source
`HandleControlSurface()` maps a surface type to one aircraft input channel:

- elevators -> pitch
- trailing-edge flaps -> roll
- leading-edge flaps -> flaps
- air brakes -> air-brake command

### Step 2: compute desired angle
`wantedAngle = maxAngle * inputValue`

### Step 3: animate the mesh
In `Update()`, the surface graphic is rotated toward the desired angle using `Quaternion.Slerp`.

## Why the offset logic exists

The script contains hard-coded orientation offsets for:
- trailing-edge flap visuals
- leading-edge flap visuals
- different brake surfaces

That is there because the real model pivots and default mesh orientations are not all aligned to a clean zeroed axis. Instead of rebuilding the art or introducing a full rigging system, the script fixes those offsets in code.

## Why that makes sense here

For a prototype, this is efficient:
- the visual surface movement becomes believable
- the art can stay as-is
- each surface still gets a consistent input-driven motion path

## Takeaway

This script is a bridge between control logic and aircraft presentation. It is one of the reasons the project feels like a machine with working surfaces rather than a rigid flying object.
