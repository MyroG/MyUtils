using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.Udon.Common.Interfaces;

namespace myro.utils
{
    public abstract class AMyAction : AMyEvents
    {
        protected override void HandleEvent(bool eventState)
        {
            if (SyncMode == ESyncMode.Local)
                Execute();
        }

		protected override void SetComponentState(bool state)
		{
			Execute();
		}

		protected virtual void Execute() { }
    }
}
