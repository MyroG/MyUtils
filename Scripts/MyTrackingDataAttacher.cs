
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using static VRC.SDKBase.VRCPlayerApi;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	[AddComponentMenu("MyUtils/Attachment and Positioning/MyTrackingDataAttacher")]
	public class MyTrackingDataAttacher : ABodyAttachmentUpdate
	{
		public TrackingDataType AttachToBone;

		public override Vector3 GetTrackingPosition()
		{
			return GetPlayer().GetTrackingData(AttachToBone).position;
		}

		public override Quaternion GetTrackingRotation()
		{
			return GetPlayer().GetTrackingData(AttachToBone).rotation;
		}
	}
}
