using UdonSharp;
using UnityEngine;
using VRC.SDK3.Persistence;
using VRC.SDKBase;

namespace myro.utils
{
    public abstract class AMyEvents : UdonSharpBehaviour
    {
        [Tooltip("Manual can be triggered from other Udon behaviours or a UI button.")]
        public EEventType EventType = EEventType.None;
        public ESyncMode SyncMode = ESyncMode.Local;

        [Tooltip("Components using the same boolean key publish and subscribe to the local player's data.")]
        public string PersistenceKey;
		private bool _isPersistenceReady;
		private bool _isInitialized;

        protected void _Initialize()
        {
			if (_isInitialized) return;
			_isInitialized = true;

			OnInit();
			// It should not be possible to interact with objects if the event type isn't set to "Interact"
			DisableInteractive = EventType != EEventType.Interact;

            if (SyncMode == ESyncMode.PlayerPersistence && !HasPersistenceKey())
			{
				Debug.LogError("[MyroUtils] Persistent mode requires a non-empty key.", this);
			}
			OnInitializeEarly();
		}

        public void Start()
        {
            if (EventType == EEventType.Start)
				Emit(true);
		}

        public void OnEnable()
        {
			_Initialize();

			if (EventType == EEventType.OnEnable || EventType == EEventType.OnEnableDisable)
            {
                Emit(true);
            }
        }

        public void OnDisable()
        {
            if (EventType == EEventType.OnDisable || EventType == EEventType.OnEnableDisable)
            {
                Emit(false);
            }
        }

        public override void Interact()
        {
            if (EventType == EEventType.Interact)
				Emit(true);
        }

        public override void OnPlayerTriggerEnter(VRCPlayerApi player)
        {
            if (player.isLocal && (EventType == EEventType.TriggerEnter || EventType == EEventType.TriggerEnterExit))
                Emit(true);
        }

        public override void OnPlayerTriggerExit(VRCPlayerApi player)
        {
            if (player.isLocal && (EventType == EEventType.TriggerExit || EventType == EEventType.TriggerEnterExit))
                Emit(false);
        }

		public override void OnStationEntered(VRCPlayerApi player)
		{
			if (player.isLocal && (EventType == EEventType.OnStationEntered || EventType == EEventType.OnStationEnteredExited))
				Emit(true);
		}

		public override void OnStationExited(VRCPlayerApi player)
		{
			if (player.isLocal && (EventType == EEventType.OnStationExited || EventType == EEventType.OnStationEnteredExited))
				Emit(false);
		}

		public override void OnPlayerJoined(VRCPlayerApi player)
        {
            if (!player.isLocal)
                return;

			_Initialize();

			if (EventType == EEventType.PlayerJoined)
                Emit(true);
        }

        public override void OnPlayerRespawn(VRCPlayerApi player)
        {
            if (player.isLocal && EventType == EEventType.PlayerRespawn)
				Emit(true);
        }

        public override void OnAvatarChanged(VRCPlayerApi player)
        {
            if (player.isLocal && EventType == EEventType.AvatarChanged)
				Emit(true);
        }

        // Preserve the original visibility event entry points.
        public void OnBecameVisible()
        {
            if (EventType == EEventType.OnBecameVisible || EventType == EEventType.OnBecameVisibleInvisible)
                Emit(true);
        }

        public void OnBecameInvisible()
        {
            if (EventType == EEventType.OnBecameInvisible || EventType == EEventType.OnBecameVisibleInvisible)
                Emit(false);
        }

		// public ov

        public void Trigger()
        {
            Emit(true);
        }

        private void Emit(bool eventState)
        {
            HandleEvent(eventState);
        }

        protected virtual void OnInitializeEarly() { }
		protected virtual void HandleEvent(bool eventState) { }

		protected virtual void SetComponentState(bool state) { }

		public virtual void ResetState() { }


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

        protected virtual void RestorePersistentState(bool hasValue, bool value) { }
        protected virtual void ReceivePersistentState(bool value) { }
		protected virtual void OnInit() { }
	}
}
