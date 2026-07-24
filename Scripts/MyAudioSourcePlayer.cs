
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
		if (_hasPlayed && PlayOnlyOnce)
			return;

		_hasPlayed = true;

		if (RestartAudioSourceWhenRetriggered)
		{
			AudioSourceInstance.Stop();
			AudioSourceInstance.Play();
		}
		else if (!AudioSourceInstance.isPlaying)
		{
			AudioSourceInstance.Play();
		}
			
	}

	protected override void OnInit()
	{
	}
}