---
layout: default
title: Tips
nav_order: 8
---

# Tips

## Synchronization Method

For components with an on/off state, set **Synchronization Method** to :
- **Manual** if the **Scope** setting is set to **Instance Wide**
- **None** if the **Scope** setting is set to **Local** or **Player Persistence**. **Player Persistence** use PlayerData.

MyUtils shows a warning when the settings don't match. It disappears when you correct either setting.

## Disabling prefabs too early can break them

Some prefabs, particularly certain video players, can break if they start inactive or get disabled during **Start**. Try leaving the prefab active in the scene and adding **MyGameObjectToggle** to a separate, always-active GameObject.

| Execute On | Scope | Operation | On By Default | Game Objects |
| --- | --- | --- | --- | --- |
| Player Joined | Local | Set Off | On | Video player prefab root |

**On By Default** keeps the prefab active during initialization. **Player Joined** can run later than **Start**, giving the prefab more time to initialize before **Set Off** disables it. With **Scope** set to **Local**, other players joining won't switch your video player off again.
