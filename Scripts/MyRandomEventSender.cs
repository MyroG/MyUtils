using UnityEngine;
using VRC.SDKBase;

namespace myro.utils
{
	[AddComponentMenu("MyUtils/Events and Logic/MyRandomEventSender")]
	public class MyRandomEventSender : AMyEventSender
	{
		protected override void Execute()
		{
			if (Targets == null || Targets.Length == 0 || string.IsNullOrEmpty(EventName)) return;

			// Give every assigned slot equal odds without allocating a temporary list.
			int count = 0;
			foreach (GameObject target in Targets)
				if (Utilities.IsValid(target)) count++;

			if (count == 0) return;
			int index = Random.Range(0, count);
			foreach (GameObject target in Targets)
			{
				if (!Utilities.IsValid(target)) continue;
				if (index == 0)
				{
					SendEventTo(target);
					return;
				}
				index--;
			}
		}
	}
}
