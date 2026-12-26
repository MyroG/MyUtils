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

        
		private bool _isInitialized;

        protected void _Initialize()
        {
			if (_isInitialized) return;
			_isInitialized = true;

			OnInit();
			// It should not be possible to interact with objects if the event type isn't set to "Interact"
			DisableInteractive = EventType != EEventType.Interact;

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
		protected virtual void OnInit() { }
	}
}
