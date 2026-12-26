
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[AddComponentMenu("MyUtils/Audio/My2DAudioDistanceAdjuster")]
public class My2DAudioDistanceAdjuster : UdonSharpBehaviour
{
	public AudioSource source;

	public float minDistance = 2f;   // full volume
	public float maxDistance = 20f;  // silent
	public float maxVolume = 1f;

	public float minPitch = 1f;
	public float maxPitch = 1.6f;

	void Update()
	{
		float d = Vector3.Distance(Networking.LocalPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).position, source.transform.position);

		float t = Mathf.InverseLerp(maxDistance, minDistance, d);
		source.volume = Mathf.Clamp01(t) * maxVolume;
		source.pitch = Mathf.Lerp(minPitch, maxPitch, t);
	}
}
