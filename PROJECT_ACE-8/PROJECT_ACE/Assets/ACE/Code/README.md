# Code overview

The code in `Assets/ACE/Code` is organized by function rather than by inheritance depth or engine subsystems.

## Main folders

- [Controller](Controller/README.md)  
  The top-level aircraft coordinator that owns the Rigidbody loop.

- [Characteristics](Characteristics/README.md)  
  Aerodynamic and rotational behavior: lift, drag, pitch, roll, yaw, and banking.

- [Scripts](Scripts/README.md)  
  The supporting systems that make the aircraft feel like a vehicle and combat platform rather than just a physics body.

## Why the separation exists

The split is actually sensible for a prototype:

- `Controller` answers: **what gets updated every physics step?**
- `Characteristics` answers: **how should the body behave in the air?**
- `Scripts` answers: **what mission or hardware subsystem feeds into the aircraft?**

This keeps the project from collapsing into one giant “plane script”.

## How the code interacts

### Aircraft core
- `BaseRigidbodyController` owns the Rigidbody reference and calls `HandlePhysics()` in `FixedUpdate`.
- `AirplaneController` overrides that method and fans the update out to the engines, wheels, control surfaces, and characteristic model.

### Flight behavior
- `AirplaneCharacteristics` computes forward speed, lift, drag, and control torques.

### Input
- `BaseAirplaneInput` provides normalized aircraft intent.
- `HOTAS.cs` pulls real hardware state into Unity.

### Avionics and weapons
- Sensor and weapon scripts mostly hang off the aircraft and work by:
  - reading input/HOTAS state
  - using trigger colliders and tags
  - exporting strings over UDP/TCP
  - toggling effects, audio, and child transforms

## Design character of the code

This codebase prefers:

- explicit MonoBehaviour references
- readable, local logic
- lots of small subsystem scripts
- network messages as strings
- direct Unity object lookups and tags

It does **not** prefer:

- deep abstraction
- generic service layers
- typed networking protocols
- centralized state ownership

That tells you the project was built to get systems working together quickly and visibly.
