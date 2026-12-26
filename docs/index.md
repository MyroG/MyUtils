---
layout: default
title: Home
nav_order: 1
---

# MyUtils

A collection of components allowing you to implement basic interactions and functionalities, from basic toggles to basic logic. Search for `My` in **Add Component** to find them in Unity.

[Quick start - Build a mirror toggle](https://myrog.github.io/MyUtils/quickstart.html) · [Browse components](https://myrog.github.io/MyUtils/components.html)

## The example scene

The ["MyUtils Playground" scene](https://github.com/MyroG/MyUtils/blob/master/Example%20Scene/MyUtils%20Playground.unity) is a scene created to test most components.
At the back, there's a little "no-code" implementation of [Conway's Game of Life](https://en.wikipedia.org/wiki/Conway%27s_Game_of_Life). This demo simply exists to show that MyUtils can handle more complex logic, even though it wasn't really designed for that.

## AI Disclosure

This is a collection of components I started writing back in 2022–2023 and kept extending with more components, so pretty much everything was written by me, with a few exceptions.

- `MyEventsEditor`, which contains the custom Inspector, was mostly vibe-coded.
- The `Example Scene` folder, which contains the playground for most components. Placing all components by hand, including the Game of Life demo, would have taken me weeks, so I used AI to generate that scene. This also makes it easier for me to add more test cases in case I add more components in the future.
- The overall structure of the documentation, which was generated, but some parts I didn't like were rewritten by me.

Should you disclose AI usage if you use this prefab in your world? Using the prefab itself doesn't necessarily mean your world contains AI-generated content visible to users, since the runtime components were written by me, unless you also include AI-generated content from the demo scene. Personally, I believe the disclosure provided here is sufficient, but that's up to you to decide.

## License & Credits
Released under the [MIT License](https://github.com/MyroG/MyUtils/blob/master/LICENSE).
Crediting isn't required, but if you want, you can credit something like "MyUtils by MyroP - https://myrog.github.io/MyUtils/"

