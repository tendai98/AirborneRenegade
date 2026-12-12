# PROJECT_ACE-9 — final build

This is the last version of Airborne Renegade: the source behind the final Linux builds (game **ARL v2.0** and the **ACE_FLCS** cockpit computer, built October 2023, with code changes up to May 2024). It supersedes `PROJECT_ACE-8`.

Playable Linux builds are attached to the GitHub release **`final-build`**, not stored in git.

## What's here

| Folder | What it is |
|---|---|
| `PROJECT_ACE/` | The simulator (Unity 2020.3.6f1). Scene: `Assets/ACE/Scenes/Demo_Mission.unity` |
| `ACE_FLCS/` | The flight-control / cockpit display computer (Unity 2020.3.6f1) |
| `TARGETING-POD-SYSTEM/` | TPOD v3: receives the pod camera frames over UDP, processes them, serves them to FLCS over HTTP |
| `SIDESTICK_DATA_INTERFACE/` | Serial → UDP bridge for the sidestick microcontroller |
| `BENCH/` | Runs the whole stack on one PC without the cockpit hardware (see below) |
| `ART/` | Themes, HUD/MFD symbology, display (VFD) art, CRAM frames, mission art, SFX |

## New since PROJECT_ACE-8

New scripts: `HUD/HUDSystem`, `Sensors/SOI` (sensor of interest), `Sensors/TGTP/LaserDesignator`, `Enemy/CRAM/CRAMRadar`, and `Other/Bullet`, `Flare`, `ObjectDestruction`, `PlayerDestruction`. 23 existing scripts changed (flight controller, engine, radar, RWR, targeting pod, missiles, stores management, terrain warning and others). FLCS gained ~280 changed lines across 14 files.

## How the pieces talk

The cockpit was several machines on a LAN. Addresses are hard-coded:

| From → to | Address | Port | Data |
|---|---|---|---|
| Game → FLCS | 192.168.1.1 | 7777 UDP | flight data (`FLCS:alt:kph:pitch:roll:yaw:...`) |
| Game → FLCS | 192.168.1.1 | 5555 UDP | aircraft status |
| Game → FLCS | 192.168.1.1 | 4444 UDP | stores (SMS) |
| Game → FLCS | 127.0.0.1 | 8888 UDP | RWR |
| Game → TPOD | 127.0.0.1 | 1111 UDP | pod camera PNG frames |
| FLCS → TPOD | 192.168.1.2 | 2222 HTTP | processed pod video |
| Game, FLCS → sidestick | 192.168.1.1 | 1400 UDP | polled stick state (`:`-separated, buttons active-low) |
| Game, FLCS → throttle | 192.168.4.1 | 80 HTTP `/inputs` | throttle box state |

## Running it on one PC (`BENCH/`)

`BENCH/run-bench.sh <game build dir> <FLCS build dir>` starts everything locally:

- `shim.c`: an `LD_PRELOAD` library that redirects 192.168.1.1, 192.168.1.2 and 192.168.4.1 to 127.0.0.1 (and the throttle's port 80 to 18080), so the builds run unmodified.
- `vhotas.py`: a virtual HOTAS. It reads the keyboard while the game window has focus and serves sidestick and throttle-box values. Keys: E EPU, R engine, ↑/↓ throttle, W/S pitch, A/D roll, ←/→ rudder, Space wheel brakes, F1 gear, F2 air brakes, F3 master arm, F4 CMDS, F5 pod, F6 A-A/A-G, F8 NWS, Enter gun.
- `tpod_pil.py`: TPOD v3 with Pillow instead of OpenCV (same ports and protocol).

The released game build takes its flight input from the HOTAS (keyboard input was disabled when it was compiled), so it needs `vhotas.py` or the real hardware.

## Known issues

- **Unrequested yaw when banked.** `AirplaneCharacteristics.HandleBanking()` uses `Vector3.Angle`, which has no sign, so any bank adds yaw torque in the same direction. Fix: use a signed angle, e.g. `Vector3.SignedAngle(flatRight, transform.right, transform.forward)`.
- **Flight dynamics never switch off after takeoff.** `AirplaneController` only disables them below takeoff speed when `nwsModeDisabled` is true, and nothing sets it, so the banking torque keeps acting while taxiing.

## Not included

Asset Store packages (TerrainSampleAssets, Conifers, Terrain, UnityTechnologies): re-import them to open the project. Unity's `Library`/`Logs`/`UserSettings` folders are regenerated on open.
