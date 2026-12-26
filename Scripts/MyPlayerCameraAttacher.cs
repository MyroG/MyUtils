
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Rendering;
using VRC.SDKBase;
using VRC.Udon;
using static VRC.SDKBase.VRCPlayerApi;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	[AddComponentMenu("MyUtils/Attachment and Positioning/MyPlayerCameraAttacher")]
	public class MyPlayerCameraAttacher : ABodyAttachmentUpdate
	{
		public override Vector3 GetTrackingPosition()
		{
			return VRCCameraSettings.ScreenCamera.Position;
		}

		public override Quaternion GetTrackingRotation()
		{
			return VRCCameraSettings.ScreenCamera.Rotation;
		}
	}
}