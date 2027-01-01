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

public class TriggerCreakNoise : MonoBehaviour
{
	public bool CanCreak;
	public GameObject NoiseObj;
	public float Number;

	public TriggerCreakNoise() { CanCreak = true; Number = 3; }
	private void OnTriggerEnter(Collider other)
	{
	    if (!other.gameObject.CompareTag("Player") || !CanCreak) return;
	    CanCreak = false;
	    StartCoroutine(WaitForNextCreak());
	    Instantiate(NoiseObj, transform.position, transform.rotation);
	    var audio = GetComponent<AudioSource>();
	    switch (UnityEngine.Random.Range(0, 3))
	    {
	        case 0: audio.pitch = .95f; break;
	        case 1: audio.pitch = 1; break;
	        case 2: audio.pitch = 1.05f; break;
	        case 3: audio.pitch = 1.02f; break;   // unreachable (Range is 0-2), kept as in the original
	    }
	    if (audio) audio.Play();
	}
	private IEnumerator WaitForNextCreak() { yield return new WaitForSeconds(Number); CanCreak = true; }
}
