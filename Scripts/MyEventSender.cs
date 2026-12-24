using UdonSharp;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.NoVariableSync)]
    public class MyEventSender : AMyAction
    {
        public UdonBehaviour[] Targets;
        public string EventName = "Trigger";

        protected override void Execute()
        {
            if (Targets == null || string.IsNullOrEmpty(EventName)) return;
            foreach (UdonBehaviour target in Targets)
                if (Utilities.IsValid(target)) target.SendCustomEvent(EventName);
        }
    }
}
