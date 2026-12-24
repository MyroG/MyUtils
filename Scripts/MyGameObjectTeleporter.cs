using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace myro.utils
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.NoVariableSync)]
    public class MyGameObjectTeleporter : AMyAction
    {
        public Transform TeleportLocation;
        public GameObject GameObjectToTeleport;

        protected override void Execute()
        {
            if (!Utilities.IsValid(TeleportLocation) || !Utilities.IsValid(GameObjectToTeleport)) return;
            GameObjectToTeleport.transform.position = TeleportLocation.position;
            GameObjectToTeleport.transform.rotation = TeleportLocation.rotation;
        }
    }
}
