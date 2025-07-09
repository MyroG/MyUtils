
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public class MyGameObjectSwitcher : AMyEvents
	{
		public bool GameObject1OnByDefault;
		public GameObject GameObject1;
		public GameObject GameObject2;

		protected override void Execute(EEventName eventName)
		{
			SetState(!GameObject1.activeSelf);
		}

		protected override void OnInit()
		{
			SetState(GameObject1OnByDefault);
		}

		private void SetState(bool state)
		{
			GameObject1.SetActive(state);
			GameObject2.SetActive(!state);
		}
	}
}
