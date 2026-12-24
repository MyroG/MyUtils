
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public class MyParticleEffectPlayer : AMyAction
	{
		public ParticleSystem ParticleSystem;

		public bool PlaceParticleSystemOnPlayer = false;
		public Transform PositionOverride;
		protected override void Execute()
		{
			if (PlaceParticleSystemOnPlayer)
			{
				ParticleSystem.transform.position = Networking.LocalPlayer.GetPosition();
			}
			else if (PositionOverride != null)
			{
				ParticleSystem.transform.position = PositionOverride.position;
			}

			ParticleSystem.Play();
		}
	}
}
