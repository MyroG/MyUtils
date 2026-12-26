---
layout: default
title: Audio
parent: Script reference
nav_order: 3
---

# Audio

[MyAudioMuteToggle](#myaudiomutetoggle) · [MyAudioSourcePlayer](#myaudiosourceplayer) · [MyAudioLowPassFilterToggle](#myaudiolowpassfiltertoggle) · [MyAudioDistanceCuller](#myaudiodistanceculler) · [MyAudioSpeedAdjuster](#myaudiospeedadjuster) · [My2DAudioDistanceAdjuster](#my2daudiodistanceadjuster)

## [MyAudioMuteToggle](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyAudioMuteToggle.cs)

Mutes or unmutes several Audio Sources together. Use this for ambience that should keep playing in the background while muted.

- **Audio Sources** — Assign the sources to control. Off mutes them and on unmutes them. Unmuting a stopped source won't start playback.

[Remember a player's audio preference]({% link examples/persistence.md %})

## [MyAudioSourcePlayer](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyAudioSourcePlayer.cs)

Turning the player on starts the clip. Turning it off stops playback. For a button that replays a sound on every press, choose **Operation → Set On** and leave **Play Only Once** unchecked.

- **Audio Source Instance** — The Audio Source with the clip to play.
- **Restart Audio Source When Retriggered** — If checked, another **On** restarts the clip from the beginning. If unchecked, a playing clip continues uninterrupted.
- **Play Only Once** — Ignores further state changes until you send `ResetState`. The first state applied counts, even if it's **Off** during initialization. In that case, send `ResetState` before the first playback request.

[Reset a one-shot sound]({% link public-api.md %}#resetting-a-one-shot-sound)

## [MyAudioLowPassFilterToggle](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyAudioLowPassFilterToggle.cs)

Enables a low-pass filter when on and bypasses it when off. Use it to muffle audio when a door closes or a player goes underwater.

- **Low Pass** — Assign the Audio Low Pass Filter. Adjust **Cutoff Frequency** on the filter itself. Lower values remove more high frequencies.

## [MyAudioDistanceCuller](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyAudioDistanceCuller.cs)

Stops a distant Audio Source and starts it again when the local screen camera comes back within range. Put this component on the same GameObject as the Audio Source.

There are no extra Inspector fields. The component checks distance every half second and uses twice the Audio Source's **Max Distance** as the cutoff. With **Max Distance** set to `20`, playback stops beyond 40 metres.

Use this for repeating ambience. Inside the cutoff, the next check restarts any stopped clip, including a one-shot that finished playing.

## [MyAudioSpeedAdjuster](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyAudioSpeedAdjuster.cs)

Changes volume and pitch as a player or object moves. For wind noise while running, measure the local player's speed and start with **Min Volume** at `0`.

- **Audio Source Reference** — The source to control. Volume starts at zero when enabled. The component starts playback when volume rises above zero and stops it when volume reaches zero.
- **Attachment Mode** — **Local Player** tracks your movement. **Owner** tracks the player who owns the controller GameObject. **This Game Object** tracks the controller's own position.
- **Min Velocity** and **Max Velocity** — Speeds in metres per second at which the low and high settings apply. Values between them blend smoothly. Set the maximum above the minimum.
- **Min Volume** and **Max Volume** — Volume at the two speed limits. Try `0` and `0.6` for a fade-in.
- **Min Pitch** and **Max Pitch** — Pitch at those same limits. Set both to `1` to keep the original pitch.
- **Audio Smoothening Speed** — How quickly volume and pitch approach their target values. Higher values respond faster. A value of zero freezes both adjustments.

## [My2DAudioDistanceAdjuster](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/My2DAudioDistanceAdjuster.cs)

Fades a sound and shifts its pitch based on the distance from the local player's head to the Audio Source. Set up playback separately, for example with **Loop** and **Play On Awake**.

- **Source** — The Audio Source to control. Set **Spatial Blend** to 2D for a non-directional sound.
- **Min Distance** — At or inside this radius the source reaches **Max Volume** and **Max Pitch**.
- **Max Distance** — At or beyond this radius the volume reaches zero and pitch reaches **Min Pitch**. The clip continues playing.
- **Max Volume** — The loudest level, from `0` to `1`.
- **Min Pitch** and **Max Pitch** — The far and near pitch values. Set both to `1` for a volume-only fade.
