# TGTP / Targeting pod

Files:
- `TargetingPodController.cs`
- `DataBridge.cs`

## What this subsystem does

This folder implements an electro-optical targeting pod concept with two halves:

- **controller logic** for slewing the sensor head and toggling the pod
- **data bridge logic** for capturing the camera image and sending it to another computer

## TargetingPodController.cs

### What it does
- toggles whether the pod is enabled
- reads sidestick slew-related inputs from the HOTAS state
- rotates the sensor head up/down/left/right
- recenters the pod when commanded
- controls slew speed through a mapped analog value

### Why it is separate
The pod head is a spatial / mechanical problem:
- where is the sensor looking?
- how fast is it moving?
- is the pod active?

That is different from the networking problem of sending imagery elsewhere.

## DataBridge.cs

### What it does
- captures the pod camera into a `RenderTexture`
- copies it into a `Texture2D`
- encodes the image as PNG
- chunks the byte stream into fixed-size transmissions
- sends rotation metadata
- sends an end-of-transmission marker

### Network behavior
The bridge sends data to:
- `127.0.0.1:1111`

That suggests the pod display / computer may be a separate local application.

### Why the transfer is chunked
Images are larger than a single small packet, so the project slices the data into fixed-size pieces and sends them sequentially.

That is a practical, low-level prototype solution.

## Why this subsystem is interesting

This is one of the clearest signs that Airborne Renegade is a system project, not just a flying scene.

The pod is treated as:
- a sensor with physical movement
- a camera with imagery
- a data source for another computer

## Honest note

The protocol is simple and custom:
- PNG bytes
- a rotation string
- a fixed end flag

That is absolutely prototype code, but it is also very understandable, which makes it perfect README material.
