---
layout: default
title: Public API
nav_order: 6
---

# Public API

You can call these methods directly from UdonSharp or send them as custom events with **MyEventSender**. In **Event Name**, use the exact method name without parentheses, for example `SetOn`. The sender forwards the event to every Udon behaviour on each target GameObject.

## Event methods

All components derived from `AMyEvents` support these calls.

| Method | Behaviour |
| --- | --- |
| `Trigger()` | Runs the component's action using its configured **Operation**, where applicable. For **Follow Event**, it sends an **On** signal. |
| `ResetState()` | Resets component-specific state. By default it does nothing. Each component decides what to reset. |

Set **Execute On → None** on a receiver if you only want to trigger it through custom events. You can also keep an automatic event such as **Interact** and use the API alongside it.

## On/off methods

Components derived from `AMyStatefulAction`, such as **MyGameObjectToggle** and **MyAudioMuteToggle**, also expose these methods. They bypass **Operation** and respect the receiver's **Scope**.

| Method | Behaviour |
| --- | --- |
| `SetOn()` | Applies the on state, even if the component is already on. |
| `SetOff()` | Applies the off state, even if the component is already off. |
| `Toggle()` | Inverts the component's current logical state. |

For example, set a mirror's **MyGameObjectToggle** to **Interact** with **Operation → Toggle**. On a separate exit trigger, add **MyEventSender**, set **Execute On → Trigger Exit** and **Event Name → SetOff**, then target the GameObject holding **MyGameObjectToggle**. Players can toggle the mirror manually, and leaving the room always turns it off. Sending `Trigger` instead would toggle the mirror back on if it was already off.

## Resetting a one-shot sound

On **MyAudioSourcePlayer**, `ResetState()` clears the internal `_hasPlayed` flag. It leaves **Play Only Once** unchanged and doesn't stop playback, start the clip or restore **On By Default**.

To let a sound play again on the next round, send `ResetState` when the round resets. To play it immediately from UdonSharp, call both methods on your **MyAudioSourcePlayer** reference.

```csharp
soundPlayer.ResetState();
soundPlayer.SetOn();
```

## Reading state in a custom component

`GetComponentState()` is **protected**. A subclass of `AMyStatefulAction` can use it to read the synced state for **Instance Wide** or the locally tracked state for other scopes. External scripts and **MyEventSender** can't call it directly.
