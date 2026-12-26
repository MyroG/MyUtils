---
layout: default
title: Animation
parent: Script reference
nav_order: 2
---

# Animation

[MyAnimatorParameter](#myanimatorparameter) · [MyAnimatorTrigger](#myanimatortrigger)

## [MyAnimatorParameter](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyAnimatorParameter.cs)

Sets an Animator parameter to one of two values. For example, drive a fan's speed with a **Float** set to `0` when off and `1.5` when on.

- **Animator Reference** — The Animator that controls the animation.
- **Parameter Name** — Copy the name exactly from the Animator Controller's **Parameters** tab.
- **Parameter Type** — Match the parameter's type. **Bool** uses the component's on/off state directly. **Integer** drops the fractional part of each value. **Float** keeps it.
- **Off Value** and **On Value** — The values to write in each state. These fields appear for **Integer** and **Float**.

### Public API

Call these methods from UdonSharp or enter the name without parentheses in **MyEventSender → Event Name**. `SetOn()`, `SetOff()` and `Toggle()` respect **Scope** and bypass **Operation**.

- `SetOn()` — Writes `true` for a Bool or **On Value** for a numeric parameter.
- `SetOff()` — Writes `false` for a Bool or **Off Value** for a numeric parameter.
- `Toggle()` — Switches between the two configured values.

## [MyAnimatorTrigger](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyAnimatorTrigger.cs)

Fires an Animator trigger each time the event runs. Use **Scope → Local**.

- **Animator Reference** — The Animator that should receive the trigger.
- **Parameter Name** — The exact name of a **Trigger** parameter, such as `RingBell`. The Animator Controller determines which transition it fires.

### Public API

- `Trigger()` — Fires the named trigger on the assigned Animator.

From **MyEventSender**, target the GameObject holding **MyAnimatorTrigger** and set **Event Name** to `Trigger`. Use **Scope → Local** on the receiver.
