---
layout: default
title: Attachment and positioning
parent: Script reference
nav_order: 4
---

# Attachment and positioning

[MyGameObjectAttacher](#mygameobjectattacher) · [MyGameObjectToPathAttacher](#mygameobjecttopathattacher) · [MyBoneAttacher](#myboneattacher) · [MyRigidBodyBoneAttacher](#myrigidbodyboneattacher) · [MyTrackingDataAttacher](#mytrackingdataattacher) · [MyTrackingDataRigidBodyAttacher](#mytrackingdatarigidbodyattacher) · [MyPlayerCameraAttacher](#myplayercameraattacher)

## [MyGameObjectAttacher](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyGameObjectAttacher.cs)

Moves this GameObject with another Transform every frame while keeping its own rotation.

- **Attach To** — The Transform to follow.
- **Global Offset** — A world-space offset. Use `(0, 1, 0)` to stay one metre above the target even when it tilts.

## [MyGameObjectToPathAttacher](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyGameObjectToPathAttacher.cs)

Places objects along a path near the local player's head. For example, line up markers along a river and move an ambience source to the closest point on the riverbank.

- **Transform List** — Assign at least two markers in path order. Each consecutive pair forms a straight segment.
- **Game Objects** — The first object follows the nearest point across all segments. The next follows the next closest segment, and so on. Equal distances share one entry. Objects without a matching entry stay where they are.
- **Speed** — Maximum movement in metres per second. Zero or a negative value snaps to the new position immediately.

## Shared player attachment settings

The five components below follow a player or camera. Put the component on the object you want to move.

- **Attach To Player** — Choose **Local Player** for the person viewing the world or **Owner** for the owner of the attached GameObject. The camera component always follows the local screen camera.
- **Offset Translation** — A vector in the tracked point's local axes. For example, `(0, 0, 1)` points forward.
- **Offset Distance** — Multiplies that vector. Use `0` to sit directly on the tracked point. A zero vector also gives no offset.
- **Scale To Avatar** — Scales the object's original size with the local player's eye height. The offset always scales with eye height, even with this option off or **Owner** selected. The reference height is 1.67 metres. In the Unity Editor the multiplier stays at 1.

Both Rigidbody variants require a Rigidbody on the same GameObject. They disable gravity, make the body non-kinematic and drive it with velocity during physics updates. A tracked position of `(0, 0, 0)` deactivates the GameObject.

## [MyBoneAttacher](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyBoneAttacher.cs)

Follows a humanoid avatar bone's position and rotation. Use this for a prop that should follow the animated avatar, such as a badge on the chest.

- **Attach To Bone** — The preferred bone.
- **Fallback Bone** — An alternative if the preferred bone returns a zero position or identity rotation. The component checks position and rotation separately.

### Public API

Call these methods from UdonSharp to read the pose of the selected bone, using the fallback when needed. A custom event cannot return the result.

- `GetTrackingPosition()` returns the world position as a `Vector3` before applying the attachment offset.
- `GetTrackingRotation()` returns the world rotation as a `Quaternion`.

## [MyRigidBodyBoneAttacher](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyRigidBodyBoneAttacher.cs)

Drives a Rigidbody between two avatar bones. For a forearm collider, choose the lower arm and hand and set **Lerp** to `0.5`.

- **Bone A** and **Bone B** — The two endpoints. If only one bone supplies a usable position, the object follows that bone.
- **Lerp** — Blends position and rotation. Use `0` for A, `1` for B or a value between them.

### Public API

Call these methods from UdonSharp to read the pose of the point blended between **Bone A** and **Bone B**. A custom event cannot return the result.

- `GetTrackingPosition()` returns the world position as a `Vector3` before applying the attachment offset.
- `GetTrackingRotation()` returns the world rotation as a `Quaternion`.
- `GetLastVelocity()` returns the last velocity estimate from the attached object’s movement as a `Vector3`.

## [MyTrackingDataAttacher](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyTrackingDataAttacher.cs)

Follows a VRChat tracking point directly. Use it for a hand menu that should follow the player's tracked hand.

- **Attach To Bone** — Select a tracking point such as **Head**, **Left Hand** or **Right Hand**. This field uses VRChat tracking data.

### Public API

Call these methods from UdonSharp to read the pose of the selected tracking point. A custom event cannot return the result.

- `GetTrackingPosition()` returns the world position as a `Vector3` before applying the attachment offset.
- `GetTrackingRotation()` returns the world rotation as a `Quaternion`.

## [MyTrackingDataRigidBodyAttacher](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyTrackingDataRigidBodyAttacher.cs)

Drives a Rigidbody towards a VRChat tracking point during physics updates. For example, put this on a collider that follows a tracked hand.

- **Attach To Bone** — Select the tracking point that supplies position and rotation. Choose **Right Hand** for a right-hand collider.

### Public API

Call these methods from UdonSharp to read the pose of the selected tracking point. A custom event cannot return the result.

- `GetTrackingPosition()` returns the world position as a `Vector3` before applying the attachment offset.
- `GetTrackingRotation()` returns the world rotation as a `Quaternion`.
- `GetLastVelocity()` returns the last velocity estimate from the attached object’s movement as a `Vector3`.

## [MyPlayerCameraAttacher](https://github.com/MyroG/MyUtils/blob/master/Scripts/MyPlayerCameraAttacher.cs)

Follows the local screen camera's position and rotation. The inherited **Attach To Player** setting has no effect on this component.

For an object half a metre in front of the camera at the reference eye height, set **Offset Translation** to `(0, 0, 1)` and **Offset Distance** to `0.5`. For a fixed distance across avatar sizes, see [MyHUD]({% link components/display.md %}#myhud).

### Public API

Call these methods from UdonSharp to read the pose of the local screen camera. A custom event cannot return the result.

- `GetTrackingPosition()` returns the world position as a `Vector3` before applying the attachment offset.
- `GetTrackingRotation()` returns the world rotation as a `Quaternion`.
