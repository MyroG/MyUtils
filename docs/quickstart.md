---
layout: default
title: Quickstart
nav_order: 2
---

# Quickstart

Let's create a very basic mirror toggle! We will use a basic GameObject as the button.

For a local mirror toggle, add [MyGameObjectToggle](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyGameObjectToggle.cs) to your interactable GameObject (The button), assign the mirror under **Game Objects** and use these settings.

| Execute On | Scope | Operation | On By Default |
| --- | --- | --- | --- |
| Interact | Local | Toggle | Off |

The mirror starts disabled. Each interaction toggles it for the local player. You can assign multiple targets to the same toggle. Keep the interactable outside the hierarchy you're disabling.

Set **Synchronization Method** to **None**. In **Build & Test**, press the button once to show the mirror and again to hide it.

To remember a setting between world visits, try [sharing a persistence key]({% link examples/persistence.md %}).
