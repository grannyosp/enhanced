using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PendelNoises : MonoBehaviour
{
	public AudioClip t1;
	public AudioClip t2;

		public void Clock1()
		{
			GetComponent<AudioSource>().PlayOneShot(t1);
		}
		public void Clock2()
		{
			GetComponent<AudioSource>().PlayOneShot(t2);
		}
}
