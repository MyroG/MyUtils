
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public class MyEventSender : AMyEvents
	{
		public GameObject BehaviourObject;
		public string EventName;

		protected override void Execute(bool state)
		{
			UdonBehaviour[] behaviours = BehaviourObject.GetComponents<UdonBehaviour>();

			foreach(UdonBehaviour behaviour in behaviours)
			{
				behaviour.SendCustomEvent(EventName);
			}
		}
	}
}
