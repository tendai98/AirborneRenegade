# Status system manager

File:
- `StatusManager.cs`

## What this subsystem does

This script packages a cockpit / system status string and transmits it over UDP to an external computer.

## What it includes

The status packet contains:

- current fuel and max fuel
- current EPU power and max EPU power
- current RPM and max RPM
- rudder yaw value
- elevator angle
- left and right trailing-edge flap angles
- EPU running state

## Why it exists

The aircraft has multiple support systems and likely external displays. Those displays should not need to inspect Unity objects directly.

This script turns aircraft subsystem state into one simple exported status message.

## Why this is useful

It creates a clean cockpit-facing contract:
- engine reports engine state
- control surfaces report their angles
- `StatusManager` turns that into a single text packet

That is exactly the kind of simple integration layer a prototype simulator needs.
