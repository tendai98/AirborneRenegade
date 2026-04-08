# Terrain warning system

File:
- `TerrainWarningSystem.cs`

## What this subsystem does

This is a simple altitude-based warning system.

It plays:
- a lower-level altitude alert
- a more urgent pull-up alert

based on aircraft height above the world Y axis.

## How it works

### Enable logic
The warning system is initially off and becomes enabled only after the aircraft climbs above a minimum altitude once.

Why this likely exists:
to avoid false warnings right at startup or while parked.

### Warning bands
- below the minimum altitude -> caution behavior
- below the critical altitude -> urgent pull-up behavior

## Why this is separate from flight physics

This is cockpit logic, not vehicle physics.
It listens to the aircraft state and creates pilot feedback.

That separation is appropriate because the warning system should be easy to tweak without changing the actual flight model.
