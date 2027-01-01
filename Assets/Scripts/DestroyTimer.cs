using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DestroyTimer : MonoBehaviour
{
	public float TimeW;

	public DestroyTimer()
	{
		TimeW = 10f;
	}

	private void Start()
	{
		StartCoroutine(TimerGoes());
	}

	private IEnumerator TimerGoes()
	{
		yield return new WaitForSeconds(TimeW);
		if (transform.parent != null)
		{
			UnityEngine.Object.Destroy(transform.parent.gameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
