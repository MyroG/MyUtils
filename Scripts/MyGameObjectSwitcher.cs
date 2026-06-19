
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public class MyGameObjectSwitcher : AMyEvents
	{
		public bool State1ByDefault;
		public GameObject GameObject1;
		public GameObject GameObject2;

		protected override void Execute(bool state)
		{
			SetState(state);
		}

		protected override void OnInit()
		{
			SetBoolState(!State1ByDefault);
		}

		private void SetState(bool state)
		{
			GameObject1.SetActive(!state);
			GameObject2.SetActive(state);
		}
	}
}
