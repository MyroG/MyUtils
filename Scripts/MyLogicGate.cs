using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace myro.utils
{
	public enum ELogicGate { AND, OR, XOR, NAND, NOR, XNOR, NOT, Exactly, AtLeast, AtMost }

	[AddComponentMenu("MyUtils/Events and Logic/MyLogicGate")]
	public class MyLogicGate : AMyAction
	{
		public ELogicGate Gate;
		[Min(0), Tooltip("Number of active inputs to compare against.")]
		public int Threshold = 1;
		[Tooltip("An input is true when active in the hierarchy. NOT requires exactly one input.")]
		public GameObject[] Inputs;
		public GameObject[] Outputs;

		private bool _evaluating; //Just a boolean check to prevent executing recursive configs

		protected override void Execute()
		{
			if (_evaluating || Inputs == null || Inputs.Length == 0 || Outputs == null)
				return;
			if (Gate == ELogicGate.NOT && Inputs.Length != 1) //NOT only works with one input
				return;

			int active = 0;
			foreach (GameObject input in Inputs)
			{
				if (!Utilities.IsValid(input))
					return;
				if (input.activeInHierarchy)
				{
					active++;
				}
			}

			bool result;
			switch (Gate)
			{
				case ELogicGate.AND: result = active == Inputs.Length; break;
				case ELogicGate.OR: result = active > 0; break;
				case ELogicGate.XOR: result = active % 2 == 1; break;
				case ELogicGate.NAND: result = active != Inputs.Length; break;
				case ELogicGate.NOR:
				case ELogicGate.NOT: result = active == 0; break;
				case ELogicGate.XNOR: result = active % 2 == 0; break;
				case ELogicGate.Exactly: result = active == Threshold; break;
				case ELogicGate.AtLeast: result = active >= Threshold; break;
				case ELogicGate.AtMost: result = active <= Threshold; break;
				default: return;
			}

			_evaluating = true;
			foreach (GameObject output in Outputs)
			{
				if (Utilities.IsValid(output) && output.activeSelf != result)
				{
					output.SetActive(result);
				}
			}
			_evaluating = false;
		}
	}
}
