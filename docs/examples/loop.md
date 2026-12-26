---
layout: default
title: Repeating events
nav_order: 5
parent: Examples
---

# Repeat a custom event

Add **MyLoop** to a separate GameObject. To make a lamp blink, set **Unit → Seconds**, **Interval → 0.5** and **Event Name → Toggle**. Under **Targets**, assign the GameObject holding the lamp's **MyGameObjectToggle**. Keep the loop and the toggle controller separate from the lamp they turn off.

The first event fires after one interval. **Frames** rounds up to at least one frame. Each tick sends the event to every Udon behaviour on each target. Disable the loop's GameObject or a parent to stop it. If you re-enable it before the next tick, it resumes on that tick without starting a second loop.

**MyLoop** uses **Synchronization Method → None**. Each receiver still follows its own scope.

[All examples]({% link examples.md %}) · [Script reference]({% link components.md %})
