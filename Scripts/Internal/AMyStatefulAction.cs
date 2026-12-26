using Newtonsoft.Json.Linq;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Persistence;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;
using VRC.Udon.Common;
using VRC.Udon.Common.Interfaces;

namespace myro.utils
{
    public abstract class AMyStatefulAction : AMyEvents
    {
		[Tooltip("Components using the same boolean key publish and subscribe to the local player's data.")]
		public string PersistenceKey;
		private bool _isPersistenceReady;
		
		public EStateOperation Operation = EStateOperation.Toggle;
        public bool DefaultState;

        [UdonSynced] private bool _networkState;

        private bool _state;

        protected override void OnInitializeEarly()
        {
			if (SyncMode == ESyncMode.PlayerPersistence && !HasPersistenceKey())
			{
				Debug.LogError("[MyroUtils] Persistent mode requires a non-empty key.", this);
			}

			if (SyncMode == ESyncMode.Local)
			{
				SetComponentState(DefaultState);
			}
			else if (SyncMode == ESyncMode.InstanceWide && Networking.IsOwner(gameObject))
			{
				SetComponentState(DefaultState);
			}
			else if (SyncMode == ESyncMode.PlayerPersistence && IsPersistenceReady())
			{
				SetComponentState(DefaultState);
			}
		}

        protected override void HandleEvent(bool eventState)
        {
            RequestOperation(Operation, eventState);
        }

		private bool ResolveOperation(EStateOperation operation, bool current, bool eventState)
        {
            switch (operation)
            {
                case EStateOperation.Toggle: return !current;
                case EStateOperation.SetOn: return true;
                case EStateOperation.SetOff: return false;
                case EStateOperation.FollowEvent: return eventState;
				case EStateOperation.FollowEventInverted: return !eventState;
			}
			return current;
        }

        private void RequestOperation(EStateOperation operation, bool eventState)
        {
            SetComponentState(ResolveOperation(operation, GetComponentState(), eventState));
        }

        protected override void SetComponentState(bool state)
        {
			if (SyncMode == ESyncMode.PlayerPersistence && !IsPersistenceReady())
				return;

			if (SyncMode == ESyncMode.InstanceWide)
			{
				if (!Networking.IsOwner(gameObject))
					Networking.SetOwner(Networking.LocalPlayer, gameObject);
				_networkState = state;

				RequestSerialization();
				Execute(state);
			}
			else if (SyncMode == ESyncMode.PlayerPersistence)
			{
				if (GetPersistentValue() != state && _state != state)
				{
					_state = state;
					SetPersistentValue(state);
				}
				else
				{
					_state = state;
					Execute(state);
				}
			}
			else
			{
				_state = state;
				Execute(state);
			}
		}

		protected bool GetComponentState()
		{
			return SyncMode == ESyncMode.InstanceWide
				? _networkState
				: _state;
		}

		public override void OnDeserialization(DeserializationResult result)
		{
			if (SyncMode != ESyncMode.InstanceWide)
				return;
			Execute(_networkState);
		}

		protected virtual void Execute(bool state) { }

		public void SetOn()
		{
			SetComponentState(true);
		}

		public void SetOff()
		{
			SetComponentState(false);
		}

		public void Toggle()
		{
			SetComponentState(!GetComponentState());
		}

		protected bool HasPersistenceKey()
		{
			return !string.IsNullOrEmpty(PersistenceKey);
		}

		protected bool IsPersistenceReady()
		{
			return _isPersistenceReady;
		}

		protected bool GetPersistentValue()
		{
			if (!_isPersistenceReady || !HasPersistenceKey())
				return false;

			if (PlayerData.TryGetBool(Networking.LocalPlayer, PersistenceKey, out bool value))
				return value;
			return false;
		}

		protected void SetPersistentValue(bool value)
		{
			if (!_isPersistenceReady || !HasPersistenceKey())
				return;

			PlayerData.SetBool(PersistenceKey, value);
		}

		public override void OnPlayerRestored(VRCPlayerApi player)
		{
			if (!player.isLocal || SyncMode != ESyncMode.PlayerPersistence || !HasPersistenceKey())
				return;

			_isPersistenceReady = true;

			if (PlayerData.TryGetBool(player, PersistenceKey, out bool value))
			{
				SetComponentState(value);
			}
		}

		public override void OnPlayerDataUpdated(VRCPlayerApi player, PlayerData.Info[] infos)
		{
			if (!player.isLocal || SyncMode != ESyncMode.PlayerPersistence || !HasPersistenceKey())
				return;

			_isPersistenceReady = true;

			if (PlayerData.TryGetBool(player, PersistenceKey, out bool value))
			{
				SetComponentState(value);
			}
		}
	}
}
