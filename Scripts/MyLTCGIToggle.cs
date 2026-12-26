
using myro.utils;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{

	[AddComponentMenu("MyUtils/Objects and Materials/MyLTCGIToggle")]
	public class MyLTCGIToggle : AMyStatefulAction
	{
#if LTCGI
		public LTCGI_UdonAdapter LTCGI_ControllerInstance;

		protected override void Execute(bool state)
		{
			if (LTCGI_ControllerInstance)
				LTCGI_ControllerInstance._SetGlobalState(state);
		}
#endif
	}
}

