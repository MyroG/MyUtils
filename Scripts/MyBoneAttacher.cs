
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using static VRC.SDKBase.VRCPlayerApi;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	[AddComponentMenu("MyUtils/Attachment and Positioning/MyBoneAttacher")]
	public class MyBoneAttacher : ABodyAttachmentUpdate
	{
		public HumanBodyBones AttachToBone;
		public HumanBodyBones FallbackBone;

		public override Vector3 GetTrackingPosition()
		{
			VRCPlayerApi player = GetPlayer();
			Vector3 bonePosition = player.GetBonePosition(AttachToBone);
			if (bonePosition == Vector3.zero)
			{
				return player.GetBonePosition(FallbackBone);
			}
			return bonePosition;
		}

		public override Quaternion GetTrackingRotation()
		{
			VRCPlayerApi player = GetPlayer();

			Quaternion boneRotation = player.GetBoneRotation(AttachToBone);
			if (boneRotation == Quaternion.identity)
			{
				boneRotation = player.GetBoneRotation(FallbackBone);
			}
			return boneRotation;
		}
	}
}
