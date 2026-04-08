# Wheels

File:
- `Wheels.cs`

## What this subsystem does

This script wraps Unity `WheelCollider` behavior for the aircraft landing gear.

It handles:

- syncing wheel meshes to collider pose
- braking
- steering

## How it works

### Initialization
`InitWheel()` nudges motor torque away from zero, likely to stabilize or wake the collider behavior.

### Runtime
`HandleWheel()`:
- updates wheel mesh position/rotation from `WheelCollider.GetWorldPose()`
- applies brake torque when wheel brakes are active
- applies steering angle from aircraft yaw input when steering is enabled

## Why this exists separately

Wheels are a different operating regime from airborne flight.

They need:
- collider-based ground contact
- brake torque
- steering angle
- mesh pose syncing

Putting that into the main controller would make the aircraft script harder to read and harder to tune.

## Why the design is useful

This separation lets the project treat the aircraft like two machines:

- a flying body in the air
- a wheeled vehicle on the ground

That is exactly what a flight-sim prototype needs.
