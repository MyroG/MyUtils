
using Newtonsoft.Json.Linq;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	/// <summary>
	/// This script can be used to adjust the volume and the pitch of an audio source based on the speed of the player
	/// </summary>
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public class MySpeedSoundAdjuster : UdonSharpBehaviour
	{
		public AudioSource AudioSourceReference;

		public float MinVolume;
		public float MaxVolume;
		public float MinPitch;
		public float MaxPitch;
		public float MinVelocity;
		public float MaxVelocity;

		private Vector3 _previousPosition;
		private const float INTERPOLATION_SPEED = 1.0f;

		private float SmoothFloat(float destination, float currentValue)
		{
			return Mathf.MoveTowards(currentValue, destination, Time.deltaTime * INTERPOLATION_SPEED);
		}

		void Update()
		{
			if (!AudioSourceReference) return;

			float lerp = Mathf.InverseLerp(
				MinVelocity,
				MaxVelocity,
				((Networking.LocalPlayer.GetPosition() - _previousPosition) / Time.deltaTime).magnitude
			);
			_previousPosition = Networking.LocalPlayer.GetPosition();

			AudioSourceReference.volume = SmoothFloat(Mathf.Lerp(MinVolume, MaxVolume, lerp), AudioSourceReference.volume);
			AudioSourceReference.pitch = SmoothFloat(Mathf.Lerp(MinPitch, MaxPitch, lerp), AudioSourceReference.pitch);
		}
	}
}
