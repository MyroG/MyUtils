using UnityEditor;
using UnityEngine;
using UdonSharpEditor;
using VRC.SDKBase;

namespace myro.utils
{
	[CustomEditor(typeof(AMyEvents), true)]
	public class MyEventsEditor : Editor
	{
		private static readonly string[] ExcludedProperties =
		{
			"m_Script",
			"EventType",

			"SyncMode",
			"PersistenceKey",
			"Operation",
			"DefaultState",
			"Delay",
			"DelayAmount",
			"Randomize",
			"Probability",
			"_networkState",
			"_isPersistenceReady",
			"_isInitialized",
			"_state"
		};

		public override void OnInspectorGUI()
		{
			if (UdonSharpGUI.DrawDefaultUdonSharpBehaviourHeader(target))
				return;

			serializedObject.Update();

			DrawEventSettings();
			DrawStateSettings();
			DrawWarnings();
			if (target is AMyEventSender)
				DrawDelay();
			if (target is MyEventSender)
			{
				var randomize = serializedObject.FindProperty("Randomize");
				EditorGUILayout.PropertyField(randomize, new GUIContent("Randomize", "Roll once per trigger to decide whether to send."));
				if (randomize.boolValue)
					EditorGUILayout.PropertyField(serializedObject.FindProperty("Probability"), new GUIContent("Probability (%)"));
			}
			DrawTargets();
			ValidateTargets();

			serializedObject.ApplyModifiedProperties();
		}

		private static readonly GUIContent[] ActionScopeLabels = { new GUIContent("Local"), new GUIContent("Instance Wide") };
		private static readonly int[] ActionScopes = { (int)ESyncMode.Local, (int)ESyncMode.InstanceWide };

		private static string GetActionSyncWarning(ESyncMode scope, Networking.SyncType method)
		{
			if (scope == ESyncMode.InstanceWide && method == Networking.SyncType.None)
				return "Instance Wide sends network events. Set Synchronization Method to Manual or Continuous.";
			return null;
		}

		private static string GetSyncWarning(ESyncMode scope, Networking.SyncType method)
		{
			var expected = scope == ESyncMode.InstanceWide ? Networking.SyncType.Manual : Networking.SyncType.None;
			if (method == expected) return null;

			return $"Set Synchronization Method to [{expected}] for {ObjectNames.NicifyVariableName(scope.ToString())} scope.";
		}

		private static string GetEventError(GameObject owner, EEventType type)
		{
			switch (type)
			{
				case EEventType.Interact:
					return owner.GetComponent<Collider>() == null
						? "Interact needs a Collider on this GameObject. Add a Box Collider or another 3D Collider."
						: null;

				case EEventType.TriggerEnter:
				case EEventType.TriggerExit:
				case EEventType.TriggerEnterExit:
					var colliders = owner.GetComponents<Collider>();
					if (colliders.Length == 0)
						return "Add a 3D Collider to this GameObject and enable [Is Trigger].";
					foreach (var collider in colliders)
						if (collider.isTrigger) return null;
					return "Enable [Is Trigger] on at least one Collider on this GameObject.";

				case EEventType.OnBecameVisible:
				case EEventType.OnBecameInvisible:
				case EEventType.OnBecameVisibleInvisible:
					return owner.GetComponent<Renderer>() == null
						? "Visibility events need a Renderer on this GameObject. Move the behaviour to the object with the Renderer."
						: null;

				default:
					return null;
			}
		}

		private static bool MissingStation(GameObject owner, EEventType type)
		{
			return (type == EEventType.OnStationEntered ||
					type == EEventType.OnStationExited ||
					type == EEventType.OnStationEnteredExited) &&
				   owner.GetComponent<VRC.SDK3.Components.VRCStation>() == null;
		}

		private void DrawEventSettings()
		{
			var eventType = serializedObject.FindProperty("EventType");
			var syncMode = serializedObject.FindProperty("SyncMode");
			EditorGUILayout.LabelField("Event", EditorStyles.boldLabel);
			EditorGUI.BeginChangeCheck();

			EditorGUILayout.PropertyField(
				eventType, new GUIContent("Execute On"));
			if (EditorGUI.EndChangeCheck())
			{
				var operation = serializedObject.FindProperty("Operation");
				if (operation != null)
				{
					bool paired = IsPairedEvent((EEventType)eventType.intValue);
					var options = paired ? PairedOperations : SingleOperations;
					if (System.Array.IndexOf(options, operation.intValue) < 0)
						operation.intValue = options[0];
				}
			}

			var owner = ((AMyEvents)target).gameObject;
			var type = (EEventType)eventType.intValue;
			var error = GetEventError(owner, type);
			if (error != null)
				EditorGUILayout.HelpBox(error, MessageType.Error);
			if (MissingStation(owner, type))
				EditorGUILayout.HelpBox("Station events require a VRCStation on this GameObject. Add one or move this behaviour to the station.", MessageType.Warning);

			bool oneShot = target is AMyAction;
			if (oneShot)
				EditorGUI.IntPopup(EditorGUILayout.GetControlRect(), syncMode, ActionScopeLabels, ActionScopes, new GUIContent("Scope"));
			else
				EditorGUILayout.PropertyField(syncMode, new GUIContent("Scope"));

			var scope = (ESyncMode)syncMode.intValue;
			if (oneShot && scope == ESyncMode.PlayerPersistence)
			{
				EditorGUILayout.HelpBox("This action has Player Persistence saved. Choose Local or Instance Wide to enable it.", MessageType.Error);
				return;
			}

			var backing = UdonSharpEditorUtility.GetBackingUdonBehaviour((AMyEvents)target);
			if (backing != null)
			{
				var warning = oneShot ? GetActionSyncWarning(scope, backing.SyncMethod)
					: GetSyncWarning(scope, backing.SyncMethod);
				if (warning != null)
					EditorGUILayout.HelpBox(warning, MessageType.Warning);
			}

			if (target is AMyStatefulAction && scope == ESyncMode.PlayerPersistence)
			{
				var key = serializedObject.FindProperty("PersistenceKey");
				EditorGUILayout.PropertyField(key);

				if (string.IsNullOrWhiteSpace(key.stringValue))
				{
					EditorGUILayout.HelpBox(
						"Enter a non-empty boolean PlayerData key. " +
						"Components sharing it publish and subscribe.",
						MessageType.Error);
				}
			}
		}

		private static readonly string[] PairedLabels = { "Follow Event", "Follow Event (Inverted)", "Set On", "Set Off" };
		private static readonly int[] PairedOperations =
		{
			(int)EStateOperation.FollowEvent, (int)EStateOperation.FollowEventInverted,
			(int)EStateOperation.SetOn, (int)EStateOperation.SetOff
		};
		private static readonly string[] SingleLabels = { "Toggle", "Set On", "Set Off" };
		private static readonly int[] SingleOperations =
		{
			(int)EStateOperation.Toggle, (int)EStateOperation.SetOn, (int)EStateOperation.SetOff
		};

		private void DrawStateSettings()
		{
			var operation = serializedObject.FindProperty("Operation");
			var defaultState = serializedObject.FindProperty("DefaultState");

			if (operation == null)
				return;

			var eventType = (EEventType)serializedObject
				.FindProperty("EventType").intValue;

			bool paired = IsPairedEvent(eventType);
			var options = paired ? PairedOperations : SingleOperations;

			EditorGUI.BeginChangeCheck();
			int selected = EditorGUILayout.IntPopup("Operation", operation.intValue,
				paired ? PairedLabels : SingleLabels, options);
			if (EditorGUI.EndChangeCheck())
				operation.intValue = selected;

			if (System.Array.IndexOf(options, operation.intValue) < 0)
				EditorGUILayout.HelpBox(paired
					? "Toggle is still saved. Choose Follow Event to match the incoming state, or select another operation."
					: "The saved operation requires a paired event. Choose Toggle, Set On or Set Off.",
					MessageType.Warning);

			if (defaultState != null)
			{
				EditorGUILayout.Space();
				EditorGUILayout.LabelField("Initial State", EditorStyles.boldLabel);

				EditorGUILayout.PropertyField(
					defaultState, new GUIContent("On By Default"));
			}
		}

		private void DrawWarnings()
		{
			var eventType = (EEventType)serializedObject
				.FindProperty("EventType").intValue;

			var syncMode = (ESyncMode)serializedObject
				.FindProperty("SyncMode").intValue;

			if (target is AMyAction || syncMode != ESyncMode.InstanceWide)
				return;

			if (eventType == EEventType.TriggerEnterExit ||
				eventType == EEventType.OnBecameVisibleInvisible ||
				eventType == EEventType.OnBecameVisible ||
				eventType == EEventType.OnBecameInvisible)
			{
				EditorGUILayout.HelpBox(
					"This instance-wide behaviour is driven by individual " +
					"players' local events. The last event wins; " +
					"this is not an occupancy counter.",
					MessageType.Warning);
			}
		}

		private void DrawDelay()
		{
			var delay = serializedObject.FindProperty("Delay");
			EditorGUILayout.PropertyField(delay);
			var mode = (EEventDelay)delay.intValue;
			if (mode == EEventDelay.NoDelay) return;

			var amount = serializedObject.FindProperty("DelayAmount");
			EditorGUILayout.PropertyField(amount, new GUIContent(mode.ToString()));
			if (amount.floatValue <= 0f)
				EditorGUILayout.HelpBox("Zero sends immediately.", MessageType.Info);
			else if (mode == EEventDelay.Frames && amount.floatValue % 1f != 0f)
				EditorGUILayout.HelpBox("Fractional frames round up.", MessageType.Info);
		}

		private void DrawTargets()
		{
			EditorGUILayout.Space();
			EditorGUILayout.LabelField("Targets", EditorStyles.boldLabel);

			if (target is MyLogicGate)
			{
				var gate = serializedObject.FindProperty("Gate");
				EditorGUILayout.PropertyField(gate);
				var mode = (ELogicGate)gate.intValue;
				if (mode == ELogicGate.Exactly || mode == ELogicGate.AtLeast || mode == ELogicGate.AtMost)
					EditorGUILayout.PropertyField(serializedObject.FindProperty("Threshold"));
				EditorGUILayout.PropertyField(serializedObject.FindProperty("Inputs"), true);
				EditorGUILayout.PropertyField(serializedObject.FindProperty("Outputs"), true);
				return;
			}

			var parameterType = serializedObject.FindProperty("ParameterType");

			if (target is MyAnimatorParameter &&
				parameterType != null &&
				parameterType.intValue == (int)EAnimatorParameterType.Bool)
			{
				var excluded = new string[ExcludedProperties.Length + 2];

				System.Array.Copy(
					ExcludedProperties, excluded, ExcludedProperties.Length);

				excluded[excluded.Length - 2] = "OffValue";
				excluded[excluded.Length - 1] = "OnValue";

				DrawPropertiesExcluding(serializedObject, excluded);
			}
			else
			{
				DrawPropertiesExcluding(
					serializedObject, ExcludedProperties);
			}
		}

		private void ValidateTargets()
		{
			CheckReference("TeleportLocation");
			CheckReference("GameObjectToTeleport");
			CheckReference("AnimatorReference");
			CheckReference("AudioSourceInstance");
			CheckReference("LowPass");
			CheckReference("ParticleSystem");
			CheckReference("Renderer");
			CheckReference("GameObject1");
			CheckReference("GameObject2");

			CheckArray("GameObjects");
			CheckArray("AudioSources");
			CheckArray("Targets");
			if (target is MyLogicGate)
			{
				CheckArray("Inputs");
				CheckArray("Outputs");
				if ((ELogicGate)serializedObject.FindProperty("Gate").intValue == ELogicGate.NOT &&
					serializedObject.FindProperty("Inputs").arraySize != 1)
					EditorGUILayout.HelpBox("NOT requires exactly one input.", MessageType.Error);
			}

			CheckString("EventName");
			CheckString("ParameterName");

			var first = serializedObject.FindProperty("GameObject1");
			var second = serializedObject.FindProperty("GameObject2");

			if (first == null || second == null)
				return;

			if (first.objectReferenceValue != null &&
				first.objectReferenceValue == second.objectReferenceValue)
			{
				EditorGUILayout.HelpBox(
					"The switcher needs two different objects.",
					MessageType.Error);
			}

			CheckController(first.objectReferenceValue as GameObject);
			CheckController(second.objectReferenceValue as GameObject);
		}

		private void CheckReference(string name)
		{
			var property = serializedObject.FindProperty(name);

			if (property != null && property.objectReferenceValue == null)
			{
				EditorGUILayout.HelpBox(
					$"{ObjectNames.NicifyVariableName(name)} is not assigned.",
					MessageType.Warning);
			}
		}

		private void CheckString(string name)
		{
			var property = serializedObject.FindProperty(name);

			if (property != null &&
				string.IsNullOrWhiteSpace(property.stringValue))
			{
				EditorGUILayout.HelpBox(
					$"{ObjectNames.NicifyVariableName(name)} is empty.",
					MessageType.Warning);
			}
		}

		private void CheckArray(string name)
		{
			var property = serializedObject.FindProperty(name);

			if (property == null)
				return;

			string label = ObjectNames.NicifyVariableName(name);

			if (property.arraySize == 0)
			{
				EditorGUILayout.HelpBox(
					$"{label} has no targets.",
					MessageType.Warning);
			}

			for (int i = 0; i < property.arraySize; i++)
			{
				var obj = property
					.GetArrayElementAtIndex(i).objectReferenceValue;

				if (obj == null)
				{
					EditorGUILayout.HelpBox(
						$"{label}: element {i} is not assigned.",
						MessageType.Warning);
				}

				if (name == "GameObjects" || name == "Outputs")
					CheckController(obj as GameObject);
			}
		}

		private void CheckController(GameObject obj)
		{
			var behaviour = (AMyEvents)target;

			if (obj != null && behaviour.transform.IsChildOf(obj.transform))
			{
				EditorGUILayout.HelpBox(
					"This target contains the controller. Turning it off " +
					"can stop it from receiving events. Use a separate, " +
					"always-active controller.",
					MessageType.Warning);
			}
		}

		private static bool IsPairedEvent(EEventType eventType)
		{
			return eventType == EEventType.TriggerEnterExit ||
				   eventType == EEventType.OnEnableDisable ||
				   eventType == EEventType.OnBecameVisibleInvisible ||
				   eventType == EEventType.OnStationEnteredExited;
		}
	}
}
