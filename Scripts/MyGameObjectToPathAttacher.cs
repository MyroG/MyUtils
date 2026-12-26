
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Data;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	[AddComponentMenu("MyUtils/Attachment and Positioning/MyGameObjectToPathAttacher")]
	public class MyGameObjectToPathAttacher : UdonSharpBehaviour
	{
		private DataDictionary _sortedDistances;
		public GameObject[] GameObjects;
		public Transform[] TransformList;
		public float Speed = -1;
		void Start()
		{
			_sortedDistances = new DataDictionary();
		}

		public override void PostLateUpdate()
		{
			_sortedDistances.Clear();

			Vector3 positionHead = Networking.LocalPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).position;

			for (int i = 0; i < TransformList.Length - 1; i++)
			{ 
				Vector3 a = TransformList[i].position;
				Vector3 b = TransformList[i + 1].position;
				Vector3 ab = b - a;
				Vector3 projectedVector = Vector3.Project(positionHead - a, ab) + a;

				projectedVector = Vector3.ClampMagnitude(projectedVector - a, ab.magnitude) + a;
				projectedVector = Vector3.ClampMagnitude(projectedVector - b, ab.magnitude) + b;

				_sortedDistances[Vector3.Distance(projectedVector, positionHead)] = new DataToken((object)projectedVector);
			}

			DataList sortedDistances = _sortedDistances.GetKeys();
			sortedDistances.Sort();

			for (int index = 0; index < GameObjects.Length; index++)
			{
				if (index < sortedDistances.Count)
				{
					Vector3 position = (Vector3)_sortedDistances[sortedDistances[index]].Reference;
					SetPosition(GameObjects[index].gameObject, position);
				}
			}
		}

		private void SetPosition(GameObject go, Vector3 position)
		{
			if (Speed <= 0)
			{
				go.transform.position = position;
			}
            else
            {
				Vector3 currentPosition = go.transform.position;
				go.transform.position = Vector3.MoveTowards(currentPosition, position, Speed * Time.deltaTime);
            }
		}
	}
}