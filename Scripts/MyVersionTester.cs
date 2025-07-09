
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public class MyVersionTester : UdonSharpBehaviour
	{
		public int Version;

		[UdonSynced]
		private int _syncedVersion;
		void Start()
		{
			if (Networking.IsMaster)
			{
				_syncedVersion = Version;
				RequestSerialization();
			}
		}

		public override void OnDeserialization()
		{
			if (_syncedVersion != Version)
			{

			}
		}
	}
}
