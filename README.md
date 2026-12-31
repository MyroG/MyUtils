<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/img/logo.png">
  <source media="(prefers-color-scheme: light)" srcset="docs/img/logo-dark.png">
  <img alt="MyUtils logo" src="docs/img/logo-dark.png" width="280">
</picture>

# MyUtils - A utility library for VRChat worlds to design basic logic without coding.

[![Watch the MyUtils Quickstart video on YouTube](https://i.ytimg.com/vi/Pb10lnsyl4M/maxresdefault.jpg)](https://youtu.be/Pb10lnsyl4M)

**[Full documentation](https://myrog.github.io/MyUtils/)**

**[Installation via VCC](https://myrog.github.io/vpmlisting/)**

A collection of components allowing you to implement basic interactions and functionalities, from basic toggles to basic logic. Search for `My` in **Add Component** to find them in Unity.

![MyUtils overview](docs/img/intro.png)

[Quick start - Build a mirror toggle](https://myrog.github.io/MyUtils/quickstart.html) · [Browse components](https://myrog.github.io/MyUtils/components.html)

## How does it work?

Most MyUtils components follow the same principle. You choose **when** something should happen, **what** should happen and **who** should be affected.

### Events

An event determines when a component executes its action. This could be interacting with a button, entering a trigger zone, joining the world or even enabling another GameObject.

Most components share the same Execute On dropdown, so once you know how to configure one component, you already know how to configure most of the others.

### Actions

The component itself determines what happens when an event is triggered.

There are two types of actions.
- **Stateful actions** have an on/off state. For example, enabling a mirror, changing a material or muting an Audio Source. These components also expose an **Operation** setting, allowing you to toggle their state, explicitly turn them on or off, or follow the state of an incoming event.
- **One-shot actions** execute something without keeping an on/off state. For example, teleporting a player, playing a particle effect or sending a custom event.

### Scope

- **Local** — Runs the action on your client only.
- **Instance Wide** — Shares the state or runs the action for everyone in the instance. Players who join later receive the current state, but they won't replay past one-shot actions.
- **Player Persistence** — Remembers each player's preference across visits to the world. Only available for stateful actions.

### Combining components

Things get a little more interesting when you start combining components. Enabling or disabling a GameObject can itself trigger another action, so the output of one component can become the input of another.

### Standalone components

Some components work independently of the event system. **MyHUD**, **MyBillboard** and **MyBoneAttacher**, for example, keep updating an object's position or rotation while they're active.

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

## License
Released under the [MIT License](https://github.com/MyroG/MyUtils/blob/master/LICENSE).

Crediting isn’t required, but if you want, you can credit something like “MyUtils by MyroP - https://myrog.github.io/MyUtils/”, but it's perfectly fine if you don't want to!
