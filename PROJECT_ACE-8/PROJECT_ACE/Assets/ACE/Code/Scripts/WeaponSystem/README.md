# Weapon system

Files:
- `StoresManagementSystem.cs`
- `AAMissile.cs`
- `AGMissile.cs`
- `HARMissile.cs`
- `MachineGun.cs`

## What this subsystem does

This folder contains the aircraft’s offensive systems:

- stores counting / master-arm style status
- air-to-air missile behavior
- air-to-ground missile behavior
- anti-radiation missile behavior
- machine gun firing logic

## StoresManagementSystem.cs

This script is the inventory and export layer.

### What it tracks
- AGM count
- AAM count
- HARM count
- gun rounds
- master-arm mode/status

### What it outputs
It sends an `SMS,...` packet over UDP to an external computer.

### Why it exists
The aircraft needs a central place to answer:
- what weapons are still onboard?
- is the system armed?
- what should the rest of the cockpit display?

## Missile scripts

The three missile scripts follow a very similar pattern:

1. receive a target name
2. add / configure a Rigidbody
3. start rocket motor and launch sound
4. accelerate for a configured time
5. rotate toward the target
6. arm collision after a short timer
7. self-destruct after timeout
8. apply blast-radius destruction on collision

### Why three scripts exist instead of one generic missile class
Because the project is still prototype-oriented, it is simpler to duplicate and tune:
- acceleration time
- turn behavior
- gravity use
- collider shape
- intended target class

That is faster for experimentation than over-abstracting too early.

## Important targeting behavior

The missile scripts use:
- `GameObject.FindGameObjectWithTag(targetName)`

That means the target handoff is tag-driven rather than using a persistent lock object or guidance bus.

Why that makes sense here:
- easy to wire in Unity
- easy to test
- enough for a prototype combat loop

## MachineGun.cs

The gun logic is mode- and trigger-driven.

It:
- checks HOTAS mode state
- checks trigger state
- checks master-arm and ammo count
- enables particle emission and sound while firing
- decrements ammo

Why this is implemented as a separate script:
the gun is not a “missile-like” weapon. It is continuous-fire behavior with audiovisual state and ammo drain.

## What this folder tells you about the project

Weapons here are treated as real aircraft subsystems, not just arcade effects. There is:
- arming logic
- separate stores tracking
- separate missile classes
- cockpit-facing inventory export
