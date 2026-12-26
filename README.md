# MyUtils - A Utility library to design basic logic without coding.

A collection of UdonSharp scripts I've been writing and using over the years to avoid rewriting the same interactions for every world. Most of them share the same event and scope settings, so you can set up anything from a local mirror toggle to a persistent world setting directly in the Inspector.

The system is turing complete, meaning that you can technically implement more complex systems, although that's not something I would really recommend as it is not the most efficient way to implement logic. It's really just designed for toggles and stuff.

Search for `My` in **Add Component** to find the MyUtils scripts. The [example scene](Example%20Scene/Utilities.unity) has six rows of test stations with instructions and expected results.

## Quickstart

For a local mirror toggle, add [MyGameObjectToggle](Scripts/MyGameObjectToggle.cs) to your interactable, assign the mirror under **Game Objects** and use these settings.

| Execute On | Scope | Operation | On By Default |
| --- | --- | --- | --- |
| Interact | Local | Toggle | Off |

The mirror starts disabled. Each interaction toggles it for the local player. You can assign multiple targets to the same toggle. Keep the interactable outside the hierarchy you're disabling.

## Event settings

I'll list below what each dropdown means

### Execute On

| Event | When it fires |
| --- | --- |
| Interact | The local player interacts with the GameObject. Requires a 3D Collider on the same GameObject. |
| Trigger Enter / Trigger Exit | The local player enters or exits a trigger zone. Enable **Is Trigger** on a 3D Collider on the same GameObject as the behaviour. |
| Trigger Enter Exit | Enter sends **On**, exit sends **Off**. |
| Start | Once when the behaviour starts. |
| On Enable / On Disable | The behaviour is enabled or disabled. |
| On Enable Disable | Enable sends **On**, disable sends **Off**. |
| Player Joined | Fires only when the local player joins the instance. |
| Player Respawn / Avatar Changed | The local player respawns or changes avatar. |
| On Became Visible / On Became Invisible | The Renderer becomes visible or invisible. |
| On Became Visible Invisible | Visible sends **On**, invisible sends **Off**. |
| None | No automatic event. Useful for receiving a custom event named `Trigger` or subscribing to a persistence key. |

**Visibility events require a Renderer on the same GameObject as the Udon behaviour.** If the mesh is on a child, put the script on that child. A Renderer on a target in the **Game Objects** list won't trigger these events.

### Scope

| Scope | Behaviour |
| --- | --- |
| **Local** | Only affects the local player. |
| **Instance Wide** | Syncs the on/off state across the instance. |
| **Player Persistence** | Saves an on/off state per player across visits to the world. Components using the same **Persistence Key** subscribe to updates and apply the saved state together. |

Use **Local** for one-shot actions such as **MyPlayerTeleporter**, **MyAnimatorTrigger**, **MyParticleSystemPlayer** and **MyEventSender**. They currently only execute locally.

With **Instance Wide**, the last event wins. If two players are in a trigger zone and one leaves, the exit event can disable the target for both. Repeated **Toggle** interactions can also reapply the same state. Test shared toggles with multiple clients.

### Operation

Components with an on/off state expose **Operation** and **On By Default**. The initial state applies even when **Execute On** is **None** in Local scope.

| Operation | Behaviour |
| --- | --- |
| Toggle | Flips the current state on each event. |
| Set On / Set Off | Forces the same state every time. |
| Follow Event | Uses the incoming state. For **Trigger Enter Exit**, the target is active inside the zone. | TODO
| Follow Event (Inverted) | Reverses the incoming state. The target is active outside the zone. | TODO

For **Trigger Enter Exit**, **On Enable Disable** and **On Became Visible Invisible**, the Inspector offers both **Follow Event** options in place of **Toggle**. A standalone **Trigger Enter** or **Trigger Exit** still offers **Toggle**. **Set On** and **Set Off** are available for all events.

## Script reference

Browse the [Scripts folder](Scripts) for the full collection.

| Component | Action | Targets and settings |
| --- | --- | --- |
| MyGameObjectToggle | Show or hide objects together | One or more GameObjects |
| MyGameObjectSwitcher | Swap between two objects | Game Object 1 appears when off, Game Object 2 when on |
| MyMaterialToggle | Change a surface’s appearance | Mesh Renderer, off and on materials, and material slot number starting at 0 |
| MyAnimatorParameter | Change an animation setting | Animator, exact parameter name and type, and values for numeric settings |
| MyAnimatorTrigger | Fire an animation trigger | Animator and the exact trigger name |
| MyAudioMuteToggle | Mute several sounds | Audio Sources that should keep playing silently |
| MyAudioSourcePlayer | Start or stop playback | An Audio Source and replay options |
| MyAudioLowPassFilterToggle | Make audio sound muffled | An Audio Low Pass Filter |
| MyGameObjectTeleporter | Move an object instantly | Object to move and destination |
| MyPlayerTeleporter | Move the local player | Destination position and rotation |
| MyPlayerLauncher | Launch the local player | Launch velocity and whether to replace existing movement |
| MyParticleSystemPlayer | Play particles | Particle System and optional placement settings |
| MyGameObjectRespawner | Reset objects to their starting positions | Ordinary objects and objects with VRC Object Sync in their respective lists |
| MyEventSender | Send a custom event immediately or after a delay | Target GameObjects, event name and optional delay in seconds or frames |
| MyRandomEventSender | Send a custom event to one randomly selected GameObject | Target GameObjects, event name and optional delay in seconds or frames |
| MyLoop | Repeat a local custom event while active | Target GameObjects, event name, unit and interval |
| MyLogicGate | Combine GameObject states | Gate type, input GameObjects and output GameObjects |

For objects that follow a player, look in **Scripts** for **MyBoneAttacher**, **MyTrackingDataAttacher**, or **MyPlayerCameraAttacher**. For sound that changes with movement or distance, see **MyAudioSpeedAdjuster** and **My2DAudioDistanceAdjuster**.


## Examples

### Link a toggle and an indicator with Player Persistence

You can use a single PlayerData key to drive multiple components, even on different GameObjects. For example, an ambience toggle in your settings menu can also update an indicator in another room.

| Component | Execute On | Scope | Persistence Key | Target |
| --- | --- | --- | --- | --- |
| MyAudioMuteToggle | Interact | Player Persistence | `ambience_enabled` | Ambient Audio Sources |
| MyGameObjectToggle | None | Player Persistence | `ambience_enabled` | Ambience indicator |

Set **Operation** to **Toggle** on the audio button. When the player changes the setting, the indicator receives the same on/off value through its subscription. No **MyEventSender** or direct reference between the two components is needed. The audio keeps playing while muted.

When the player rejoins, both components pick up the saved value once VRChat restores their PlayerData. Other players keep their own settings. Use a unique key for each independent setting.

The [example scene](Example%20Scene/Utilities.unity) uses `TOGGLE_BUTTON` to link several components this way.

### Teleport through a doorway

Add **MyPlayerTeleporter** to the doorway's trigger collider. Set **Execute On** to **Trigger Enter**, **Scope** to **Local** and assign a Transform to **Teleport Location**. Its position and rotation determine where the player lands and which way they face. Keep the destination outside the return trigger.

### Delay a custom event

On **MyEventSender**, set **Scope → Local** and choose **Delay → No Delay**, **Seconds** or **Frames**. The amount field appears for Seconds and Frames. Each trigger schedules a separate event on each target. Fractional frames round up. Zero sends immediately, so use at least **1** frame to defer an event.

### Randomize a custom event

Use **MyEventSender** to send to every target together. Enable **Randomize** to reveal **Probability (%)**. At **25%**, each trigger has a one-in-four chance of sending to the whole list. At **0%** nothing fires, and at **100%** every trigger fires. Leave **Randomize** off to send every time.

Use **MyRandomEventSender** to pick one target per send. For example, assign three sound players and set **Event Name** to `SetOn` to play one at random. Each assigned slot has equal odds. Empty slots are skipped and the same target can be picked twice in a row.

Both senders use **Local** scope. **MyRandomEventSender** picks exactly one assigned target per trigger, before any delay. Only **MyEventSender** has **Randomize** and **Probability** settings.

### Repeat a custom event

Add **MyLoop** to a separate GameObject. To make a lamp blink, set **Unit → Seconds**, **Interval → 0.5** and **Event Name → Toggle**. Under **Targets**, assign the GameObject holding the lamp's **MyGameObjectToggle**. Keep the loop and the toggle controller separate from the lamp they turn off.

The first event fires after one interval. **Frames** rounds up to at least one frame. Each tick sends the event to every Udon behaviour on each target. Disable the loop's GameObject or a parent to stop it. If you re-enable it before the next tick, it resumes on that tick without starting a second loop.

**MyLoop** uses **Synchronization Method → None**. Each receiver still follows its own scope.

### Open a door when both switches are on

1. Add **MyLogicGate** to an always-active controller. Set **Scope → Local**, **Execute On → Start** and **Gate → NAND**.
2. Assign the two switches' **on indicators** as **Inputs** and the GameObject containing the closed door mesh and collider as an **Output**. NAND disables the door when both indicators are active.
3. Add **MyEventSender** to each indicator. Set **Execute On → On Enable Disable**, **Scope → Local**, **Event Name → Trigger** and target the gate. Use **Frames → 1** to evaluate after the activation changes.

The gate reads its inputs at startup and whenever it receives `Trigger`. It doesn't poll. An input counts as on only if it's active in the hierarchy. All outputs receive the same result.

**AND** requires all inputs, **OR** requires at least one, and **XOR** requires an odd number of active inputs. **NAND**, **NOR** and **XNOR** invert those results. **NOT** inverts a single input. Missing inputs leave the outputs unchanged.

### Count active inputs

Select **Exactly**, **At Least** or **At Most** on **MyLogicGate** to show the **Threshold** field. For example, with four pressure plates and a threshold of **2**, the outputs turn on under these conditions.

| Gate | Active plates |
| --- | --- |
| Exactly | 2 |
| At Least | 2, 3 or 4 |
| At Most | 0, 1 or 2 |

Set **Exactly** to **0** to check that all assigned inputs are inactive. As with other gates, trigger the gate whenever you want it to recount the inputs.

## Public API

You can call these methods directly from UdonSharp or send them as custom events with **MyEventSender**. In **Event Name**, use the exact method name without parentheses, for example `SetOn`. The sender forwards the event to every Udon behaviour on each target GameObject.

### Event methods

All components derived from `AMyEvents` support these calls.

| Method | Behaviour |
| --- | --- |
| `Trigger()` | Runs the component's action using its configured **Operation**, where applicable. For **Follow Event**, it sends an **On** signal. |
| `ResetState()` | Resets component-specific state. By default it does nothing. Each component decides what to reset. |

Set **Execute On → None** on a receiver if you only want to trigger it through custom events. You can also keep an automatic event such as **Interact** and use the API alongside it.

### On/off methods

Components derived from `AMyStatefulAction`, such as **MyGameObjectToggle** and **MyAudioMuteToggle**, also expose these methods. They bypass **Operation** and respect the receiver's **Scope**.

| Method | Behaviour |
| --- | --- |
| `SetOn()` | Applies the on state, even if the component is already on. |
| `SetOff()` | Applies the off state, even if the component is already off. |
| `Toggle()` | Inverts the component's current logical state. |

For example, set a mirror's **MyGameObjectToggle** to **Interact** with **Operation → Toggle**. On a separate exit trigger, add **MyEventSender**, set **Execute On → Trigger Exit** and **Event Name → SetOff**, then target the GameObject holding **MyGameObjectToggle**. Players can toggle the mirror manually, and leaving the room always turns it off. Sending `Trigger` instead would toggle the mirror back on if it was already off.

### Resetting a one-shot sound

On **MyAudioSourcePlayer**, `ResetState()` clears the internal `_hasPlayed` flag. It leaves **Play Only Once** unchanged and doesn't stop playback, start the clip or restore **On By Default**.

To let a sound play again on the next round, send `ResetState` when the round resets. To play it immediately from UdonSharp, call both methods on your **MyAudioSourcePlayer** reference.

```csharp
soundPlayer.ResetState();
soundPlayer.SetOn();
```

### Reading state in a custom component

`GetComponentState()` is **protected**. A subclass of `AMyStatefulAction` can use it to read the synced state for **Instance Wide** or the locally tracked state for other scopes. External scripts and **MyEventSender** can't call it directly.


## Troubleshooting

| Symptom | First thing to check |
| --- | --- |
| No interaction prompt | Check that the button is active, has a collider, and uses **Interact**. |
| The button works only once | Check that the button stays active and that **Operation** is **Toggle**. For shared switches, try **Local** to isolate the issue. |
| Nothing changes | Look under **Targets** for empty slots or Inspector warnings. Check that you assigned the object in the scene. |
| Walking into an area does nothing | Check **Is Trigger**, the collider’s size and position, and the selected event. |
| Two unrelated settings change together | Give each one a different **Persistence Key**. |
| A setting resets on return | Check **Player Persistence**, a non-empty key with unchanged spelling, and that you tested after player data loaded. |

## Tips

### Synchronization Method

For components with an on/off state, set **Synchronization Method** to **Manual** for **Instance Wide** or **None** for **Local** and **Player Persistence**. Saved preferences use PlayerData.

MyUtils shows a warning when the settings don't match. It disappears when you correct either setting. Changing **Scope** leaves **Synchronization Method** untouched.

### Let prefabs initialize before disabling them

Some prefabs, particularly certain video players, can break if they start inactive or get disabled during **Start**. Try leaving the prefab active in the scene and adding **MyGameObjectToggle** to a separate, always-active GameObject.

| Execute On | Scope | Operation | On By Default | Game Objects |
| --- | --- | --- | --- | --- |
| Player Joined | Local | Set Off | On | Video player prefab root |

**On By Default** keeps the prefab active during initialization. **Player Joined** can run later than **Start**, giving the prefab more time to initialize before **Set Off** disables it. With **Scope** set to **Local**, other players joining won't switch your video player off again.

## License

Released under the [MIT License](LICENSE).
