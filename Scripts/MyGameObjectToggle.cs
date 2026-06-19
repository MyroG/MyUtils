
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public enum EDefaultState
	{
		OnByDefault,
		OffByDefault
	}

	public class MyGameObjectToggle : AMyEvents
	{
		public EDefaultState DefaultState;
		public bool DelayInitialisation;
		public GameObject[] GameObjects;

		protected override void Execute(bool state)
		{
			SetState(state);
		}

		protected override void OnInit()
		{
			if (DelayInitialisation) return;
			if (DefaultState == EDefaultState.OnByDefault)
			{
				SetBoolState(true);
			}
			else if(DefaultState == EDefaultState.OffByDefault)
			{
				SetBoolState(false);
			}
		}

		protected override void OnInitLate()
		{
			if (!DelayInitialisation) return;

			if (DefaultState == EDefaultState.OnByDefault)
			{
				SetBoolState(true);
			}
			else if (DefaultState == EDefaultState.OffByDefault)
			{
				SetBoolState(false);
			}
		}

		private void SetState(bool state)
		{
			foreach(var gameObject in GameObjects)
			{
				if (Utilities.IsValid(gameObject))
					gameObject.SetActive(state);
			}
		}
	}
}
