using UnityEngine;

namespace myro.utils
{
	[AddComponentMenu("MyUtils/Events and Logic/MyEventSender")]
	public class MyEventSender : AMyEventSender
	{
		[Tooltip("Roll once per trigger before scheduling any events.")]
		public bool Randomize;
		[Range(0f, 100f)] public float Probability = 50f;

		protected override void Execute()
		{
			if (Targets == null || Targets.Length == 0 || string.IsNullOrEmpty(EventName)) return;

			if (!Randomize || Probability >= 100f || Random.value * 100f < Probability)
			{
				foreach (GameObject target in Targets)
					SendEventTo(target);
			}
		}
	}
}
