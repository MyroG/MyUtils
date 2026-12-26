---
layout: default
title: Delayed events
nav_order: 3
parent: Examples
---

# Delay a custom event

On **MyEventSender**, set **Scope → Local** and choose **Delay → No Delay**, **Seconds** or **Frames**. The amount field appears for Seconds and Frames. Each trigger schedules a separate event on each target. Fractional frames round up. Zero sends immediately, so use at least **1** frame to defer an event.

[All examples]({% link examples.md %}) · [Script reference]({% link components.md %})
