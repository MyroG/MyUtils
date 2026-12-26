
using myro.utils;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[AddComponentMenu("MyUtils/Audio/MyAudioLowPassFilterToggle")]
public class MyAudioLowPassFilterToggle : AMyStatefulAction
{
	public AudioLowPassFilter LowPass;

	protected override void Execute(bool state)
	{
		LowPass.enabled = state;
	}
}
