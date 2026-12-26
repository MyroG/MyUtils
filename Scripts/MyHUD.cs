
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Rendering;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
[AddComponentMenu("MyUtils/UI and Display/MyHUD")]
public class MyHUD : UdonSharpBehaviour
{
	public float Distance = 0.5f;
	private VRCPlayerApi _localPlayer;

	void Start()
    {
		_localPlayer = Networking.LocalPlayer;
	}

	public override void PostLateUpdate()
	{
		

		Quaternion headRot = VRCCameraSettings.ScreenCamera.Rotation;
		Vector3 headPos = VRCCameraSettings.ScreenCamera.Position;

		gameObject.transform.position = (headPos + headRot * Vector3.forward * Distance);
		gameObject.transform.LookAt(headPos);
		gameObject.transform.forward = -gameObject.transform.forward;
	}
}
