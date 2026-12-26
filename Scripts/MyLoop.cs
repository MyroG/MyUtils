using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using VRC.Udon.Common.Enums;

namespace myro.utils
{
	public enum ELoopUnit { Seconds, Frames }

	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	[AddComponentMenu("MyUtils/Events and Logic/MyLoop")]
	public class MyLoop : UdonSharpBehaviour
	{
		public GameObject[] Targets;
		public string EventName = "Trigger";
		public ELoopUnit Unit;
		public EventTiming EventTiming = EventTiming.Update;
		[Min(0.001f), Tooltip("Time between events.")]
		public float Interval = 1f;

		private bool _pending;

		private void OnEnable()
		{
			ScheduleNext();
		}

		private void ScheduleNext()
		{
			if (_pending || !enabled || !gameObject.activeInHierarchy) return;

			_pending = true;

			if (Unit == ELoopUnit.Frames)
				SendCustomEventDelayedFrames(nameof(_Tick), Mathf.Max(1, Mathf.CeilToInt(Interval)), EventTiming);
			else
				SendCustomEventDelayedSeconds(nameof(_Tick), Mathf.Max(0.001f, Interval), EventTiming);
		}

		public void _Tick()
		{
			_pending = false;
			if (!enabled || !gameObject.activeInHierarchy)
				return;

			if (Targets != null && !string.IsNullOrEmpty(EventName))
			{
				foreach (GameObject target in Targets)
				{
					if (!Utilities.IsValid(target))
						continue;

					UdonBehaviour[] behaviours = target.GetComponents<UdonBehaviour>();
					foreach (UdonBehaviour behaviour in behaviours)
					{
						if (Utilities.IsValid(behaviour))
							behaviour.SendCustomEvent(EventName);
					}
				}
			}

			ScheduleNext();
		}
	}
}
