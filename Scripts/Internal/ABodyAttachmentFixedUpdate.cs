
using myro.utils;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace myro.utils
{
	[RequireComponent(typeof(Rigidbody))]
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public abstract class ABodyAttachmentFixedUpdate : ABodyAttachment
	{
		private Rigidbody _rb;
		private Vector3 _lastHighVelocity;
		private Vector3 _lastPosition;
		private bool _updateCalled;

		public override void OnInit()
		{
			_rb = GetComponent<Rigidbody>();
			_rb.isKinematic = false;
			_rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
			_rb.useGravity = false;
			ResetRB();
		}

		public Vector3 GetLastVelocity()
		{
			return _lastHighVelocity;
		}

		private void ResetRB()
		{
			_rb.drag = 0;
			_rb.angularDrag = 0;
			_rb.velocity = Vector3.zero;
		}

		public override void OnAttacherEnabled()
		{
			if (_rb)
				_rb.transform.position = transform.position;
		}

		public override void OnAttacherDisabled()
		{
			ResetRB();
		}


		public void FixedUpdate()
		{
			_updateCalled = false;

			_updateCalled = false;

			Vector3 bonePosition = GetTrackingPosition();
			Quaternion boneRotation = GetTrackingRotation();

			gameObject.SetActive(bonePosition != Vector3.zero);

			Vector3 newPosition = bonePosition + (boneRotation * OffsetTranslation * OffsetDistance * _scaleMultiplier);
			
			_rb.velocity = (newPosition - transform.position) / Time.fixedDeltaTime;
			_rb.rotation = boneRotation;
		}

		public override void PostLateUpdate()
		{
			if (!_updateCalled)
			{
				_updateCalled = true;

				_lastHighVelocity = (transform.position - _lastPosition) / Time.deltaTime;
				_lastPosition = transform.position;
			}
			if (ScaleToAvatar)
				transform.localScale = _originalScale * _scaleMultiplier;
		}
	}
}
