using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HatchTrigger : MonoBehaviour
{
	public Animation Hatch;
	public FallingHolder FH;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			if (Hatch.isPlaying) return;
			Hatch.Play("FalluckaNer");
			GetComponent<AudioSource>().Play();
			FH.isFalling = true;
			FH.fallDuration = 2f;
			FH.GetComponent<MobileFPS>().FallSpeed = 20f;
			StartCoroutine(TimerSetBackSpeed());
		}
		private IEnumerator TimerSetBackSpeed()
		{
			yield return new WaitForSeconds(0.15f);
			FH.fallDuration = 2.6f;
			yield return new WaitForSeconds(2f);
			FH.GetComponent<MobileFPS>().FallSpeed = 13f;
		}
}
