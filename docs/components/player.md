---
layout: default
title: Player
parent: Script reference
nav_order: 5
---

# Player

[MyPlayerTeleporter](#myplayerteleporter) · [MyLocalPlayerTeleporter](#mylocalplayerteleporter) · [MyPlayerLauncher](#myplayerlauncher) · [MyAvatarScaleEnforcer](#myavatarscaleenforcer)

## [MyPlayerTeleporter](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyPlayerTeleporter.cs)

Teleports the local player. Use **Scope → Local**.

- **Teleport Location** — Place this Transform where the player should arrive and rotate it to set their facing direction. Keep it clear of any return trigger.

### Public API

- `Trigger()` — Moves the local player to **Teleport Location** and applies its rotation.

From **MyEventSender**, target the GameObject holding **MyPlayerTeleporter** and set **Event Name** to `Trigger`. Use **Scope → Local** on the receiver.

## [MyLocalPlayerTeleporter](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyLocalPlayerTeleporter.cs)

Teleports the local player and optionally calls a custom event afterwards. Use **Scope → Local** for personal travel.

- **Teleport Location** — The Transform that supplies the landing position and facing direction.
- **Keep Momentum** — Uncheck to set velocity to zero after teleporting. When checked, the script leaves velocity alone.
- **Behaviour** — Optional UdonSharp behaviour to notify after teleporting.
- **Event String** — The exact custom event name to send to that behaviour, without parentheses.

**Watch for an immediate teleport.** Both on and off perform the teleport. Applying the initial local state can move the player as soon as the component initializes, even with **On By Default** unchecked. For a doorway that only fires on entry, use [MyPlayerTeleporter](#myplayerteleporter).

### Public API

Call these methods from UdonSharp or enter the name without parentheses in **MyEventSender → Event Name**. `SetOn()`, `SetOff()` and `Toggle()` respect **Scope** and bypass **Operation**.

- `SetOn()` — Sets the state to on and teleports the local player.
- `SetOff()` — Sets the state to off and also teleports the local player.
- `Toggle()` — Flips the state and teleports to the same destination.

## [MyPlayerLauncher](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyPlayerLauncher.cs)

Changes the local player's velocity. Use **Scope → Local**.

- **Velocity** — The launch vector in world space. For example, `(0, 8, 0)` launches the player straight up.
- **Replace Velocity** — Check this for a consistent launch regardless of approach speed. Leave it unchecked to add the launch vector to the player's current movement. An upward boost then preserves their horizontal momentum.

### Public API

- `Trigger()` — Launches the local player using **Velocity** and **Replace Velocity**.

From **MyEventSender**, target the GameObject holding **MyPlayerLauncher** and set **Event Name** to `Trigger`. Use **Scope → Local** on the receiver.

## [MyAvatarScaleEnforcer](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyAvatarScaleEnforcer.cs)

Sets the local player's eye height and disables manual avatar scaling while active. It reapplies the height after an avatar change. Disabling the component allows manual scaling again.

- **Scale In Meters** — Target eye height in metres. For example, `1.5` puts the eyes at 1.5 metres.
- **Revert To Original Scale When Disabled** — Restores the eye height recorded before enforcement for the current avatar. Leave unchecked to keep the imposed height after disabling.
