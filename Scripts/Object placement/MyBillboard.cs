
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	[AddComponentMenu("MyUtils/UI and Display/MyBillboard")]
	public class MyBillboard : UdonSharpBehaviour
	{
		public float ScaleOrigin;
		public float MinScale;
		public float MaxScale;
		public bool IsGlobalScale = false;

		private VRCPlayerApi _localPlayer;

		void Start()
		{
			_localPlayer = Networking.LocalPlayer;
		}

		public override void PostLateUpdate()
		{
			if (!Utilities.IsValid(_localPlayer))
				return;

			Vector3 headPos = _localPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).position;
			Vector3 newScale = Vector3.one * Mathf.Clamp(Vector3.Distance(headPos, transform.position), MinScale, MaxScale) * ScaleOrigin;

			if (IsGlobalScale)
			{
				Transform savedParent = transform.parent;
				transform.parent = null;
				transform.localScale = newScale;
				transform.parent = savedParent;
			}
			else
			{
				transform.localScale = newScale;
			}
			transform.LookAt(headPos);
			transform.forward = -transform.forward;
		}
	}
}
