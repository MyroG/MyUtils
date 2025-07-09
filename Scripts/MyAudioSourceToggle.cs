
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public class MyAudioSourceToggle : AMyEvents
	{
		public AudioSource AudioSourceInstance;

		private bool _currentState = false;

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
				SetState(!_currentState);
			}
		}

		protected override void OnInit()
		{
			SetState(false);
		}

		private void SetState(bool state)
		{
			if (Utilities.IsValid(AudioSourceInstance))
			{
				AudioSourceInstance.gameObject.SetActive(state);
				AudioSourceInstance.mute = !state;
				_currentState = state;
			} 
		}
	}
}
