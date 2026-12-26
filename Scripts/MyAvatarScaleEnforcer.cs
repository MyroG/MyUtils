
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	[AddComponentMenu("MyUtils/Player/MyAvatarScaleEnforcer")]
	public class MyAvatarScaleEnforcer : UdonSharpBehaviour
	{
		public float ScaleInMeters;
		public bool RevertToOriginalScaleWhenDisabled = true;

		private float _initialScale;

		private void OnEnable()
		{
			_initialScale = Networking.LocalPlayer.GetAvatarEyeHeightAsMeters();
			Networking.LocalPlayer.SetAvatarEyeHeightByMeters(ScaleInMeters);
			Networking.LocalPlayer.SetManualAvatarScalingAllowed(false);
		}

		private void OnDisable()
		{
			if (Networking.LocalPlayer == null) return;

			Networking.LocalPlayer.SetManualAvatarScalingAllowed(true);
			if (RevertToOriginalScaleWhenDisabled)
			{
				Networking.LocalPlayer.SetAvatarEyeHeightByMeters(_initialScale);
			}
		}

		public override void OnAvatarChanged(VRCPlayerApi player)
		{
			if (!player.isLocal || !enabled || !gameObject.activeSelf) return;

			_initialScale = Networking.LocalPlayer.GetAvatarEyeHeightAsMeters();
			Networking.LocalPlayer.SetAvatarEyeHeightByMeters(ScaleInMeters);
		}
	}
}
