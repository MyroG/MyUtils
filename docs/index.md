---
layout: default
title: Home
nav_order: 1
---

<img src="{{ '/img/logo.png' | relative_url }}" alt="MyUtils logo" style="filter: invert(100%); width: 280px; max-width: 100%; height: auto;">

# MyUtils - A utility library for VRChat worlds to design basic logic without coding.

<iframe src="https://www.youtube-nocookie.com/embed/Pb10lnsyl4M" title="MyUtils Quickstart video" style="display: block; width: 100%; aspect-ratio: 16 / 9; min-height: 200px; border: 0;" allow="encrypted-media; picture-in-picture; fullscreen" allowfullscreen></iframe>

[Watch on YouTube](https://youtu.be/Pb10lnsyl4M)

A collection of components allowing you to implement basic interactions and functionalities, from basic toggles to basic logic. Search for `My` in **Add Component** to find them in Unity.

[Quick start - Build a mirror toggle](https://myrog.github.io/MyUtils/quickstart.html) · [Browse components](https://myrog.github.io/MyUtils/components.html)

## The example scene

The ["MyUtils Playground" scene](https://github.com/MyroG/MyUtils/blob/master/Example%20Scene/MyUtils%20Playground.unity) is a scene created to test most components.
At the back, there's a little "no-code" implementation of [Conway's Game of Life](https://en.wikipedia.org/wiki/Conway%27s_Game_of_Life). This demo simply exists to show that MyUtils can handle more complex logic, even though it wasn't really designed for that.

## Bug reports and suggestions

Found a bug or have an idea for a new feature? Feel free to [open an issue on GitHub](https://github.com/MyroG/MyUtils/issues/new/choose). [Pull requests](https://github.com/MyroG/MyUtils/pulls) are welcome too!

If you have any questions, you can reach me on Discord (@myrop), [Twitter (@MyroDev)](https://twitter.com/MyroDev) or [Bluesky (@myrodev.bsky.social)](https://bsky.app/profile/myrodev.bsky.social).

### Adding your own component (for developers)

Create a new class and choose a base class depending on what your component does.

- If it remembers an on/off state, like a mirror toggle, inherit from `AMyStatefulAction` and override `Execute(bool state)`.
- If it performs a one-shot action, like teleporting a player, inherit from `AMyAction` and override `Execute()`.

In either case, you can also override `OnInit()` if your component needs some setup, like caching a reference to another component.

If you plan to submit your component in a pull request, please start the class name with `My` (for example, `MyGameObjectToggle`) and use the `myro.utils` namespace.

## AI Disclosure

This is a collection of components I started writing back in 2022–2023 and kept extending with more components, so pretty much everything was written by me, with a few exceptions.

- `MyEventsEditor`, which contains the custom Inspector, was mostly vibe-coded.
- The `Example Scene` folder, which contains the playground for most components. Placing all components by hand, including the Game of Life demo, would have taken me weeks, so I used AI to generate that scene. This also makes it easier for me to add more test cases in case I add more components in the future.
- The overall structure of the documentation, which was generated, but some parts I didn't like were rewritten by me.

Should you disclose AI usage if you use this prefab in your world? Using the prefab itself doesn't necessarily mean your world contains AI-generated content visible to users, since the runtime components were written by me, unless you also include AI-generated content from the demo scene. Personally, I believe the disclosure provided here is sufficient, but that's up to you to decide.

## License & Credits
Released under the [MIT License](https://github.com/MyroG/MyUtils/blob/master/LICENSE).
Crediting isn't required, but if you want, you can credit something like "MyUtils by MyroP - https://myrog.github.io/MyUtils/", but it's perfectly fine if you don't want to!

