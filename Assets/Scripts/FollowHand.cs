using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FollowHand : MonoBehaviour
{
	private Vector3 OffSet;
	public GameObject Head;
	public float RotateSpeed;

	public FollowHand()
	{
		RotateSpeed = 3f;
	}

	private void Start()
	{
		OffSet = transform.position - Head.transform.position;
	}

	private void LateUpdate()
	{
		transform.position = Head.transform.position + OffSet;
		transform.rotation = Quaternion.Slerp(transform.rotation, Head.transform.rotation, Time.deltaTime * RotateSpeed);
	}
}
