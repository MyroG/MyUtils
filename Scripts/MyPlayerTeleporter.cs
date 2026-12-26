using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace myro.utils
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.NoVariableSync)]
    [AddComponentMenu("MyUtils/Player/MyPlayerTeleporter")]
    public class MyPlayerTeleporter : AMyAction
    {
        public Transform TeleportLocation;

        protected override void Execute()
        {
            VRCPlayerApi player = Networking.LocalPlayer;
            if (!Utilities.IsValid(player) || !Utilities.IsValid(TeleportLocation)) return;
            player.TeleportTo(TeleportLocation.position, TeleportLocation.rotation);
        }
    }
}
