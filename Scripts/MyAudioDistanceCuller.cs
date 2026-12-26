
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Rendering;
using VRC.SDKBase;
using VRC.Udon;

[AddComponentMenu("MyUtils/Audio/MyAudioDistanceCuller")]
public class MyAudioDistanceCuller : UdonSharpBehaviour
{
	private AudioSource _audioSource;
	private VRCPlayerApi _localPlayer;
    void Start()
    {
		_audioSource = GetComponent<AudioSource>();

		if (_audioSource != null )
			_Loop();
    }

	public void _Loop()
	{
		if (Vector3.Distance(VRCCameraSettings.ScreenCamera.Position, gameObject.transform.position) > _audioSource.maxDistance*2.0f)
		{
			if (_audioSource.isPlaying )
			{
				_audioSource.Stop();
			}
		}
		else
		{
			if (!_audioSource.isPlaying)
			{ 
				_audioSource.Play();
			}
		}

		SendCustomEventDelayedSeconds(nameof(_Loop), 0.5f);
	}
}
