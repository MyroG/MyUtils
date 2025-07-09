
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDKBase;
using VRC.Udon;
using VRC.Udon.Common;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public class MyObjectRespawner : AMyEvents
	{
		[SerializeField]
		private GameObject[] _allGameObjects;
		private Vector3[] _initialPositions;
		private Quaternion[] _initialRotations;

		protected override void Execute(EEventName eventName)
		{
			if (_initialPositions == null)
				return;

			for (int i = 0; i < _initialPositions.Length; i++)
			{
				_allGameObjects[i].transform.position = _initialPositions[i];
				_allGameObjects[i].transform.rotation = _initialRotations[i];
			}
		}

		protected override void OnInit()
		{
			_initialPositions = new Vector3[_allGameObjects.Length];
			_initialRotations = new Quaternion[_allGameObjects.Length];

			for (int i = 0; i < _initialPositions.Length; i++)
			{
				_initialPositions[i] = _allGameObjects[i].transform.position;
				_initialRotations[i] = _allGameObjects[i].transform.rotation;
			}
		}
	}
}
