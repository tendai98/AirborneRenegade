# Characteristics

File:
- `AirplaneCharacteristics.cs`

## What this subsystem does

This script is the project’s simplified flight model.

It turns a Rigidbody plus control input into:

- forward speed
- airspeed in kph
- lift
- drag
- pitch torque
- roll torque
- yaw torque
- bank torque
- velocity / rotation alignment

## The core idea

The aircraft does **not** use a full aerodynamic simulation. Instead, it uses a practical prototype approach:

- derive speed from local Rigidbody velocity
- estimate lift from speed and angle of attack
- add torques from player input
- gently realign the Rigidbody toward its forward direction

That gives a flyable aircraft without requiring a full CFD-style model.

## Main stages

### 1. Forward speed
The script converts world velocity into aircraft-local velocity and uses the local Z component as forward speed.

### 2. Lift
Lift is based on:
- normalized speed
- a configurable lift curve
- a squared angle-of-attack factor using the dot product between velocity direction and forward direction

Why this is done:
- fast enough for gameplay
- tunable from the Inspector
- avoids a more complex lift table system

### 3. Drag
Drag increases with:
- forward speed
- flap deployment

Why this is done:
- gives a direct gameplay penalty for flaps
- gives speed-dependent damping without a full drag model

### 4. Control torques
The script adds torque for:
- pitch
- roll
- yaw
- banking tendency

Why this is done:
- it lets the aircraft feel responsive even if the mesh and surfaces are controlled elsewhere
- the surface animation script is visual, while this script is physical

### 5. Rigidbody alignment
The script uses slerp operations to:
- nudge velocity toward the aircraft’s forward axis
- rotate the Rigidbody toward the current velocity direction

Why this is done:
- stabilizes the prototype
- reduces ugly drift or disconnect between where the jet points and where the body moves

## Why this script matters

This file is where the repo stops being “a model with controls” and becomes “an aircraft that flies”.

## Honest note

This is a pragmatic gameplay-oriented flight model, not a formal aerodynamics package. That is exactly why it is valuable: you can see the minimum logic needed to make the rest of the simulator stack believable.
