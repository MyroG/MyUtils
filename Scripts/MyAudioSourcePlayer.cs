
using myro.utils;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[AddComponentMenu("MyUtils/Audio/MyAudioSourcePlayer")]
public class MyAudioSourcePlayer : AMyStatefulAction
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

		if (state)
		{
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
		else
		{
			AudioSourceInstance.Stop();
		}
	}

	public override void ResetState()
	{
		_hasPlayed = false;
	}
}