
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public class MyAudioSourceToggle : AMyStatefulAction
	{
		public AudioSource AudioSourceInstance;

		protected override void Execute(bool state)
		{
			if (Utilities.IsValid(AudioSourceInstance))
			{
				AudioSourceInstance.gameObject.SetActive(state);
				AudioSourceInstance.mute = !state;
			}
		}
	}
}
