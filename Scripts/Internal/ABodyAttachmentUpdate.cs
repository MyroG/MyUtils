
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public abstract class ABodyAttachmentUpdate : ABodyAttachment
	{
		public override void OnInit()
		{
		}

		public override void OnAttacherEnabled()
		{

		}

		public override void OnAttacherDisabled()
		{

		}

		public override void PostLateUpdate()
		{
			Vector3 bonePosition = GetTrackingPosition();
			Quaternion boneRotation = GetTrackingRotation();

			transform.position = bonePosition + (boneRotation * OffsetTranslation * OffsetDistance * _scaleMultiplier);
			transform.rotation = boneRotation;

			if (ScaleToAvatar)
				transform.localScale = _originalScale * _scaleMultiplier;
		}
	}
}
