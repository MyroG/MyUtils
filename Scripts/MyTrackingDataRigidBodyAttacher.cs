
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using static VRC.SDKBase.VRCPlayerApi;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public class MyTrackingDataRigidBodyAttacher : ABodyAttachmentFixedUpdate
	{
		public TrackingDataType AttachToBone;

		public override Vector3 GetTrackingPosition()
		{
			return _player.GetTrackingData(AttachToBone).position;
		}

		public override Quaternion GetTrackingRotation()
		{
			return _player.GetTrackingData(AttachToBone).rotation;
		}
	}
}
