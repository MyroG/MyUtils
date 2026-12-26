using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace myro.utils
{
	[AddComponentMenu("MyUtils/Player/MyLocalPlayerTeleporter")]
	public class MyLocalPlayerTeleporter : AMyStatefulAction
	{
		public Transform TeleportLocation;
		public bool KeepMomentum = true;

		[Tooltip("After the local player teleported, you can execute an event if needed, you can set the event below")]
		public UdonSharpBehaviour Behaviour;
		public string EventString;

		protected override void Execute(bool state)
		{
			Networking.LocalPlayer.TeleportTo(TeleportLocation.position, TeleportLocation.rotation);
			if (!KeepMomentum)
			{
				Networking.LocalPlayer.SetVelocity(Vector3.zero);
			}
			if (Behaviour)
			{
				Behaviour.SendCustomEvent(EventString);
			}
		}
	}
}
