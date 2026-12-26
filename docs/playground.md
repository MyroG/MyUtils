---
layout: default
title: Playground
nav_order: 3
---

# Playground

Open [MyUtils Playground](https://github.com/MyroG/MyUtils/blob/master/Example%20Scene/MyUtils%20Playground.unity) in the **Example Scene** folder to try the components in Unity. Each station tells you what to do and what should happen.

Two demos show how you can use a GameObject's active state to remember something. The pressure plates remember where you've stepped. The Game of Life board remembers which cells are alive between updates.

## Pressure plates

Find **34 · Pressure plates** at the end of the **Trigger zones** row. Step on each plate once, in any order. Each plate stays green when you step off it. The third plate opens the door. Press **Reset** to try again.

### How does the door know which plates you've visited?

Expand **03  Trigger zones → 34  Pressure plate door → Plate 1** in the Hierarchy. Each plate has two parts that do the work.

- **Step here - Set On** has a trigger collider and a **MyGameObjectToggle**. **Execute On → Trigger Enter** and **Operation → Set On** turn on the plate's **Visited** GameObject. Leaving the plate does nothing. Stepping on it again just sets it on again.
- **Visited - recount on change** contains the green pad and its matching indicator beside the door. It also has a **MyEventSender** set to **On Enable Disable**. Whenever the indicator changes, the sender waits one frame and sends `Trigger` to the gate.

The gate counts active **Visited** GameObjects. Stepping on the same plate three times still gives you a count of one.

### Why use At Most 2?

The gate controls the **Closed door** GameObject, which includes the collider that blocks the doorway. The question is *should the door still be there?*

With **MyLogicGate → At Most** and **Threshold → 2**, the answer is yes while zero, one or two plates are green. When all three are green, the gate disables the door and its collider so you can walk through.

**Reset** sends `SetOff` to all three plate controllers. The indicators turn off and the same gate closes the door. Each player can solve the puzzle independently.

## Conway's Game of Life

At the back of the playground, press **Power** to start the [Pentadecathlon](https://github.com/MyroG/MyUtils/blob/master/Example%20Scene/Prefabs/Pentadecathlon.prefab) demo. Press it again to pause. The pattern repeats every 15 steps. You can find the [rules of Conway's Game of Life on Wikipedia](https://en.wikipedia.org/wiki/Conway%27s_Game_of_Life).

The board is a fixed **20 × 20** grid. Each of its 400 cells has an **Alive** GameObject. Turning it on lights up the cell and lets neighbouring cells count it as an active input. The starting pattern has 12 of these objects enabled.

### Inside one cell

Each cell uses three **MyLogicGate** components. Two calculate the next state and the third applies it.

1. **Count neighbours** uses **Exactly** with a threshold of **3**. Its inputs are the surrounding **Alive** objects. It stores the result in **Three neighbours**.
2. **Count including self** uses the same setting and adds the cell's own **Alive** object to the input list. It stores the result in **Three including self**.
3. **Apply next state** uses **OR** on those two results. Its output is the cell's **Alive** object.

Including the cell itself in the second count is the trick. A lit cell with two lit neighbours brings that count to three. An unlit cell in the same position only counts two.

### Why update the board in two passes?

If the first cell changed immediately, the next cell could count its new state while the rest of the board still showed the previous generation.

**MyLoop** runs every **0.25 seconds**. On each tick it sends `Trigger` to 40 **MyEventSender** objects in order.

1. **Read row 01** through **Read row 20** run both counting gates in every cell. Only the two temporary results change. All 400 **Alive** objects still show the same generation.
2. **Write row 01** through **Write row 20** run the **OR** gates. Each cell now uses its stored results, so the order in which the lights change no longer matters.

That's 1,200 gate evaluations per step. The demo starts off to keep the playground lightweight. The **Power** button uses **MyGameObjectToggle** to switch **Cells** and **Clock** on or off together. Switching them back on resumes the pattern where you left it.
