
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using static VRC.SDKBase.VRCPlayerApi;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	[AddComponentMenu("MyUtils/Attachment and Positioning/MyRigidBodyBoneAttacher")]
	public class MyRigidBodyBoneAttacher : ABodyAttachmentFixedUpdate
	{
		public HumanBodyBones BoneA;
		public HumanBodyBones BoneB;
		public float Lerp;

		public override Vector3 GetTrackingPosition()
		{
			VRCPlayerApi player = GetPlayer();
			Vector3 bonePositionA = player.GetBonePosition(BoneA);
			Vector3 bonePositionB = player.GetBonePosition(BoneB);

			Vector3 position;
			if (bonePositionA == Vector3.zero && bonePositionB == Vector3.zero)
			{
				position = Vector3.zero;
			}
			else if (bonePositionA == Vector3.zero)
			{
				position = bonePositionB;
			}
			else if (bonePositionB == Vector3.zero)
			{
				position = bonePositionA;
			}
			else
			{
				position = Vector3.Lerp(bonePositionA, bonePositionB, Lerp);
			}
			return position;
		}

		public override Quaternion GetTrackingRotation()
		{
			VRCPlayerApi player = GetPlayer();
			Quaternion boneQuaternionA = player.GetBoneRotation(BoneA);
			Quaternion boneQuaternionB = player.GetBoneRotation(BoneB);

			Quaternion quaternion;
			if (boneQuaternionA == Quaternion.identity && boneQuaternionB == Quaternion.identity)
			{
				quaternion = Quaternion.identity;
			}
			else if (boneQuaternionA == Quaternion.identity)
			{
				quaternion = boneQuaternionB;
			}
			else if (boneQuaternionB == Quaternion.identity)
			{
				quaternion = boneQuaternionA;
			}
			else
			{
				quaternion = Quaternion.Lerp(boneQuaternionA, boneQuaternionB, Lerp);
			}
			return quaternion;
		}
	}
}
