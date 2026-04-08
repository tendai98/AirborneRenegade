# PROJECT_ACE-8 / PROJECT_ACE

This is the most important folder in the repository.

If you only have time to understand one version of Airborne Renegade, start here.

## Why this is the main reference build

This version contains the clearest evidence of the project becoming a full simulator platform rather than just a controllable aircraft prototype.

The project has:
- a stronger code hierarchy
- separate subsystem folders
- aircraft characteristics and physics handling
- avionics and sensor logic
- weapons and stores logic
- threat behavior
- mission scenes
- audio, image, material, and prefab assets

## Top-level project structure

This Unity project includes the expected Unity folders and solution files, but the important part is the `Assets` tree.

Inside `Assets`, the custom project content is centered around:

- `ACE`
- `ConeCollider`
- other Unity-side support content

The `ACE` folder is the real heart of the project.

## The `ACE` package

Go here next:

- [`Assets/ACE/README.md`](Assets/ACE/README.md)

Inside `Assets/ACE`, the main areas are:

- `Art`
- `Code`
- `Prefabs`
- `Scenes`

That split is a good summary of the project:
- **Art** = media and presentation assets
- **Code** = the simulator logic
- **Prefabs** = reusable aircraft, threat, and weapon objects
- **Scenes** = mission contexts

## What this version appears to support

From the code and asset structure, this build supports a fairly ambitious simulator feature set:

- aircraft control and rigidbody-based flight behavior
- engine and throttle behavior
- landing gear / wheels
- flaps, elevators, air brakes, and other surfaces
- keyboard and HOTAS-style input paths
- a flight-system data export path
- a status export path
- radar
- radar warning receiver
- targeting pod / sensor slewing
- terrain warning
- countermeasures
- weapons control
- stores management
- enemy radar and SAM systems
- air-to-air and air-to-ground mission scenes

## How to read this version

Recommended order:

1. [`Assets/ACE/Code/README.md`](Assets/ACE/Code/README.md)
2. [`Assets/ACE/Code/Scripts/README.md`](Assets/ACE/Code/Scripts/README.md)
3. [`Assets/ACE/Art/README.md`](Assets/ACE/Art/README.md)
4. [`Assets/ACE/Prefabs/README.md`](Assets/ACE/Prefabs/README.md)

## Good mental model

Treat this folder as the point where Airborne Renegade starts behaving like a simulator stack made of cooperating modules:

- the airplane flies
- the pilot interacts through input systems
- sensors build awareness
- combat systems act on that awareness
- enemy systems create response and pressure
- assets and scenes turn the code into missions

That is the core value of this version.
