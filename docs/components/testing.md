---
layout: default
title: Testing and debugging
parent: Script reference
nav_order: 10
---

# Testing and debugging

## [MyLowFrameRateSimulator](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyLowFrameRateSimulator.cs)

Simulates a slow client by keeping the CPU busy each frame. Enable it only during local testing and remove it before publishing.

- **Max Framerate** — Values above `1` add roughly one second divided by this value to each frame. At `30`, that's about 33 ms of extra work per frame. Actual FPS can be lower because the rest of the world still needs time to run. Values of `1` or less disable the delay.
