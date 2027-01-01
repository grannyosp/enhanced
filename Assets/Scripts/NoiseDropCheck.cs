using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NoiseDropCheck : MonoBehaviour
{
	public bool CanRepos;
	public Transform RespawnPoint;

	private void OnTriggerEnter(Collider other)
	{
		string tag = other.gameObject.tag;
		if (tag == "noiseobject_nos" && CanRepos)
		{
			other.gameObject.transform.position = RespawnPoint.position;
		}
	}
}
