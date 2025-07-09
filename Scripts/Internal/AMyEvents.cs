
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public enum EEventType
	{
		None,
		Start,
		Trigger,
		Trigger_LocalPlayerOnly,
		Interact,
		PlayerJoined,
		PlayerJoined_LocalPlayerOnly,
		PlayerRespawn,
		PlayerRespawn_LocalPlayerOnly,

	}

	public enum EEventName
	{
		Interact,
		OnPlayerTriggerEnter,
		OnPlayerTriggerExit,
		OnPlayerJoined,
		OnPlayerRespawn,
		Start
	}

	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public abstract class AMyEvents : UdonSharpBehaviour
	{
		[Tooltip("Select below when the behaviour should be executed")]
		public EEventType EventType;

		void Start()
		{
			OnInit();

			if (EventType == EEventType.Start)
				Execute(EEventName.Start);

			if (EventType != EEventType.Interact)
				DisableInteractive = true;
		}

		public override void OnPlayerTriggerEnter(VRCPlayerApi player)
		{
			if (EventType == EEventType.Trigger || (player.isLocal && EventType == EEventType.Trigger_LocalPlayerOnly))
				Execute(EEventName.OnPlayerTriggerEnter);
		}

		public override void OnPlayerTriggerExit(VRCPlayerApi player)
		{
			if (EventType == EEventType.Trigger || (player.isLocal && EventType == EEventType.Trigger_LocalPlayerOnly))
				Execute(EEventName.OnPlayerTriggerExit);
		}

		public override void Interact()
		{
			if (EventType == EEventType.Interact)
				Execute(EEventName.Interact);
		}

		public override void OnPlayerJoined(VRCPlayerApi player)
		{
			if (player.isLocal)
				OnInitLate();

			if (EventType == EEventType.PlayerJoined || (player.isLocal && EventType == EEventType.PlayerJoined_LocalPlayerOnly))
				Execute(EEventName.OnPlayerJoined);
		}

		public override void OnPlayerRespawn(VRCPlayerApi player)
		{
			if (EventType == EEventType.PlayerRespawn || (player.isLocal && EventType == EEventType.PlayerRespawn_LocalPlayerOnly))
				Execute(EEventName.OnPlayerRespawn);
		}

		protected virtual void OnInitLate() { }
		protected abstract void OnInit();
		protected abstract void Execute(EEventName eventName);
	}
}
