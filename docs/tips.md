---
layout: default
title: Tips
nav_order: 8
---

# Tips

## Synchronization Method

Choose **Synchronization Method** based on the component and its [Scope]({% link event-settings.md %}#scope).

| Component | Scope | Synchronization Method |
| --- | --- | --- |
| Stateful | Local | None |
| Stateful | Player Persistence | None |
| Stateful | Instance Wide | Manual |
| One-shot | Local | None recommended |
| One-shot | Instance Wide | Manual or Continuous |

**Player Persistence** uses PlayerData. **Instance Wide** one-shot actions use network events, which require **Manual** or **Continuous**. If the Inspector shows a warning under **Scope**, adjust the synchronization method or choose a compatible scope.

## Avoid Instance Wide during startup

Avoid **Scope → Instance Wide** with **Start**, **Player Joined** or **On Enable** on objects that start active. These events can fire before VRChat finishes loading the instance's synced state. Even **Player Joined** doesn't guarantee that networking is ready.

Use **Local** for personal setup. For a shared toggle, set **On By Default** to choose its initial state and use a later event such as **Interact** to change it. This way, joining players won't reset the toggle for everyone else.

## Disabling prefabs too early can break them

Some prefabs, particularly certain video players, can break if they start inactive or get disabled during **Start**. Try leaving the prefab active in the scene and adding **MyGameObjectToggle** to a separate, always-active GameObject.

| Execute On | Scope | Operation | On By Default | Game Objects |
| --- | --- | --- | --- | --- |
| Player Joined | Local | Set Off | On | Video player prefab root |

**On By Default** keeps the prefab active during initialization. **Player Joined** can run later than **Start**, giving the prefab more time to initialize before **Set Off** disables it. Each player's **Player Joined** event runs on their own client. **Local** keeps the change personal so a new arrival won't turn off anyone else's video player.
