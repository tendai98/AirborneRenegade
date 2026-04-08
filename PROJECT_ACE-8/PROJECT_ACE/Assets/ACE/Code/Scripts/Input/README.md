# Input

File:
- `BaseAirplaneInput.cs`

## What this subsystem does

`BaseAirplaneInput` is the aircraft intent layer.

It converts either:
- keyboard input
- or external HOTAS state

into normalized values the rest of the aircraft can use:

- pitch
- roll
- yaw
- throttle
- flaps
- air brakes
- wheel brakes

It also owns:
- landing gear state
- sidestick sensor-slew mode
- trim mode flags
- sticky throttle behavior

## Why this script exists

The aircraft physics and surface logic should not care whether commands came from a keyboard or from custom hardware. This script provides that separation.

## Current runtime behavior

In the current file, `Update()` calls:

- `HandleKeyboardInput()`

The HOTAS path exists, but is commented out in the update loop.

That is important. It means the script already has a hardware integration model, but the active runtime path in the checked-in code is the keyboard fallback / dev path.

## Keyboard path

The keyboard path reads Unity input axes:

- `Pitch`
- `Roll`
- `Yaw`
- `Throttle`
- `Flaps`
- `AirBrakes`

This is the simplest possible way to keep the aircraft controllable without the external hardware.

## HOTAS path

`HandleHOTASInput()` is where the deeper intent mapping lives.

### What it does
- reads throttle module state and sidestick packets
- toggles whether the sidestick is controlling aircraft motion or sensor slewing
- handles nose-wheel steering mode
- maps analog sidestick ranges into normalized roll and pitch
- maps button states into yaw, trim behavior, landing gear, flaps, air brakes, wheel brakes, and throttle

### Why it is structured this way
The sidestick is doing more than just stick input. It is being multiplexed between:
- normal flight control
- sensor/pod slew control

That is why the script needs explicit mode logic rather than just reading one set of axes all the time.

## Landing gear logic

This script also directly manipulates landing gear door transforms and collider activation.

Why this sits here:
- landing gear deployment is really an input-driven aircraft-state change
- the project ties the “gear command” directly to visible transforms and collider state

This is a prototype choice: simple and direct, even if a larger project might isolate animation from command handling.

## Sticky throttle

`StickyThrottleControl()` integrates throttle over time instead of instantly applying raw throttle input.

Why this exists:
- it makes throttle behave more like an aircraft lever than a spring-loaded axis
- engine force can then read a smoother persistent throttle state

## Honest note

This file mixes:
- input normalization
- gear state management
- mode switching
- some cockpit-like logic

That is a bit broad, but it also reflects the reality of the project: input handling is one of the main places where the aircraft, cockpit, and hardware all meet.
