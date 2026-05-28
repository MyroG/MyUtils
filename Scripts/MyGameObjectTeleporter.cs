
using myro.utils;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class MyGameObjectTeleporter : AMyEvents
{
	public Transform TeleportLocation;
	public GameObject GameObjectToTeleport;

	protected override void Execute(bool state)
	{
		GameObjectToTeleport.transform.position = TeleportLocation.position;
		GameObjectToTeleport.transform.rotation = TeleportLocation.rotation;
	}
}
