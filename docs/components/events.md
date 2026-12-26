---
layout: default
title: Events and logic
parent: Script reference
nav_order: 9
---

# Events and logic

[MyEventSender](#myeventsender) · [MyRandomEventSender](#myrandomeventsender) · [MyLoop](#myloop) · [MyLogicGate](#mylogicgate)

## [MyEventSender](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyEventSender.cs)

Sends a custom event to every assigned GameObject.

> **Keep randomized events local.** When **Randomize** is enabled, set **Scope → Local**. With **Instance Wide**, each client rolls independently, so the same interaction can fire the event for some players and skip it for others.

- **Targets** — Assign the GameObjects holding the receiving Udon behaviours. Each behaviour on each target receives the event.
- **Event Name** — The exact method name without parentheses. The default is `Trigger`. Use `SetOff`, for example, to turn off a mirror when the player leaves a room.
- **Delay** — Choose **No Delay** for immediate delivery, **Seconds** for a timed delay or **Frames** to wait a number of frames.
- **Seconds** or **Frames** — Appears when you select a delay. Zero sends immediately. Fractional frame counts round up.
- **Randomize** — Makes one roll for the entire target list each time the sender fires.
- **Probability (%)** — Appears when **Randomize** is enabled. At `25`, there's a one-in-four chance that all targets receive the event. Otherwise none do.

### Public API

- `Trigger()` — Runs the sender once, including its probability check and delay. The outgoing event uses **Event Name**, which can be different from `Trigger`.

From **MyEventSender**, target the GameObject holding **MyEventSender** and set **Event Name** to `Trigger`.

## [MyRandomEventSender](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyRandomEventSender.cs)

Picks one GameObject per trigger.

> **Keep random selection local.** Set **Scope → Local**. With **Instance Wide**, each client picks a target independently, so players can see different objects respond to the same interaction.

- **Targets** — Each assigned slot has equal odds. Empty slots are skipped. The same target can be picked twice in a row.
- **Event Name** — The custom event sent to every Udon behaviour on the chosen GameObject. For example, send `SetOn` to one of three sound players.
- **Delay** — Choose **No Delay**, **Seconds** or **Frames**. The sender picks the target before the delay starts.
- **Seconds** or **Frames** — How long to wait before delivery. Zero sends immediately and fractional frame counts round up.

### Public API

- `Trigger()` — Picks one assigned target and schedules the configured event for it. Each call makes a fresh choice.

From **MyEventSender**, target the GameObject holding **MyRandomEventSender** and set **Event Name** to `Trigger`.

## [MyLoop](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyLoop.cs)

Repeats a local event while the GameObject is active. The first event fires after one interval. Disable the loop's GameObject to stop it. If you re-enable it before the next scheduled tick, the loop resumes on that tick without waiting a full interval.

- **Targets** — Every Udon behaviour on these GameObjects receives each tick.
- **Event Name** — The method to call each time. Use `Toggle` on a **MyGameObjectToggle** controller to blink a lamp.
- **Unit** — Choose **Seconds** for elapsed time or **Frames** for a frame count.
- **Event Timing** — **Update** runs the tick during the regular update phase. Choose **Late Update** to run it after the frame's regular updates.
- **Interval** — The wait between ticks. Use `1` with **Seconds** to toggle once per second. Frame counts round up to at least one frame.

## [MyLogicGate](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyLogicGate.cs)

Evaluates the active state of the input GameObjects and enables or disables all outputs based on the selected gate. Send the event `Trigger` whenever an input changes so the gate checks again.

- **Gate** — Select the rule that turns the outputs on.
  - **AND** requires all inputs to be active. **OR** requires at least one.
  - **NAND** turns on if any input is inactive. **NOR** turns on if all inputs are inactive.
  - **XOR** turns on for an odd number of active inputs. **XNOR** turns on for an even number, including zero.
  - **NOT** takes exactly one input and turns on when that input is inactive.
  - **Exactly**, **At Least** and **At Most** compare the active input count with **Threshold**.
- **Threshold** — Appears for the three counting rules. For example, **At Least** with a threshold of `2` requires two or more active inputs.
- **Inputs** — A GameObject counts as active only if its parents are also active. If any slot is empty, the gate leaves the outputs unchanged.
- **Outputs** — The GameObjects to activate when the rule passes and deactivate when it fails.

In **MyUtils Playground**, try **34 · Pressure plates** in the **Trigger zones** row. Each plate turns on its own indicator and leaves it on. The gate uses **At Most** with a threshold of **2** to keep the door active while zero, one or two indicators are lit. The third distinct plate deactivates the door and its collider. **Reset** clears all three indicators and closes the door.

### Public API

- `Trigger()` — Reads the current inputs and updates all outputs. Call it after changing an input to recalculate the result.

From **MyEventSender**, target the GameObject holding **MyLogicGate** and set **Event Name** to `Trigger`.
