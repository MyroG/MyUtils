---
layout: default
title: Player
parent: Script reference
nav_order: 5
---

# Player

[MyPlayerTeleporter](#myplayerteleporter) · [MyLocalPlayerTeleporter](#mylocalplayerteleporter) · [MyPlayerLauncher](#myplayerlauncher) · [MyAvatarScaleEnforcer](#myavatarscaleenforcer)

## [MyPlayerTeleporter](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyPlayerTeleporter.cs)

Choose **Local** for a personal teleport or **Instance Wide** to bring everyone currently in the instance to the destination.

- **Teleport Location** — Place this Transform where the player should arrive and rotate it to set their facing direction. Keep it clear of any return trigger.

### Public API

- `Trigger()` — Moves the local player to **Teleport Location** and applies its rotation.

From **MyEventSender**, target the GameObject holding **MyPlayerTeleporter** and set **Event Name** to `Trigger`.

## [MyLocalPlayerTeleporter](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyLocalPlayerTeleporter.cs)

Teleports the local player and optionally calls a custom event afterwards. With **Instance Wide**, each client teleports its own player and runs the optional follow-up event.

- **Teleport Location** — The Transform that supplies the landing position and facing direction.
- **Keep Momentum** — Uncheck to set velocity to zero after teleporting. When checked, the script leaves velocity alone.
- **Behaviour** — Optional UdonSharp behaviour to notify after teleporting.
- **Event String** — The exact custom event name to send to that behaviour, without parentheses.

### Public API

- `Trigger()` — Teleports the player, applies **Keep Momentum** and sends the optional event to **Behaviour**.

From **MyEventSender**, target the GameObject holding **MyLocalPlayerTeleporter** and set **Event Name** to `Trigger`.

## [MyPlayerLauncher](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyPlayerLauncher.cs)

Launches the player who activates it with **Local**, or everyone currently in the instance with **Instance Wide**.

- **Velocity** — The launch vector in world space. For example, `(0, 8, 0)` launches the player straight up.
- **Replace Velocity** — Check this for a consistent launch regardless of approach speed. Leave it unchecked to add the launch vector to the player's current movement. An upward boost then preserves their horizontal momentum.

### Public API

- `Trigger()` — Launches the local player using **Velocity** and **Replace Velocity**.

From **MyEventSender**, target the GameObject holding **MyPlayerLauncher** and set **Event Name** to `Trigger`.

## [MyAvatarScaleEnforcer](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyAvatarScaleEnforcer.cs)

Sets the local player's eye height and disables manual avatar scaling while active. It reapplies the height after an avatar change. Disabling the component allows manual scaling again.

- **Scale In Meters** — Target eye height in metres. For example, `1.5` puts the eyes at 1.5 metres.
- **Revert To Original Scale When Disabled** — Restores the eye height recorded before enforcement for the current avatar. Leave unchecked to keep the imposed height after disabling.
