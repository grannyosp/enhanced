using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FurnitureUnit : MonoBehaviour
{
	public Vector3 InitialPosition;
	public Quaternion InitialRotation;
	public bool WithRigidbody;
	public SoundTrigger ST;

		private void Start()
		{
			InitialPosition = transform.position;
			InitialRotation = transform.rotation;
		}
		public void CleanUpFurniture()
		{
			transform.position = InitialPosition;
			transform.rotation = InitialRotation;
			if (!WithRigidbody) gameObject.layer = LayerMask.NameToLayer("Moves");
			else
			{
				GetComponent<Rigidbody>().isKinematic = true;
				var fall = GetComponent<TriggerFall>();
				if (fall) fall.Fell = false;
			}
			if (ST.OnlyOnce) ST.TimesDropped = 0;   // the drop sound may play again
		}
}
