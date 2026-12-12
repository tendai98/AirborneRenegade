#!/bin/bash
# Run the whole Airborne Renegade stack on one Linux machine, no cockpit hardware.
# usage: run-bench.sh /path/to/AIRBORNE_RENEGADE_LINUX /path/to/FLCS_LINUX
set -e; cd "$(dirname "$0")"
GAME=${1:?game build dir}; FLCS=${2:?FLCS build dir}
[ -f shim.so ] || gcc -shared -fPIC -O2 -o shim.so shim.c -ldl
python3 vhotas.py & python3 tpod_pil.py &
LD_PRELOAD=$PWD/shim.so "$FLCS/FLCS.x86_64" -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 &
sleep 5
LD_PRELOAD=$PWD/shim.so "$GAME/ARL.x86_64" -screen-fullscreen 1
kill %1 %2 %3 2>/dev/null
