
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using static VRC.SDKBase.VRCPlayerApi;

namespace myro.utils
{
	public enum EAttachTo
	{
		LocalPlayer,
		Owner		
	}

	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public abstract class ABodyAttachment : UdonSharpBehaviour
	{
		public Vector3 OffsetTranslation;
		public float OffsetDistance;
		public bool ScaleToAvatar = true;
		public EAttachTo AttachToPlayer;

		private VRCPlayerApi _player;
		protected Vector3 _originalScale;
		protected float _scaleMultiplier = 1.0f;

		void Start()
		{
			_originalScale = transform.localScale;
			OnInit();
		}

		private void OnEnable()
		{
			_player = Networking.LocalPlayer;
			UpdateScale();
			OnAttacherEnabled();
		}

		private void OnDisable()
		{
			OnAttacherDisabled();
		}

		private void UpdateScale()
		{
#if UNITY_EDITOR
			_scaleMultiplier = 1.0f;
#else
			_scaleMultiplier = _player.GetAvatarEyeHeightAsMeters() / 1.67f;
#endif
		}

		public override void OnAvatarEyeHeightChanged(VRCPlayerApi player, float previousSize)
		{
			if (player.isLocal)
			{
				UpdateScale();
			}
		}

		protected VRCPlayerApi GetPlayer()
		{
			if (AttachToPlayer == EAttachTo.LocalPlayer)
			{
				return Networking.LocalPlayer;
			}
			else
			{
				return Networking.GetOwner(gameObject);
			}
		}

		public abstract Vector3 GetTrackingPosition();
		public abstract Quaternion GetTrackingRotation();
		public abstract void OnInit();

		public abstract void OnAttacherEnabled();
		public abstract void OnAttacherDisabled();
	}
}
