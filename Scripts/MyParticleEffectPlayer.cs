
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public class MyParticleEffectPlayer : AMyEvents
	{
		public ParticleSystem ParticleSystem;

		public bool PlaceParticleSystemOnPlayer = false;
		public Transform PositionOverride;
		protected override void ExecuteOnPlayer(EEventName eventName, VRCPlayerApi player)
		{
			if (PlaceParticleSystemOnPlayer)
			{
				ParticleSystem.transform.position = player.GetPosition();
			}
			else if (PositionOverride != null)
			{
				ParticleSystem.transform.position = PositionOverride.position;
			}

			ParticleSystem.Play();
		}
	}
}
