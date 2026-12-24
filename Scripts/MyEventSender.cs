using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public enum EEventDelay { NoDelay, Seconds, Frames }

	public class MyEventSender : AMyAction
	{
		public GameObject[] Targets;
		public string EventName = "Trigger";
		public EEventDelay Delay;
		[Min(0f)] public float DelayAmount;

		private void SendEventTo(GameObject behaviourObject)
		{
			if (!Utilities.IsValid(behaviourObject))
				return;

			UdonBehaviour[] behaviours = behaviourObject.GetComponents<UdonBehaviour>();

			foreach (UdonBehaviour behaviour in behaviours)
			{
				if (Delay == EEventDelay.Seconds && DelayAmount > 0f)
					behaviour.SendCustomEventDelayedSeconds(EventName, DelayAmount);
				else if (Delay == EEventDelay.Frames && DelayAmount > 0f)
					behaviour.SendCustomEventDelayedFrames(EventName, Mathf.CeilToInt(DelayAmount));
				else
					behaviour.SendCustomEvent(EventName);
			}
		}
		
		protected override void Execute()
		{
			if (Targets == null || string.IsNullOrEmpty(EventName)) return;
			foreach (GameObject target in Targets)
			{
				SendEventTo(target);
			}
		}
	}
}
