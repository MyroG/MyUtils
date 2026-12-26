---
layout: default
title: Script reference
nav_order: 5
has_children: true
has_toc: false
---

# Script reference

Choose a category or jump directly to a component. Each component heading links to its UdonSharp source. Browse the [Scripts folder](https://github.com/MyroG/MyUtils/tree/master/Scripts) for the full collection.

See [Event settings]({% link event-settings.md %}) for **Execute On**, **Scope**, **Operation** and **On By Default**. The category pages cover the settings specific to each component.

Look for **Public API** under each component to see which methods it supports. To control a receiver exclusively through custom events, set **Execute On → None**. You can also keep **Interact** or another automatic event enabled alongside custom events.

## [Objects and materials]({% link components/objects.md %})

[MyGameObjectToggle]({% link components/objects.md %}#mygameobjecttoggle) · [MyGameObjectSwitcher]({% link components/objects.md %}#mygameobjectswitcher) · [MyMaterialToggle]({% link components/objects.md %}#mymaterialtoggle) · [MyLTCGIToggle]({% link components/objects.md %}#myltcgitoggle) · [MyPlatformToggle]({% link components/objects.md %}#myplatformtoggle)

## [Animation]({% link components/animation.md %})

[MyAnimatorParameter]({% link components/animation.md %}#myanimatorparameter) · [MyAnimatorTrigger]({% link components/animation.md %}#myanimatortrigger)

## [Audio]({% link components/audio.md %})

[MyAudioMuteToggle]({% link components/audio.md %}#myaudiomutetoggle) · [MyAudioSourcePlayer]({% link components/audio.md %}#myaudiosourceplayer) · [MyAudioLowPassFilterToggle]({% link components/audio.md %}#myaudiolowpassfiltertoggle) · [MyAudioDistanceCuller]({% link components/audio.md %}#myaudiodistanceculler) · [MyAudioSpeedAdjuster]({% link components/audio.md %}#myaudiospeedadjuster) · [My2DAudioDistanceAdjuster]({% link components/audio.md %}#my2daudiodistanceadjuster)

## [Attachment and positioning]({% link components/attachments.md %})

[MyGameObjectAttacher]({% link components/attachments.md %}#mygameobjectattacher) · [MyGameObjectToPathAttacher]({% link components/attachments.md %}#mygameobjecttopathattacher) · [MyBoneAttacher]({% link components/attachments.md %}#myboneattacher) · [MyRigidBodyBoneAttacher]({% link components/attachments.md %}#myrigidbodyboneattacher) · [MyTrackingDataAttacher]({% link components/attachments.md %}#mytrackingdataattacher) · [MyTrackingDataRigidBodyAttacher]({% link components/attachments.md %}#mytrackingdatarigidbodyattacher) · [MyPlayerCameraAttacher]({% link components/attachments.md %}#myplayercameraattacher)

## [Player]({% link components/player.md %})

[MyPlayerTeleporter]({% link components/player.md %}#myplayerteleporter) · [MyLocalPlayerTeleporter]({% link components/player.md %}#mylocalplayerteleporter) · [MyPlayerLauncher]({% link components/player.md %}#myplayerlauncher) · [MyAvatarScaleEnforcer]({% link components/player.md %}#myavatarscaleenforcer)

## [Object movement and respawning]({% link components/movement.md %})

[MyGameObjectTeleporter]({% link components/movement.md %}#mygameobjectteleporter) · [MyGameObjectRespawner]({% link components/movement.md %}#mygameobjectrespawner)

## [UI and display]({% link components/display.md %})

[MyHUD]({% link components/display.md %}#myhud) · [MyBillboard]({% link components/display.md %}#mybillboard)

## [Particle effects]({% link components/particles.md %})

[MyParticleSystemPlayer]({% link components/particles.md %}#myparticlesystemplayer)

## [Events and logic]({% link components/events.md %})

[MyEventSender]({% link components/events.md %}#myeventsender) · [MyRandomEventSender]({% link components/events.md %}#myrandomeventsender) · [MyLoop]({% link components/events.md %}#myloop) · [MyLogicGate]({% link components/events.md %}#mylogicgate)

## [Testing and debugging]({% link components/testing.md %})

[MyLowFrameRateSimulator]({% link components/testing.md %}#mylowframeratesimulator)
