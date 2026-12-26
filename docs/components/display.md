---
layout: default
title: UI and display
parent: Script reference
nav_order: 7
---

# UI and display

[MyHUD](#myhud) · [MyBillboard](#mybillboard)

## [MyHUD](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyHUD.cs)

Keeps its GameObject centred in front of the local screen camera. Add it to the root of a world-space message and put the text on a child. Adjust the child to move the text lower in the player's view.

- **Distance** — How far in front of the camera to place the root, in metres. The default is `0.5`.

## [MyBillboard](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/Object%20placement/MyBillboard.cs)

Keeps a label at its world position, turns it towards the local player's head and scales it with viewing distance.

- **Scale Origin** — Multiplier applied to the clamped distance. Start with a positive value so the label stays visible.
- **Min Scale** and **Max Scale** — Lower and upper limits on the distance used for scaling. With limits of `2` and `10` and a multiplier of `0.1`, the resulting uniform scale ranges from `0.2` to `1`.
- **Is Global Scale** — Check to apply the calculated scale in world space. Leave unchecked to apply it relative to the parent.
