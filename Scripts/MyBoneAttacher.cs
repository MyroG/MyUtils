
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using static VRC.SDKBase.VRCPlayerApi;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public class MyBoneAttacher : ABodyAttachmentUpdate
	{
		public HumanBodyBones AttachToBone;
		public HumanBodyBones FallbackBone;

		public override Vector3 GetTrackingPosition()
		{
			Vector3 bonePosition = _player.GetBonePosition(AttachToBone);
			if (bonePosition == Vector3.zero)
			{
				return _player.GetBonePosition(FallbackBone);
			}
			return bonePosition;
		}

		public override Quaternion GetTrackingRotation()
		{
			Quaternion boneRotation = _player.GetBoneRotation(AttachToBone);
			if (boneRotation == Quaternion.identity)
			{
				boneRotation = _player.GetBoneRotation(FallbackBone);
			}
			return boneRotation;
		}
	}
}
