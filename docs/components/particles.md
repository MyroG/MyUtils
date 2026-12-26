---
layout: default
title: Particle effects
parent: Script reference
nav_order: 8
---

# Particle effects

## [MyParticleSystemPlayer](https://github.com/MyroG/Myrop-Udon-dump/blob/master/Scripts/MyParticleSystemPlayer.cs)

Plays an effect at its current position, at a marker or at the local player's position. Use **Scope → Local**.

- **Particle System** — The effect to play.
- **Place Particle System On Player** — Moves the effect to the local player's position just before playback. This takes priority over **Position Override**.
- **Position Override** — Assign a Transform to move the effect to its position. Leave it empty with player placement off to play the effect where it is.
