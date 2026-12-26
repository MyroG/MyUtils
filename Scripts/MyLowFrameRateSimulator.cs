
using System.Diagnostics;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	[AddComponentMenu("MyUtils/Testing and Debugging/MyLowFrameRateSimulator")]
	public class MyLowFrameRateSimulator : UdonSharpBehaviour
	{
		public int MaxFramerate;

		private float GetSeconds()
		{
			return (float)Stopwatch.GetTimestamp() / (float)Stopwatch.Frequency;
		}

		private void Update()
		{
			if (MaxFramerate <= 1)
				return;
			float startTime = GetSeconds();
			float delta = 1.0f / MaxFramerate;
			while (startTime + delta > GetSeconds())
			{

			}
		}
	}
}
