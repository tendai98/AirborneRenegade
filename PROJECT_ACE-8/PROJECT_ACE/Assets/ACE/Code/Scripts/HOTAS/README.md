# HOTAS integration

File:
- `HOTAS.cs`

Related external firmware:
- [`HOTAS_SYSTEM_CODE`](../../../../../../../../HOTAS_SYSTEM_CODE/README.md)

## What this subsystem does

`HOTAS.cs` is the Unity-side bridge to the physical control hardware.

It gathers two different control sources:

- throttle / button state over HTTP
- sidestick state over UDP

It then exposes the parsed results as arrays that the rest of the simulator reads.

## How it works

### Throttle module
The script polls:

- `http://192.168.4.1/inputs`

The response is split into `hotasStateInformationParameters`.

### Sidestick module
A background thread sends a trigger packet to:

- `192.168.1.1:1400`

It then waits for a UDP response, converts it to text, and splits it into `sideStickControlParameters`.

## Why it is done this way

The hardware appears to be split into two independent devices with different communication styles:

- an AP-hosted throttle/button module returning text over HTTP
- a sidestick module acting more like a raw UDP sensor feed

`HOTAS.cs` hides that difference from the rest of Unity.

## Why background threads are used

The script polls both devices continuously in their own loops.

That prevents hardware I/O from blocking the main Unity frame loop and gives the rest of the simulator near-real-time access to the latest control state.

## What the rest of the project expects

Other scripts assume that:

- `hotasStateInformationParameters` contains throttle and panel switch state
- `sideStickControlParameters` contains stick position, stick modes, trigger state, and sensor slew button state

This is why many other scripts index directly into those arrays.

## Tradeoffs of the current design

### Good
- simple
- works with lightweight embedded firmware
- easy to debug as text
- no extra protocol library required

### Risky
- meaning is positional rather than typed
- a shifted parameter order can break many scripts
- there is very little defensive parsing beyond try/catch blocks

## Why this file matters

Without this script, the project is just a keyboard-controlled sim prototype. With it, the repo becomes a distributed cockpit system.
