
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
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
		

		Quaternion headRot = _localPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).rotation;
		Vector3 headPos = _localPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).position;

		gameObject.transform.position = (headPos + headRot * Vector3.forward * Distance);
		gameObject.transform.LookAt(headPos);
		gameObject.transform.forward = -gameObject.transform.forward;
	}
}
