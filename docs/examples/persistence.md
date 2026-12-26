---
layout: default
title: Persistent settings
nav_order: 1
parent: Examples
---

# Link a toggle and an indicator with Player Persistence

You can use a single PlayerData key to drive multiple components, even on different GameObjects. For example, an ambience toggle in your settings menu can also update an indicator in another room.

| Component | Execute On | Scope | Persistence Key | Target |
| --- | --- | --- | --- | --- |
| MyAudioMuteToggle | Interact | Player Persistence | `ambience_enabled` | Ambient Audio Sources |
| MyGameObjectToggle | None | Player Persistence | `ambience_enabled` | Ambience indicator |

Set **Operation** to **Toggle** on the audio button. When the player changes the setting, the indicator receives the same on/off value through its subscription. No **MyEventSender** or direct reference between the two components is needed. The audio keeps playing while muted.

When the player rejoins, both components pick up the saved value once VRChat restores their PlayerData. Other players keep their own settings. Use a unique key for each independent setting.

The [example scene](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Example%20Scene/Utilities.unity) uses `TOGGLE_BUTTON` to link several components this way.

[All examples]({% link examples.md %}) · [Script reference]({% link components.md %})
