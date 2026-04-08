# CMDS (Countermeasures)

File:
- `CMDS.cs`

## What this subsystem does

This script is a lightweight countermeasure deployment controller.

In the current code, it mainly:
- watches HOTAS button and mode state
- plays a warning / release sound
- enforces a short deployment-active window

## Why this matters

Even though the implementation is simple, the role is clear:
the aircraft has a countermeasure concept, and release is gated by mode and HOTAS input.

## Current behavior

The script checks the current mode from sidestick parameters and reacts when the throttle module indicates the CMDS release button is active.

It then:
- plays the CMDS audio cue
- marks deployment active
- starts a thread that holds that state for a few seconds

## What this tells us

This subsystem looks like a placeholder or early functional version rather than a full flare/chaff simulation.

That is still important to document, because it shows the architecture intention:
- CMDS is its own aircraft subsystem
- release is supposed to be mode-aware
- cockpit feedback happens immediately
