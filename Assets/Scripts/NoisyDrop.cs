using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NoisyDrop : MonoBehaviour
{
	public GameObject[] OtherNoises;
	public string AppliedTagName;

	private void Start()
	{
		OtherNoises = GameObject.FindGameObjectsWithTag(AppliedTagName);
		foreach (GameObject noise in OtherNoises)
		{
			if (noise != gameObject)
			{
				UnityEngine.Object.Destroy(noise);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		string tag = other.gameObject.tag;
		if (tag != "golv" && tag != "water" && tag != "Noice" && tag != "grass")
		{
			return;
		}
		Rigidbody body = GetComponent<Rigidbody>();
		if (body != null)
		{
			body.isKinematic = true;
		}
	}
}
