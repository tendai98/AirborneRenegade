# Assets / ACE / Code

This folder contains the main code architecture of the latest Airborne Renegade build.

## Main areas

- `Characteristics`
- `Controller`
- `Scripts`

That split is meaningful:

- **Characteristics** defines how the aircraft should behave as a flying object
- **Controller** ties the aircraft object to Unity rigidbody handling
- **Scripts** holds the subsystem-level logic that makes the project feel like a simulator

## Characteristics

### `AirplaneCharacteristics.cs`
This is the aircraft behavior model.

It contains the parameters and runtime calculations that shape flight behavior, including ideas such as:
- speed limits
- lift
- drag
- flap effects
- pitch / roll / yaw influence
- banking effects
- velocity alignment

This file is one of the best places to understand how the project turns player input into something that feels aircraft-like instead of just moving a rigidbody around.

## Controller

### `BaseRigidbodyController.cs`
A lightweight base that centralizes rigidbody-driven physics updates.

### `AirplaneController.cs`
The main airplane object controller. This file connects the aircraft rigidbody to the rest of the aircraft subsystems, including:
- mass and center of gravity
- engine handling
- wheel handling
- control-surface updates
- characteristics updates

This file is effectively the “bring the airplane together” layer.

## Scripts

This is where the project becomes much more than a basic aircraft controller.

Read the full subsystem breakdown here:
- [`Scripts/README.md`](Scripts/README.md)

## Recommended reading order

1. `Characteristics/AirplaneCharacteristics.cs`
2. `Controller/BaseRigidbodyController.cs`
3. `Controller/AirplaneController.cs`
4. [`Scripts/README.md`](Scripts/README.md)

That order gives you:
- the flight model
- the rigidbody execution pattern
- the aircraft integration layer
- the wider simulator systems
