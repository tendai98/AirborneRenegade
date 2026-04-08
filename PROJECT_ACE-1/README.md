# PROJECT_ACE-1

This folder reads like the earliest clear Unity baseline in the repository.

## What stands out here

The project structure is relatively compact and centered around a custom `ACE` package:

- `Assets/ACE/Art`
- `Assets/ACE/Code`
- `Assets/ACE/Prefabs`
- `Assets/ACE/Resources`
- `Assets/ACE/Scenes`

Inside `Assets/ACE/Code`, the structure is still small:

- `Controller`
- `Editor`
- `Scripts`

And inside `Controller`, the important files already exist:

- `AirplaneController.cs`
- `BaseRigidbodyController.cs`

This tells you that the project had already established a custom flight object / rigidbody control pattern early on.

## Why this version matters

This version is useful as a baseline because it appears to capture the project before the subsystem count exploded. You can read it as the stage where the aircraft itself was the main focus:

- rigidbody control
- airplane controller logic
- input scaffolding
- basic scene / prefab / art organization

## How to use this folder

Use this version if you want to understand the original simulator core before later avionics, weapons, and external-system integrations made the project denser.

## Best follow-up

After this folder, jump to:

- [`../PROJECT_ACE-5/ACE_FLCS/README.md`](../PROJECT_ACE-5/ACE_FLCS/README.md)
- [`../PROJECT_ACE-8/PROJECT_ACE/README.md`](../PROJECT_ACE-8/PROJECT_ACE/README.md)

That gives you the shortest path from early baseline -> FLCS-focused growth -> integrated system.
