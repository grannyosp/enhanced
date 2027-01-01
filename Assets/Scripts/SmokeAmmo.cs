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

public class SmokeAmmo : MonoBehaviour
{
	public Rigidbody rigid;
	public ParticleSystem e;
	public bool canGoOff;

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(1f);
		canGoOff = true;
	}

	private void Update()
	{
		if (canGoOff && rigid.linearVelocity.magnitude < 0.1f && !e.isStopped)
		{
			ParticleSystem.MainModule main = e.main;
			main.loop = false;
		}
	}
}
