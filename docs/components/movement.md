---
layout: default
title: Object movement and respawning
parent: Script reference
nav_order: 6
---

# Object movement and respawning

[MyGameObjectTeleporter](#mygameobjectteleporter) · [MyGameObjectRespawner](#mygameobjectrespawner)

## [MyGameObjectTeleporter](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyGameObjectTeleporter.cs)

Moves a GameObject to a destination in world space. Use **Scope → Local**.

- **Teleport Location** — A Transform that provides the destination position and rotation.
- **Game Object To Teleport** — The object to move. Its scale stays unchanged.

### Public API

- `Trigger()` — Moves **Game Object To Teleport** to the position and rotation of **Teleport Location**.

From **MyEventSender**, target the GameObject holding **MyGameObjectTeleporter** and set **Event Name** to `Trigger`. Use **Scope → Local** on the receiver.

## [MyGameObjectRespawner](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyGameObjectRespawner.cs)

Returns objects to the local positions and rotations they had when the component initialized. If a parent has moved, its children return to their original offsets from that parent.

- **All Game Objects** — Assign ordinary GameObjects here.
- **Synced Objects** — Assign the **VRC Object Sync** components of networked objects here. The local player takes ownership if needed before moving them.

Fill every slot. Both on and off reset the objects, so the two states don't represent different destinations.

### Public API

Call these methods from UdonSharp or enter the name without parentheses in **MyEventSender → Event Name**. `SetOn()`, `SetOff()` and `Toggle()` respect **Scope** and bypass **Operation**.

- `SetOn()` — Sets the state to on and resets the objects.
- `SetOff()` — Sets the state to off and also resets the objects.
- `Toggle()` — Flips the state and resets the objects either way.
