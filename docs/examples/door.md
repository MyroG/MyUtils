---
layout: default
title: Two-switch door
nav_order: 6
parent: Examples
---

# Open a door when both switches are on

1. Add **MyLogicGate** to an always-active controller. Set **Scope → Local**, **Execute On → Start** and **Gate → NAND**.
2. Assign the two switches' **on indicators** as **Inputs** and the GameObject containing the closed door mesh and collider as an **Output**. NAND disables the door when both indicators are active.
3. Add **MyEventSender** to each indicator. Set **Execute On → On Enable Disable**, **Scope → Local**, **Event Name → Trigger** and target the gate. Use **Frames → 1** to evaluate after the activation changes.

The gate reads its inputs at startup and whenever it receives `Trigger`. It doesn't poll. An input counts as on only if it's active in the hierarchy. All outputs receive the same result.

**AND** requires all inputs, **OR** requires at least one, and **XOR** requires an odd number of active inputs. **NAND**, **NOR** and **XNOR** invert those results. **NOT** inverts a single input. Missing inputs leave the outputs unchanged.

[All examples]({% link examples.md %}) · [Script reference]({% link components.md %})
