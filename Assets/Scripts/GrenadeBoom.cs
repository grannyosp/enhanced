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

public class GrenadeBoom : MonoBehaviour
{
	public GameObject Explosion;
	public float Timer;

		private void Start() { StartCoroutine(TimerExplosion()); }
		private IEnumerator TimerExplosion()
		{
			yield return new WaitForSeconds(Timer);
			Instantiate(Explosion, transform.position, Quaternion.identity);
			Destroy(gameObject);
		}
}
