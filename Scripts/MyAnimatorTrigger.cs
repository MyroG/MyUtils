
using myro.utils;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public enum EAnimatorVariableType
	{
		Integer,
		Float,
		Trigger
	}

	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public class MyAnimatorTrigger : AMyEvents
	{
		public Animator AnimatorReference;
		public string ParameterName;
		public float ParameterValue;
		public EAnimatorVariableType ParameterType;

		protected override void Execute(EEventName eventName)
		{
			if (ParameterType == EAnimatorVariableType.Integer)
			{
				AnimatorReference.SetInteger(ParameterName, (int)ParameterValue);
			}
			else if (ParameterType == EAnimatorVariableType.Float)
			{
				AnimatorReference.SetFloat(ParameterName, ParameterValue);
			}
			else if (ParameterType == EAnimatorVariableType.Trigger)
			{
				AnimatorReference.SetTrigger(ParameterName);
			}
		}

		protected override void OnInit()
		{

		}
	}
}