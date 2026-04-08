# Enemy / S300X

Files visible in this subsystem:
- `S300X/SAM.cs`
- `S300X/SAMMissileLauncher.cs`
- `S300X/SAMRadar.cs`
- `S300X/TargetHomingRadar.cs`

## What this subsystem does

This folder implements a hostile SAM site concept around an S300-like ground threat.

It is built as a small composed system rather than one all-in-one script:

- a search / lock radar
- a launcher
- individual missiles
- a target-homing helper

## SAMRadar.cs

This script rotates the radar array, searches for aircraft, and escalates from search to lock.

### What it does
- tags the radar as `SEARCH-MODE` at startup
- tracks hostile aircraft contacts
- changes the radar tag to `RADAR-LOCK`
- starts a randomized fire-control timer
- clears lock when no threats remain

### Why it matters
This is what the player aircraft’s RWR can react to.

## SAMMissileLauncher.cs

This script manages the launcher battery.

### What it does
- watches the radar’s fire-control timing
- launches a SAM at a tracked aircraft
- removes missiles from the battery
- changes radar tag when the battery is empty
- respawns missiles after a reload delay

### Why it matters
The launcher is separated from the radar so the SAM site behaves like a system with state:
- detection
- lock
- fire-control delay
- launch
- reload

## SAM.cs

This is the missile behavior itself.

It mirrors the aircraft missile logic:
- arm
- accelerate
- guide toward target
- enable collision after a delay
- destroy targets within a blast radius

## TargetHomingRadar.cs

This small helper updates the SAM missile’s target when a detection trigger is entered.

## Why this folder matters

This is the other half of the combat loop.

The aircraft radar/RWR/weapons scripts are only part of the story. The enemy folder shows that the repo also tries to create believable hostile behavior that the pilot must detect, avoid, or suppress.
