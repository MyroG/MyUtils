
using myro.utils;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{

	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public class MyLTCGIToggle : AMyEvents
	{
		public EDefaultState DefaultState;
		public LTCGI_UdonAdapter LTCGI_ControllerInstance;

		protected override void Execute(EEventName eventName)
		{
			if (eventName == EEventName.OnPlayerTriggerEnter)
			{
				SetState(true);
			}
			else if (eventName == EEventName.OnPlayerTriggerExit)
			{
				SetState(false);
			}
			else
			{
				if (LTCGI_ControllerInstance)
					SetState(!LTCGI_ControllerInstance._GetGlobalState());
			}
		}

		protected override void OnInit()
		{
			
		}

		//LTCGI needs to be toggled later
		protected override void OnInitLate()
		{
			if (DefaultState == EDefaultState.OnByDefault)
			{
				SetState(true);
			}
			else if (DefaultState == EDefaultState.OffByDefault)
			{
				SetState(false);
			}
		}

		private void SetState(bool enabled)
		{
			Debug.Log($"SetState {enabled}");
			if (LTCGI_ControllerInstance)
				LTCGI_ControllerInstance._SetGlobalState(enabled);
		}
	}
}

