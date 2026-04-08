# Sensors overview

The sensor stack is split into three different ideas:

- [Radar](Radar/README.md) — find and lock threats
- [RWR](RWRSystem/README.md) — detect hostile emitters and warning states
- [TGTP](TGTP/README.md) — control and stream the electro-optical targeting pod

## Why these are separate

These are not the same problem.

### Radar
The aircraft actively scans with its own sensor and classifies contacts.

### RWR
The aircraft reacts to external emitters and reports the threat direction / warning tone state.

### Targeting pod
The aircraft points an EO sensor head and exports imagery to another computer.

Keeping these apart is the right choice because each subsystem has different:
- input paths
- outputs
- update timing
- UI / display consumers
