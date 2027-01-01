using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AttachToConstrainedParent : MonoBehaviour
{
	public Transform parent;
	public bool forceIt;
	public Vector3 localPos;
	public bool attached;

	private void Start()
	{
		localPos = parent.InverseTransformPoint(transform.position);
		attached = true;
	}

	private void LateUpdate()
	{
		if (attached)
		{
			transform.position = parent.TransformPoint(localPos);
		}
		if (!forceIt)
		{
			return;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			Vector3 local = child.localPosition;
			child.localPosition = new Vector3(local.x, 0f, local.z);
		}
	}
}
