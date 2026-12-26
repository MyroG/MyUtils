
using Newtonsoft.Json.Linq;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public enum EAudioSourceAttachmentMode
	{
		LocalPlayer,
		Owner,
		ThisGameObject
	}
	/// <summary>
	/// This script can be used to adjust the volume and the pitch of an audio source based on the speed of the player
	/// </summary>
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	[AddComponentMenu("MyUtils/Audio/MyAudioSpeedAdjuster")]
	public class MyAudioSpeedAdjuster : UdonSharpBehaviour
	{
		public AudioSource AudioSourceReference;
		public EAudioSourceAttachmentMode AttachmentMode = EAudioSourceAttachmentMode.LocalPlayer;
		public float MinVolume;
		public float MaxVolume;
		public float MinPitch;
		public float MaxPitch;
		public float MinVelocity;
		public float MaxVelocity;
		public float AudioSmootheningSpeed = 1.0f;

		private Vector3 _previousPosition;

		private void OnEnable()
		{
			AudioSourceReference.volume = 0;
		}

		private float SmoothFloat(float destination, float currentValue)
		{
			return Mathf.MoveTowards(currentValue, destination, Time.deltaTime * AudioSmootheningSpeed);
		}

		private Vector3 GetPosition()
		{
			if (AttachmentMode == EAudioSourceAttachmentMode.LocalPlayer)
			{
				return Networking.LocalPlayer.GetPosition();
			}
			else if (AttachmentMode == EAudioSourceAttachmentMode.Owner)
			{
				return Networking.GetOwner(gameObject).GetPosition();
			}
			else
			{
				return gameObject.transform.position;
			}
		}

		void Update()
		{
			if (!AudioSourceReference || !Utilities.IsValid(Networking.LocalPlayer)) return;

			Vector3 pos = GetPosition();
			float lerp = Mathf.InverseLerp(
				MinVelocity,
				MaxVelocity,
				((pos - _previousPosition) / Time.deltaTime).magnitude
			);
			_previousPosition = pos;

			AudioSourceReference.volume = SmoothFloat(Mathf.Lerp(MinVolume, MaxVolume, lerp), AudioSourceReference.volume);
			AudioSourceReference.pitch = SmoothFloat(Mathf.Lerp(MinPitch, MaxPitch, lerp), AudioSourceReference.pitch);

			//To ensure the audio source doesn't play when the volume == 0, this can cause significant audio issues inside VRC
			if (AudioSourceReference.volume == 0)
			{
				AudioSourceReference.Stop();
			}
			else if (!AudioSourceReference.isPlaying)
			{
				AudioSourceReference.Play();
			}
		}
	}
}
