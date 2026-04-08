# Assets / ACE / Art

This folder contains the main presentation assets that support the simulator experience.

## Main areas

- `Audio`
- `Images`
- `Materials`
- `Objects`

## Audio

The audio files strongly suggest a cockpit / combat-warning oriented soundscape. The asset names point to systems such as:
- engine audio
- explosion audio
- 20 mm gun audio
- missile launch and missile lock warnings
- radar lock warnings
- contact and special-contact callouts
- altitude and pull-up warnings
- EPU startup audio

This matters because the codebase includes the matching logic for warnings, engine state, and combat-state feedback.

## Images

The images folder includes UI / thematic / display-style assets, with names that suggest:
- HUD / display imagery
- thematic branding
- targeting / sensor display imagery
- combat mode selection graphics

This supports the idea that the simulator is trying to build a cockpit-like feel rather than only a world-space aircraft scene.

## Materials

The materials are organized by system themes such as:
- engine
- environment
- missiles
- sensors
- S300
- other support content

That structure mirrors the code architecture. It is another sign that the project is organized around subsystems rather than generic art piles.

## Objects

This folder includes object-side art content, including airplane-related assets.

## Why this folder matters

The Art folder is important because it shows that the code was not developed in isolation. The simulator had matching presentation layers for:
- cockpit feedback
- combat-state audio
- weapon behavior
- aircraft and threat visuals
- mission atmosphere
