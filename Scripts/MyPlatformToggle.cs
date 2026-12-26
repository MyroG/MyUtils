
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public enum EVR
	{
		Yes,
		No,
		DoesntMatter
	}

	public enum EPlatform
	{
		PC,
		Mobile,
		DoesntMatter
	}

	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	[AddComponentMenu("MyUtils/Objects and Materials/MyPlatformToggle")]
	public class MyPlatformToggle : UdonSharpBehaviour
	{
		public EVR IsVR;
		public EPlatform Platform;

		void OnEnable()
		{
#if UNITY_ANDROID
			EPlatform localPlayerPlatform = EPlatform.Mobile;
#else
			EPlatform localPlayerPlatform = EPlatform.PC;
#endif
			EVR localPlayerIsVR = Networking.LocalPlayer.IsUserInVR() ? EVR.Yes : EVR.No;

			gameObject.SetActive((Platform == localPlayerPlatform || Platform == EPlatform.DoesntMatter)
								&& (localPlayerIsVR == IsVR || IsVR == EVR.DoesntMatter));
		}
	}
}
