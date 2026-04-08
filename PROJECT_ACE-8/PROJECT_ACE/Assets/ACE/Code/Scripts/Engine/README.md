# Engine

File:
- `Engine.cs`

## What this subsystem does

This script models:

- emergency power unit behavior
- engine startup / shutdown state
- fuel depletion
- RPM generation
- thrust force output
- engine and EPU sound playback

## The basic engine model

The engine is not always available. The startup sequence has explicit state:

1. turn on EPU
2. build EPU power
3. once EPU power reaches the threshold, allow engine start
4. when the engine is powered, `CalculateForce()` returns forward thrust

That means thrust depends on system state, not just throttle.

## Why that matters

This is not a pure arcade “throttle = thrust” implementation. The project is trying to capture at least some aircraft startup behavior.

## Current runtime path

In `Update()`, the active path is:

- `HandlePropulsionKeyboard()`

A HOTAS version also exists:
- `HandlePropulsionHOTAS()`

but it is not the active runtime path in the checked-in update loop.

## What `CalculateForce()` does

When the engine is powered:

- throttle is clamped to `[0,1]`
- a power curve shapes the response
- RPM is derived from throttle
- fuel is reduced
- forward thrust is returned as `transform.forward * finalPower`

Why this approach works:
- the engine is still tunable in the Inspector
- the force model stays simple
- the startup system can remain separate from the thrust calculation

## Why audio is handled here

The EPU and engine audio loops are part of the engine state machine:

- when EPU runs, EPU audio loops
- when engine power is on, engine audio loops
- when fuel is exhausted or systems are shut down, audio stops

That is appropriate here because the sounds are directly tied to engine state transitions.

## Prototype character

This script is a believable subsystem prototype rather than a full turbofan model. It focuses on the states a pilot cares about:

- do I have auxiliary power?
- can I start the engine?
- is the engine on?
- do I still have fuel?
- how much thrust am I producing?
