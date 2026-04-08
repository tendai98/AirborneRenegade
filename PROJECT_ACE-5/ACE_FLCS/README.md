# PROJECT_ACE-5 / ACE_FLCS

This folder marks a useful transition point in the repository.

## Why this version matters

Earlier versions are strongly centered around the `ACE` package. Here, the project layout shifts into an `ACE_FLCS` structure. That naming suggests a stronger focus on the **flight control system / flight control computer** side of the simulator.

This is important because it shows the project evolving from “a controllable airplane in Unity” into “a simulator with named subsystems.”

## Folder character

This Unity project includes more standard Unity project scaffolding, but inside `Assets` the layout becomes broader:

- `Assets`
- `Fonts`
- `Materials`
- `Scenes`
- `Scripts`

That makes this version feel like a stage where the simulator is becoming more application-like and less like a small experiment.

## How to read this version

Use this folder to inspect the point where:
- flight-control logic appears to get a more explicit identity
- the project layout becomes less minimal
- the simulator starts looking like a larger integrated application

## Relationship to later versions

This is not yet the clearest final architecture in the repo, but it helps explain the road toward the much richer subsystem structure in `PROJECT_ACE-8/PROJECT_ACE`.

## Read next

- [`../../PROJECT_ACE-6/ACE_FLCS/README.md`](../../PROJECT_ACE-6/ACE_FLCS/README.md)
- [`../../PROJECT_ACE-7/README.md`](../../PROJECT_ACE-7/README.md)
- [`../../PROJECT_ACE-8/PROJECT_ACE/README.md`](../../PROJECT_ACE-8/PROJECT_ACE/README.md)
