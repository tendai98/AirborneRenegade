# HOTAS system code

Folders:
- `SIDESTICKCONTROLLER`
- `THROTTLE_CONTROLLER`

Each folder contains a single Arduino-style firmware sketch:

- `SIDESTICKCONTROLLER/SIDESTICKCONTROLLER.ino`
- `THROTTLE_CONTROLLER/THROTTLE_CONTROLLER.ino`

## What this code is doing

The firmware side of the project is split into two devices.

## 1. Sidestick controller

### What it reads
The sidestick firmware reads:
- stick X and Y analog positions
- stick switch
- radar, TGP, AGM, AAM, and radar-mode buttons
- weapon release / trigger button
- TGP slew-rate analog input
- four slew direction inputs

### What it outputs
It prints a colon-delimited serial packet bracketed by:
- `RCP-SOD`
- `RCP-EOD`

### Why it is built this way
The sidestick needs to carry more than just pitch/roll. It is also acting like a small avionics command controller for:
- radar mode
- TGP enable
- weapon release
- sensor slew
- capture / trigger input

That is why the packet includes many digital states in addition to the main analog stick axes.

## 2. Throttle controller

### What it reads
The throttle firmware reads:
- throttle analog position
- RWR power
- engine start
- EPU power
- main power
- CMDS / target-management / DMS buttons
- master arm
- parking brake
- landing gear

### What it exposes
It runs a Wi-Fi access point and serves the control state over HTTP at:
- `/inputs`

### Why it is built this way
The throttle module groups together the cockpit panel and system-management style controls. Serving a simple colon-delimited string over HTTP makes it easy for Unity to poll without needing a custom embedded network stack.

## Why the hardware is split

The separation makes architectural sense:

- **sidestick module** -> high-rate control + trigger / slew inputs
- **throttle module** -> throttle and panel switch state

That split is mirrored exactly in `HOTAS.cs` on the Unity side.

## Why this folder matters

Airborne Renegade is not only a Unity combat sim prototype. It is also a custom cockpit interface project. These firmware sketches are what make that statement true.
