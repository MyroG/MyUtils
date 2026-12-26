---
layout: default
title: Object movement and respawning
parent: Script reference
nav_order: 6
---

# Object movement and respawning

[MyGameObjectTeleporter](#mygameobjectteleporter) · [MyGameObjectRespawner](#mygameobjectrespawner)

## [MyGameObjectTeleporter](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyGameObjectTeleporter.cs)

Moves a GameObject to a destination in world space.

- **Teleport Location** — A Transform that provides the destination position and rotation.
- **Game Object To Teleport** — The object to move. Its scale stays unchanged.

### Public API

- `Trigger()` — Moves **Game Object To Teleport** to the position and rotation of **Teleport Location**.

From **MyEventSender**, target the GameObject holding **MyGameObjectTeleporter** and set **Event Name** to `Trigger`.

## [MyGameObjectRespawner](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyGameObjectRespawner.cs)

Returns objects to the local positions and rotations they had when the component initialized. If a parent has moved, its children return to their original offsets from that parent.

- **All Game Objects** — Assign ordinary GameObjects here.
- **Synced Objects** — Assign the **VRC Object Sync** components of networked objects here. The local player takes ownership if needed before moving them.

### Public API

- `Trigger()` — Returns the assigned objects to their saved starting positions and rotations.

From **MyEventSender**, target the GameObject holding **MyGameObjectRespawner** and set **Event Name** to `Trigger`.
