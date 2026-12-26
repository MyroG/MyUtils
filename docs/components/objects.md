---
layout: default
title: Objects and materials
parent: Script reference
nav_order: 1
---

# Objects and materials

[MyGameObjectToggle](#mygameobjecttoggle) · [MyGameObjectSwitcher](#mygameobjectswitcher) · [MyMaterialToggle](#mymaterialtoggle) · [MyLTCGIToggle](#myltcgitoggle) · [MyPlatformToggle](#myplatformtoggle)

## [MyGameObjectToggle](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyGameObjectToggle.cs)

Activates or deactivates a group of GameObjects together. For example, a single button can switch a mirror and its indicator light on and off.

- **Game Objects** — Assign every GameObject that should follow the same state. Turning a parent off also disables its children. Keep the button outside that hierarchy so you can turn it back on.

[Set up a mirror toggle]({% link quickstart.md %})

### Public API

Call these methods from UdonSharp or enter the name without parentheses in **MyEventSender → Event Name**. `SetOn()`, `SetOff()` and `Toggle()` respect **Scope** and bypass **Operation**.

- `SetOn()` — Activates every assigned GameObject.
- `SetOff()` — Deactivates every assigned GameObject.
- `Toggle()` — Switches the whole group to the opposite controller state.

For a mirror that switches off when you leave a room, put **MyEventSender** on the exit zone. Choose **Trigger Exit**, target the mirror button and send `SetOff`. The mirror stays off even if you already turned it off manually.

## [MyGameObjectSwitcher](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyGameObjectSwitcher.cs)

Switches between two versions of an object, such as a low-detail model and a high-detail model.

- **Game Object 1** — Active when the switch is off.
- **Game Object 2** — Active when the switch is on.

Use two separate objects. If one is a child of the other, disabling the parent also hides the child.

### Public API

Call these methods from UdonSharp or enter the name without parentheses in **MyEventSender → Event Name**. `SetOn()`, `SetOff()` and `Toggle()` respect **Scope** and bypass **Operation**.

- `SetOn()` — Shows Game Object 2 and hides Game Object 1.
- `SetOff()` — Shows Game Object 1 and hides Game Object 2.
- `Toggle()` — Switches between the two objects.

## [MyMaterialToggle](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyMaterialToggle.cs)

Swaps the material in one slot of a mesh. The other slots stay unchanged.

- **Renderer** — The Mesh Renderer whose material you want to change.
- **Material Index** — The slot under **Materials**. Use `0` for the first slot, `1` for the second, and so on. If the slot doesn't exist, nothing changes.
- **Material Off** — The material to use when off, such as an unlit lamp shade.
- **Material On** — The material to use when on, such as an emissive version of the same shade.

### Public API

Call these methods from UdonSharp or enter the name without parentheses in **MyEventSender → Event Name**. `SetOn()`, `SetOff()` and `Toggle()` respect **Scope** and bypass **Operation**.

- `SetOn()` — Applies **Material On** to the selected slot.
- `SetOff()` — Applies **Material Off** to that slot.
- `Toggle()` — Swaps between the two configured materials.

## [MyLTCGIToggle](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyLTCGIToggle.cs)

Turns LTCGI lighting on or off using the shared [event settings]({% link event-settings.md %}). The lighting controls require the `LTCGI` scripting define.

- **LTCGI Controller Instance** — Assign the scene's `LTCGI_UdonAdapter`. Without it, changing the toggle has no effect.

To start with LTCGI off, give it time to initialize. On the toggle, enable **On By Default** and use **Scope → Local**. On a separate GameObject, add **MyEventSender** with **Execute On → Player Joined**, **Scope → Local** and **Event Name → SetOff**. Target the GameObject holding **MyLTCGIToggle**. This leaves the toggle available for later interactions.

### Public API

Call these methods from UdonSharp or enter the name without parentheses in **MyEventSender → Event Name**. `SetOn()`, `SetOff()` and `Toggle()` respect **Scope** and bypass **Operation**.

- `SetOn()` — Enables LTCGI through the assigned adapter.
- `SetOff()` — Disables LTCGI through the assigned adapter.
- `Toggle()` — Switches the lighting to the opposite controller state.

## [MyPlatformToggle](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyPlatformToggle.cs)

Filters its own GameObject when enabled. Start with the object active. It stays active only if the local player matches both filters.

- **Is VR** — Choose **Yes** for VR or **No** for desktop and other non-VR modes. **Doesnt Matter** accepts either.
- **Platform** — **Mobile** matches Android builds. **PC** matches every build compiled without the Android flag. **Doesnt Matter** skips this check.

For standalone Android VR, choose **Yes** and **Mobile** together. To show a controller hint to everyone in VR, choose **Yes** and leave the platform unrestricted.
