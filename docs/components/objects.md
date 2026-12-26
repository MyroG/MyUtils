---
layout: default
title: Objects and materials
parent: Script reference
nav_order: 1
---

# Objects and materials

[MyGameObjectToggle](#mygameobjecttoggle) · [MyGameObjectSwitcher](#mygameobjectswitcher) · [MyMaterialToggle](#mymaterialtoggle) · [MyLTCGIToggle](#myltcgitoggle) · [MyPlatformToggle](#myplatformtoggle)

## [MyGameObjectToggle](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyGameObjectToggle.cs)

Activates or deactivates a group of GameObjects together. For example, a single button can switch a mirror and its indicator light on and off.

- **Game Objects** — Assign every GameObject that should follow the same state. Turning a parent off also disables its children. Keep the button outside that hierarchy so you can turn it back on.

[Set up a mirror toggle]({% link quickstart.md %})

## [MyGameObjectSwitcher](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyGameObjectSwitcher.cs)

Switches between two versions of an object, such as a low-detail model and a high-detail model.

- **Game Object 1** — Active when the switch is off.
- **Game Object 2** — Active when the switch is on.

Use two separate objects. If one is a child of the other, disabling the parent also hides the child.

## [MyMaterialToggle](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyMaterialToggle.cs)

Swaps the material in one slot of a mesh. The other slots stay unchanged.

- **Renderer** — The Mesh Renderer whose material you want to change.
- **Material Index** — The slot under **Materials**. Use `0` for the first slot, `1` for the second, and so on. If the slot doesn't exist, nothing changes.
- **Material Off** — The material to use when off, such as an unlit lamp shade.
- **Material On** — The material to use when on, such as an emissive version of the same shade.

## [MyLTCGIToggle](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyLTCGIToggle.cs)

Turns LTCGI lighting on or off using the shared [event settings]({% link event-settings.md %}). The lighting controls require the `LTCGI` scripting define.

- **LTCGI Controller Instance** — Assign the scene's `LTCGI_UdonAdapter`. Without it, changing the toggle has no effect.

To start with LTCGI off, give it time to initialize. On the toggle, enable **On By Default** and use **Scope → Local**. On a separate GameObject, add **MyEventSender** with **Execute On → Player Joined**, **Scope → Local** and **Event Name → SetOff**. Target the GameObject holding **MyLTCGIToggle**. This leaves the toggle available for later interactions.

## [MyPlatformToggle](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyPlatformToggle.cs)

Filters its own GameObject when enabled. Start with the object active. It stays active only if the local player matches both filters.

- **Is VR** — Choose **Yes** for VR or **No** for desktop and other non-VR modes. **Doesnt Matter** accepts either.
- **Platform** — **Mobile** matches Android builds. **PC** matches every build compiled without the Android flag. **Doesnt Matter** skips this check.

For standalone Android VR, choose **Yes** and **Mobile** together. To show a controller hint to everyone in VR, choose **Yes** and leave the platform unrestricted.
