using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ClockNoise : MonoBehaviour
{
	public GameObject Noise;
	public Transform SP;

		public void DisturbClock()
		{
			Instantiate(Noise, SP.position, Quaternion.identity);
			GetComponent<Animation>().Play("backyardClock");
			GetComponent<AudioSource>().Play();
		}
}
