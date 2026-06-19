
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
		Trigger,
		Bool
	}

	public class MyAnimatorTrigger : AMyEvents
	{
		public Animator AnimatorReference;
		public string ParameterName;
		public float ParameterValue;
		public float ParameterDefaultValue;
		public EAnimatorVariableType ParameterType;

		protected override void Execute(bool state)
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
			else if (ParameterType == EAnimatorVariableType.Bool)
			{
				AnimatorReference.SetBool(ParameterName, ParameterValue != 0 ? true : false);
			}
		}

		protected override void OnInit()
		{
			if (ParameterType == EAnimatorVariableType.Integer)
			{
				AnimatorReference.SetInteger(ParameterName, (int)ParameterDefaultValue);
			}
			else if (ParameterType == EAnimatorVariableType.Float)
			{
				AnimatorReference.SetFloat(ParameterName, ParameterDefaultValue);
			}
			else if (ParameterType == EAnimatorVariableType.Bool)
			{
				AnimatorReference.SetBool(ParameterName, ParameterDefaultValue != 0 ? true : false);
			}
		}
	}
}