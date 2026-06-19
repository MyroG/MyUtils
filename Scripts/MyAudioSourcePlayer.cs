
using myro.utils;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class MyAudioSourcePlayer : AMyEvents
{
	public AudioSource AudioSourceInstance;
	public bool RestartAudioSourceWhenRetriggered = true;
	public bool PlayOnlyOnce = false;

	private bool _hasPlayed = false;
	protected override void Execute(bool state)
	{
		if (_hasPlayed)
			return;

		if (!AudioSourceInstance.isPlaying || RestartAudioSourceWhenRetriggered)
		{
			if (PlayOnlyOnce)
			{
				_hasPlayed = true;
			}
			AudioSourceInstance.Play();
		}
			
	}

	protected override void OnInit()
	{
	}
}