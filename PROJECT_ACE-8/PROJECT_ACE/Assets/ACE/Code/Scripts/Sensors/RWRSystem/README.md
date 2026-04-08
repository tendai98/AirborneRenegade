# RWR (Radar Warning Receiver)

File:
- `RWR.cs`

## What this subsystem does

The RWR script detects hostile radar states and turns them into:

- cockpit warning tones
- directional threat information
- network packets for an external system

## The core idea

The aircraft enters trigger zones representing hostile emitters or hostile radar states. The script interprets those trigger tags and decides what kind of warning the pilot should get.

## Trigger tag model

The script expects tags whose suffix indicates threat state, such as:

- `SEARCH-MODE`
- `RADAR-LOCK`
- `FIRE-CONTROL`

That lets a hostile radar site escalate from generic detection to lock to launch-like warning.

## What the script does

### On contact
When a hostile search-mode trigger is entered:
- a contact tone is played
- a bearing is computed
- an `RWR,<tag>,<angle>` string is prepared

### During lock / fire-control
When the threat state indicates lock or fire-control:
- the warning tone changes
- looping emergency tones are enabled
- updated bearing data continues to be produced

### Output
A background thread sends the latest RWR packet over UDP.

## Why the bearing function exists

The script computes a 2D bearing from aircraft position to the hostile emitter so an external display can show where the threat is relative to the aircraft.

That is a big part of what makes it an RWR rather than just a warning sound player.

## Why this design works for the project

This is a good prototype compromise:
- hostile radar state is encoded by scene objects and tags
- the aircraft reacts immediately
- external displays can still receive directional data

It avoids building a full RF simulation while still capturing the pilot-facing behavior.
