
using myro.utils;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{

	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public class MyPlayerLauncher : AMyEvents
	{
		public Vector3 Velocity;
		public bool ReplaceVelocity;
		protected override void Execute(EEventName eventName)
		{
			if (Networking.LocalPlayer.IsPlayerGrounded())
			{
				//Fixes an old VRChat bug, where the velocity cannot always be set if the player is grounded
				Networking.LocalPlayer.TeleportTo(Networking.LocalPlayer.GetPosition() + Vector3.up * 0.01f, Networking.LocalPlayer.GetRotation());
			}
			if (ReplaceVelocity)
			{
				Networking.LocalPlayer.SetVelocity(Velocity);
			}
			else
			{
				Networking.LocalPlayer.SetVelocity(Networking.LocalPlayer.GetVelocity() + Velocity);
			}
		}

		protected override void OnInit()
		{

		}
	}
}

