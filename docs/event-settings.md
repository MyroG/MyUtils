---
layout: default
title: Event settings
nav_order: 3
---

# Event settings

**Execute On** selects the event. **Scope** determines who sees the result. **Operation** determines how a stateful component responds.

## Execute On

| Event | When it fires |
| --- | --- |
| Interact | The local player interacts with the GameObject. Requires a 3D Collider on the same GameObject. |
| Trigger Enter / Trigger Exit | The local player enters or exits a trigger zone. Enable **Is Trigger** on a 3D Collider on the same GameObject as the behaviour. |
| Trigger Enter Exit | Enter sends **On**, exit sends **Off**. |
| On Station Entered | The local player sits in or enters the station. |
| On Station Exited | The local player leaves the station. |
| On Station Entered Exited | Entering sends **On** and leaving sends **Off**. |
| Start | Once when the behaviour starts. |
| On Enable / On Disable | The behaviour is enabled or disabled. |
| On Enable Disable | Enable sends **On**, disable sends **Off**. |
| Player Joined | Fires only when the local player joins the instance. |
| Player Respawn / Avatar Changed | The local player respawns or changes avatar. |
| On Became Visible / On Became Invisible | The Renderer becomes visible or invisible. |
| On Became Visible Invisible | Visible sends **On**, invisible sends **Off**. |
| None | No automatic event. Useful for receiving a custom event named `Trigger` or subscribing to a persistence key. |

**Visibility events require a Renderer on the same GameObject as the Udon behaviour.** If the mesh is on a child, put the script on that child. A Renderer on a target in the **Game Objects** list won't trigger these events.

**Station events require a VRCStation on the same GameObject as the MyUtils component.** A station on a parent or child won't trigger these events. Only the player using the station fires them.

In **MyUtils Playground**, try **33 · Station** in the **Player events** row. Sit on the stool to light the lamp, then leave to turn it off. To reproduce it, add **MyGameObjectToggle** to a working station, assign the lamp under **Game Objects** and leave **On By Default** unchecked. Choose **On Station Entered Exited**, **Scope → Local** and **Operation → Follow Event**. Other players won't see your lamp change.

## Scope

Stateful components such as **MyGameObjectToggle** remember an on/off state. One-shot actions such as **MyAnimatorTrigger** run once each time they receive an event.

| Scope | Stateful components | One-shot actions |
| --- | --- | --- |
| **Local** | Changes the state on your client. | Runs on your client. |
| **Instance Wide** | Syncs the current state, including for players who join later. | Runs on all current clients. Players who join later won't replay the event. |
| **Player Persistence** | Saves each player's preference across visits. Components sharing a **Persistence Key** follow the same saved value. | Unavailable. |

For example, use **Instance Wide** on a door toggle if everyone should see the door open. A one-shot sound can play for everyone present when the door opens without playing again for someone who joins later.

With a shared toggle, the last state change wins. If two players enter a trigger zone and one leaves, the exit event can disable the target for both. Test shared toggles with multiple clients.

## Operation

Components with an on/off state expose **Operation** and **On By Default**. The initial state applies even when **Execute On** is **None** in Local scope.

| Operation | Behaviour |
| --- | --- |
| Toggle | Flips the current state on each event. |
| Set On / Set Off | Forces the same state every time. |
| Follow Event | Uses the incoming state. For **Trigger Enter Exit**, the target is active inside the zone. |
| Follow Event (Inverted) | Reverses the incoming state. The target is active outside the zone. |

For **Trigger Enter Exit**, **On Enable Disable**, **On Station Entered Exited** and **On Became Visible Invisible**, the Inspector offers both **Follow Event** options in place of **Toggle**. A standalone **Trigger Enter** or **Trigger Exit** still offers **Toggle**. **Set On** and **Set Off** are available for all events.

See [Tips]({% link tips.md %}) for synchronization settings and prefab initialization.
