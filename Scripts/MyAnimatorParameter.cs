using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace myro.utils
{
    public enum EAnimatorParameterType { Bool, Integer, Float }

    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class MyAnimatorParameter : AMyStatefulAction
    {
        public Animator AnimatorReference;
        public string ParameterName;
        public EAnimatorParameterType ParameterType;
        public float OffValue;
        public float OnValue = 1f;

        protected override void Execute(bool state)
        {
            if (!Utilities.IsValid(AnimatorReference) || string.IsNullOrEmpty(ParameterName)) return;
            float value = state ? OnValue : OffValue;
            switch (ParameterType)
            {
                case EAnimatorParameterType.Bool:
                    AnimatorReference.SetBool(ParameterName, state);
                    break;
                case EAnimatorParameterType.Integer:
                    AnimatorReference.SetInteger(ParameterName, (int)value);
                    break;
                case EAnimatorParameterType.Float:
                    AnimatorReference.SetFloat(ParameterName, value);
                    break;
            }
        }
    }
}
