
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
			SetState(DefaultState == EDefaultState.OnByDefault ? state : !state);
		}

		protected override void OnInit()
		{
			if (DelayInitialisation) return;
			if (DefaultState == EDefaultState.OnByDefault)
			{
				SetState(true);
			}
			else if(DefaultState == EDefaultState.OffByDefault)
			{
				SetState(false);
			}
		}

		protected override void OnInitLate()
		{
			if (!DelayInitialisation) return;

			if (DefaultState == EDefaultState.OnByDefault)
			{
				SetState(true);
			}
			else if (DefaultState == EDefaultState.OffByDefault)
			{
				SetState(false);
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
