
using System;
using System.Linq;
using UdonSharp;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using VRC.SDK3.Persistence;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	public enum EEventType
	{
		None,
		Start,
		Trigger,
		TriggerEnter,
		TriggerExit,
		Interact,
		PlayerJoined,
		AvatarChanged,
		OnEnable,
		OnDisable,
		OnEnableDisable,
		PlayerRespawn,
		OnBecameVisible,
		OnBecameInvisible,
		OnBecameVisibleInvisible
	}

	public enum EEventName
	{
		Interact,
		OnPlayerTriggerEnter,
		OnPlayerTriggerExit,
		OnPlayerJoined,
		OnAvatarChanged,
		OnPlayerRespawn,
		Start
	}

	public enum ESyncMode
	{
		None,
		Synced,
		Persistence
	}

	public abstract class AMyEvents : UdonSharpBehaviour
	{
		[Tooltip("Select below when the behaviour should be executed")]
		public EEventType EventType;

		public bool IsToggle;
		public ESyncMode SyncMode;
		public string PersistenceKey;

		[UdonSynced]
		protected bool _state;

		void Start()
		{
			if (EventType != EEventType.OnEnableDisable)
				OnInit(); //todo find a better solution

			if (EventType == EEventType.Start)
			{
				//Execute(EEventName.Start);
				SetBoolState(IsToggle ? !_state : true);
			}

			if (EventType != EEventType.Interact)
				DisableInteractive = true;
		}

		private void OnEnable()
		{
			if (EventType == EEventType.OnEnable || EventType == EEventType.OnEnableDisable)
			{
				if (EventType == EEventType.OnEnableDisable)
				{
					SetBoolState(true);
				}
				else
				{
					//Execute(EEventName.OnPlayerTriggerEnter);
					SetBoolState(IsToggle ? true : true);
				}
			}
		}

		private void OnDisable()
		{
			if (EventType == EEventType.OnDisable || EventType == EEventType.OnEnableDisable)
			{
				//Execute(EEventName.OnPlayerTriggerExit);
				if (EventType == EEventType.OnEnableDisable)
				{
					SetBoolState(false);
				}
				else
				{
					SetBoolState(IsToggle ? false : true);
				}
			}
		}

		public override void OnPlayerTriggerEnter(VRCPlayerApi player)
		{
			if ((EventType == EEventType.Trigger || EventType == EEventType.TriggerEnter) && player.isLocal)
			{
				if (EventType == EEventType.Trigger)
				{
					SetBoolState(true);
				}
				else
				{
					SetBoolState(IsToggle ? true : true);
				}
			}
			//Execute(EEventName.OnPlayerTriggerEnter);
		}

		public override void OnPlayerTriggerExit(VRCPlayerApi player)
		{
			if ((EventType == EEventType.Trigger || EventType == EEventType.TriggerExit) && player.isLocal)
			{
				if (EventType == EEventType.Trigger)
				{
					SetBoolState(false);
				}
				else
				{
					SetBoolState(IsToggle ? false : true);
				}
			}
		}

		public void _onBecameVisible()
		{
			if (EventType == EEventType.OnBecameVisibleInvisible || EventType == EEventType.OnBecameVisible)
			{
				if (EventType == EEventType.Trigger)
				{
					SetBoolState(true);
				}
				else
				{
					SetBoolState(IsToggle ? true : true);
				}
			}
		}

		public void _onBecameInvisible()
		{
			if (EventType == EEventType.OnBecameVisibleInvisible || EventType == EEventType.OnBecameInvisible)
			{
				if (EventType == EEventType.Trigger)
				{
					SetBoolState(false);
				}
				else
				{
					SetBoolState(IsToggle ? false : true);
				}
			}
		}

		public override void Interact()
		{
			if (EventType == EEventType.Interact)
				SetBoolState(IsToggle ? !_state : true);
		}

		public override void OnPlayerJoined(VRCPlayerApi player)
		{
			if (player.isLocal)
				OnInitLate();

			if (EventType == EEventType.PlayerJoined)
				SetBoolState(IsToggle ? !_state : true);
		}

		public override void OnPlayerRespawn(VRCPlayerApi player)
		{
			if (EventType == EEventType.PlayerRespawn && player.isLocal)
				SetBoolState(IsToggle ? !_state : true);
		}

		public override void OnAvatarChanged(VRCPlayerApi player)
		{
			if (EventType == EEventType.AvatarChanged && player.isLocal)
				SetBoolState(IsToggle ? !_state : true);
		}

		public void Trigger()
		{
			SetBoolState(IsToggle ? !_state : true);
		}

		protected virtual void OnInitLate() { }
		

		protected virtual void OnInit()
		{

		}

		[Obsolete("Obsolete, use Execute(bool state) instead")]
		protected virtual void Execute(EEventName eventName){}

		protected virtual void Execute(bool state){}

		protected virtual void ExecuteOnPlayer(EEventName eventName, VRCPlayerApi player){}

		protected void SetBoolState(bool newState)
		{
			if (SyncMode == ESyncMode.Synced)
			{
				if (!Networking.IsOwner(gameObject))
					Networking.SetOwner(Networking.LocalPlayer, gameObject);

				_state = newState;

				RequestSerialization();
				OnDeserialization();
			}
			else if (SyncMode == ESyncMode.Persistence)
			{
				if (PersistenceKey != "")
				{
					_state = newState;
					PlayerData.SetBool(PersistenceKey, _state);
				}
			}
			else
			{
				_state = newState;

				Execute(_state);
			}
		}

		public override void OnDeserialization()
		{
			if (SyncMode != ESyncMode.Synced)
				return;

			Execute(_state);
		}

		public override void OnPlayerDataUpdated(VRCPlayerApi player, PlayerData.Info[] infos)
		{
			if (PersistenceKey == "" || !player.isLocal)
				return;

			foreach (var info in infos)
			{
				if (info.Key == PersistenceKey && info.State != PlayerData.State.Unchanged)
				{
					_state = PlayerData.GetBool(Networking.LocalPlayer, PersistenceKey);
					Execute(_state);
				}
			}
		}


		public override void OnPlayerRestored(VRCPlayerApi player)
		{
			if (PersistenceKey == "" || !player.isLocal)
				return;

			_state = PlayerData.GetBool(Networking.LocalPlayer, PersistenceKey);
			Execute(_state);
		}
	}
}
