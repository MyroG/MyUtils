using System.Linq;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	[AddComponentMenu("MyUtils/Objects and Materials/MyMaterialToggle")]
	public class MyMaterialToggle : AMyStatefulAction
	{
		public MeshRenderer Renderer;
		public uint MaterialIndex;
		public Material MaterialOff;
		public Material MaterialOn;

		protected override void Execute(bool state)
		{
			SetState(state);
		}


		private void SetState(bool state)
		{
			if (Renderer == null)
				return;
			Material[] mats = Renderer.materials;

			if (MaterialIndex < 0 || MaterialIndex >= mats.Length)
				return;

			mats[MaterialIndex] = state ? MaterialOn : MaterialOff;
			Renderer.materials = mats;
		}
	}
}
