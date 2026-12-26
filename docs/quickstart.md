---
layout: default
title: Quickstart
nav_order: 2
---

# Quickstart

Let's create a very basic mirror toggle! You can find this setup in the [Quickstart scene](https://github.com/MyroG/MyUtils/blob/master/Example%20Scene/Quickstart.unity) under `Example Scene/Quickstart.unity`.

Use a Cube with a Box Collider as the button. Add [MyGameObjectToggle](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyGameObjectToggle.cs) to the button, assign the VRCMirror under **Game Objects** and use these settings.

![MyGameObjectToggle settings. Execute On is Interact, Scope is Local, Operation is Toggle and On By Default is unchecked.]({{ '/img/quickstart.png' | relative_url }})

The mirror starts disabled. Each interaction toggles it for the local player. You can assign multiple targets to the same toggle. Keep the interactable outside the hierarchy you're disabling.

Set **Synchronization Method** to **None**. In **Build & Test**, press the button once to show the mirror and again to hide it.

To remember a setting between world visits, choose [Player Persistence]({% link event-settings.md %}#scope) and enter a unique **Persistence Key**.

You can also add MyUtils components by selecting a GameObject and navigating to **Component → MyUtils** in Unity's menu bar.

![Components menu.]({{ '/img/components.png' | relative_url }})