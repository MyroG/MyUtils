
using myro.utils;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class MyAudioSourcePlayer : AMyEvents
{
	public AudioSource AudioSourceInstance;

	protected override void Execute(EEventName eventName)
	{
		if (eventName != EEventName.OnPlayerTriggerExit)
		{
			Debug.Log("Hey2");
			if (AudioSourceInstance.isPlaying)
				AudioSourceInstance.Stop();
			AudioSourceInstance.Play();
		}
	}

	protected override void OnInit()
	{
	}
}