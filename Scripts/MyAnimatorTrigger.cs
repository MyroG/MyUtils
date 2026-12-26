using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace myro.utils
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.NoVariableSync)]
    [AddComponentMenu("MyUtils/Animation/MyAnimatorTrigger")]
    public class MyAnimatorTrigger : AMyAction
    {
        public Animator AnimatorReference;
        public string ParameterName;

        protected override void Execute()
        {
            if (Utilities.IsValid(AnimatorReference) && !string.IsNullOrEmpty(ParameterName))
                AnimatorReference.SetTrigger(ParameterName);
        }
    }
}
