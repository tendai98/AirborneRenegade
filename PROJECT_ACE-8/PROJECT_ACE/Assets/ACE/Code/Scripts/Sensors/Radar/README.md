# Radar

File:
- `Radar.cs`

## What this subsystem does

This is a scan-volume radar prototype built around a moving trigger volume.

It:
- sweeps the radar beam in X and Y
- changes scan volume
- classifies detected objects by tag
- keeps per-type contact lists
- toggles lock state
- plays a lock tone

## How it works

### Beam sweep
The script increments scan angles over time:
- `x` and `y` define the beam sweep
- `ANGLE_INCREMENT` controls step size
- `scanDuration` controls timing
- the radar object rotates to that angle

### Detection
When the beam trigger enters a collider, the script splits the collider tag and expects categories like:
- `AIR`
- `GROUND`
- `RADAR`

It then adds the contact to the corresponding list.

### Lock logic
Lock state depends on `radarMode`:
- AA strike mode -> air contacts
- AG strike mode -> ground contacts
- NAV mode -> radar contacts

If the currently relevant list becomes empty, the script clears the lock.

## Why a trigger-volume radar makes sense here

This is a pragmatic Unity-native solution:

- no need for a custom signal-processing model
- easy to visualize and tune
- contact classification piggybacks on scene setup and tags

For a prototype sim, this is a fast way to get radar-like behavior.

## Scan-volume controls

The script changes scan volume with keys such as:
- full scan
- 3/4 scan
- 1/2 scan
- 1/4 scan
- vertical emphasis
- horizontal emphasis

Why this matters:
the project is not only trying to find contacts, but to model the pilot interaction of choosing how the radar searches.

## Important limitation

The radar relies heavily on tag conventions and trigger geometry. That is simple and effective, but it also means the fidelity is scene-driven rather than sensor-model-driven.
