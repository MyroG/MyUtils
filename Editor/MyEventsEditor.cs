using UnityEditor;
using UnityEngine;
using UdonSharpEditor;
using PortMidi;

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
			if (target is MyEventSender)
				DrawDelay();
			DrawTargets();
			ValidateTargets();

			serializedObject.ApplyModifiedProperties();
		}

		private void DrawEventSettings()
		{
			var eventType = serializedObject.FindProperty("EventType");
			var syncMode = serializedObject.FindProperty("SyncMode");
			var key = serializedObject.FindProperty("PersistenceKey");

			EditorGUILayout.LabelField("Event", EditorStyles.boldLabel);

			EditorGUILayout.PropertyField(
				eventType, new GUIContent("Execute On"));

			EditorGUILayout.PropertyField(
				syncMode, new GUIContent("Scope"));

			if ((ESyncMode)syncMode.intValue == ESyncMode.PlayerPersistence)
			{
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

		private void DrawStateSettings()
		{
			var operation = serializedObject.FindProperty("Operation");
			var defaultState = serializedObject.FindProperty("DefaultState");

			if (operation == null)
				return;

			var eventType = (EEventType)serializedObject
				.FindProperty("EventType").intValue;

			bool paired = IsPairedEvent(eventType);

			string[] labels = paired
				? new[] { "Toggle", "Set On", "Set Off", "Follow Event", "Follow Event (Inverted)" }
				: new[] { "Toggle", "Set On", "Set Off" };

			int[] values = paired
				? new[]
				{
					(int)EStateOperation.FollowEvent,
					(int)EStateOperation.FollowEventInverted,
					(int)EStateOperation.SetOn,
					(int)EStateOperation.SetOff
				}
				: new[]
				{
					(int)EStateOperation.Toggle,
					(int)EStateOperation.SetOn,
					(int)EStateOperation.SetOff
				};

			EditorGUI.BeginChangeCheck();

			int selected = EditorGUILayout.IntPopup( "Operation", operation.intValue, labels, values);

			if (EditorGUI.EndChangeCheck())
				operation.intValue = selected;

			if (!paired &&
				operation.intValue == (int)EStateOperation.FollowEvent)
			{
				EditorGUILayout.HelpBox( "Follow Event requires a paired event.", MessageType.Warning);
			}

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

			if (syncMode != ESyncMode.InstanceWide)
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

			if (target is MyPlayerTeleporter)
			{
				EditorGUILayout.HelpBox(
					"Instance-wide execution teleports every current " +
					"player to the destination.",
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
				   eventType == EEventType.OnBecameVisibleInvisible;
		}
	}
}
