# HOTAS System Code

This folder contains the hardware-side controller code for Airborne Renegade.

## What this folder is for

The Unity simulator is not only driven by keyboard input. This project also includes a custom side-stick / HOTAS-style input device. The firmware in this folder reads analog and digital controls, stabilizes noisy values, and packages the state into a framed serial message that the rest of the project can consume.

If you want to understand how the simulator crosses over into real hardware, this is the place to start.

## Main file

- `SIDESTICKCONTROLLER/SIDESTICKCONTROLLER.ino`

## What the firmware reads

The side-stick controller handles a mix of:

- analog stick axes
- analog slew / sensor controls
- buttons
- mode toggles
- radar / TGP related switches

The code uses averaging to smooth the primary stick values before they are transmitted.

## Output format

The firmware builds a colon-delimited payload that starts with a header and ends with a footer:

- start marker: `RCP-SOD`
- end marker: `RCP-EOD`

Between those markers, the controller publishes the live control state.

That gives the rest of the simulator a simple message format that is easy to parse and easy to inspect during debugging.

## Why this matters

This code is important because it shows that Airborne Renegade was not just a Unity scene with keyboard bindings. It was being treated more like a simulator platform with dedicated control hardware.

The HOTAS path also explains why the Unity code contains separate input abstractions instead of hard-coding everything directly into the aircraft script.

## Read together with

To see how this hardware is consumed inside the simulator, read these next:

- [`../PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/README.md`](../PROJECT_ACE-8/PROJECT_ACE/Assets/ACE/Code/Scripts/README.md)
- Look specifically for:
  - `HOTAS`
  - `BaseAirplaneInput`
  - `FlightSystem`

## Suggested future cleanup

If this repo is ever refactored, a good documentation improvement would be:

- a clear pin map table
- a payload field reference
- a diagram showing firmware -> transport -> Unity parser -> aircraft systems

Even without that cleanup, this folder is already valuable because it captures the hardware interface concept clearly.
