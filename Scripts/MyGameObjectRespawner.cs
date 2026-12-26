
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDKBase;
using VRC.Udon;
using VRC.Udon.Common;

namespace myro.utils
{
	[AddComponentMenu("MyUtils/Object Movement and Respawning/MyGameObjectRespawner")]
	public class MyGameObjectRespawner : AMyAction
	{

		[SerializeField] private GameObject[] _allGameObjects;
		[SerializeField] private VRCObjectSync[] _syncedObjects;
		private Vector3[] _initialPositions;
		private Vector3[] _initialPositionsSynced;
		private Quaternion[] _initialRotations;
		private Quaternion[] _initialRotationsSynced;

		protected override void Execute()
		{
			if (_initialPositions == null)
				return;

			for (int i = 0; i < _initialPositions.Length; i++)
			{
				if (_allGameObjects[i] == null)
					continue;

				_allGameObjects[i].transform.localPosition = _initialPositions[i];
				_allGameObjects[i].transform.localRotation = _initialRotations[i];
			}

			for (int i = 0; i < _syncedObjects.Length; i++)
			{
				if (_syncedObjects[i] == null)
					continue;

				if (!Networking.IsOwner(_syncedObjects[i].gameObject))
					Networking.SetOwner(Networking.LocalPlayer, _syncedObjects[i].gameObject);
				_syncedObjects[i].transform.localPosition = _initialPositionsSynced[i];
				_syncedObjects[i].transform.localRotation = _initialRotationsSynced[i];
			}
		}

		protected override void OnInit()
		{
			_initialPositions = new Vector3[_allGameObjects.Length];
			_initialRotations = new Quaternion[_allGameObjects.Length];

			for (int i = 0; i < _initialPositions.Length; i++)
			{
				if (_allGameObjects[i] == null)
					continue;

				_initialPositions[i] = _allGameObjects[i].transform.localPosition;
				_initialRotations[i] = _allGameObjects[i].transform.localRotation;
			}


			_initialPositionsSynced = new Vector3[_syncedObjects.Length];
			_initialRotationsSynced = new Quaternion[_syncedObjects.Length];

			for (int i = 0; i < _initialPositionsSynced.Length; i++)
			{
				if (_syncedObjects[i] == null)
					continue;

				_initialPositionsSynced[i] = _syncedObjects[i].transform.localPosition;
				_initialRotationsSynced[i] = _syncedObjects[i].transform.localRotation;
			}
		}
	}
}
