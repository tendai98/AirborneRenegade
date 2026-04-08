# FlightSystem

File:
- `FlightSystem.cs`

## What this subsystem does

This script packages flight state and exports it to external systems over the network.

It sends:

- a richer flight-control string to one external computer
- a compact flight-status string to another device

## What data it exports

The main `FLCS` message includes:

- altitude
- airspeed
- pitch
- roll
- yaw
- whether sidestick sensor-slew mode is active
- trim mode
- targeting pod slew increment

It also produces a simpler CSV-style status packet for another output path.

## Why this exists

Airborne Renegade is not just a single-screen Unity project. It is trying to behave like a multi-display / multi-computer simulator stack.

That means aircraft state has to leave the Unity runtime and feed:
- flight computers
- HUD computers
- dashboards or external display logic

## How it works

- `Update()` builds the current strings when fresh data is needed
- a background thread sends the packets over UDP
- one destination is `192.168.1.1:7777`
- another is `192.168.4.4:9000`

## Why threading is used

Networking happens often enough that the author chose to keep transmission out of the main frame loop.

## Why this script matters

This file shows that the project is not just about aircraft control. It is also about distributing aircraft state across external display and support systems.
