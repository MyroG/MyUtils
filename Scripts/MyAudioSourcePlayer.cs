
using myro.utils;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class MyAudioSourcePlayer : AMyEvents
{
	public AudioSource AudioSourceInstance;
	public bool RestartAudioSourceWhenRetriggered = true;
	protected override void Execute(EEventName eventName)
	{
		if (eventName != EEventName.OnPlayerTriggerExit)
		{
			if (!AudioSourceInstance.isPlaying || RestartAudioSourceWhenRetriggered)
				AudioSourceInstance.Play();
		}
	}

	protected override void OnInit()
	{
	}
}