using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundRagdoll : MonoBehaviour
{
	public AudioSource Sound;

		public void PlayS()
		{
			Sound.Play();
		}
}
