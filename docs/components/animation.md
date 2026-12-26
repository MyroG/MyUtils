---
layout: default
title: Animation
parent: Script reference
nav_order: 2
---

# Animation

[MyAnimatorParameter](#myanimatorparameter) · [MyAnimatorTrigger](#myanimatortrigger)

## [MyAnimatorParameter](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyAnimatorParameter.cs)

Sets an Animator parameter to one of two values. For example, drive a fan's speed with a **Float** set to `0` when off and `1.5` when on.

- **Animator Reference** — The Animator that controls the animation.
- **Parameter Name** — Copy the name exactly from the Animator Controller's **Parameters** tab.
- **Parameter Type** — Match the parameter's type. **Bool** uses the component's on/off state directly. **Integer** drops the fractional part of each value. **Float** keeps it.
- **Off Value** and **On Value** — The values to write in each state. These fields appear for **Integer** and **Float**.

## [MyAnimatorTrigger](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyAnimatorTrigger.cs)

Fires an Animator trigger each time the event runs. Use **Scope → Local**.

- **Animator Reference** — The Animator that should receive the trigger.
- **Parameter Name** — The exact name of a **Trigger** parameter, such as `RingBell`. The Animator Controller determines which transition it fires.
