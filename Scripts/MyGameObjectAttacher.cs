
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
[AddComponentMenu("MyUtils/Attachment and Positioning/MyGameObjectAttacher")]
public class MyGameObjectAttacher : UdonSharpBehaviour
{
	public Transform AttachTo;
	public Vector3 GlobalOffset;

    void Update()
    {
		if (AttachTo)
			transform.position = AttachTo.transform.position + GlobalOffset;
    }
}
