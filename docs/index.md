---
layout: default
title: Home
nav_order: 1
---

# MyUtils

A collection of components allowing you to implement basic interactions and functionalities, from basic toggles to basic logic. Search for `My` in **Add Component** to find them in Unity.

[Build a mirror toggle]({% link quickstart.md %}){: .btn .btn-primary } [Browse components]({% link components.md %}){: .btn }

## Choose a starting point

| I want to… | Start here |
| --- | --- |
| Decide when an interaction fires and who sees it | [Event settings]({% link event-settings.md %}) |
| Connect switches, play a random sound or blink a lamp | [Examples]({% link examples.md %}) |
| Call `SetOn`, `SetOff`, `Toggle` or `ResetState` | [Public API]({% link public-api.md %}) |

## The Example scene

The ["MyUtils Playground" scene](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Example%20Scene/MyUtils Playground.unity) is a scene created to test most components. 
At the back, there's a little "no-code" implementation of the "Game of Life", this demo just exists to show that the system is technically turing-complete, although the system wasn't designed to implement complex systems

## AI Disclosure

This is a collection of components I've started writing back in 2022~2023 and kept extending with more components, so pretty much everything was written by me, except :
- `MyEventsEditor`, which contains the custom inspector, that's mostly vibe coded.
- The `Example Scene` folder, which contains the playground of most component. Placing all components by hand, including the Game of Life demo, would have taken me weeks, so I used AI to generate that scene, this also makes it easier for me to add more test cases in case I add more components in the future.
- The overall structure of the documentation, which was generated, but some parts I didn't liked were rewritten by me.

## License
Released under the [MIT License](https://github.com/MyroG/Myrop-Udon-dump/blob/master/LICENSE).
