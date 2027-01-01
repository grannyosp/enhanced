using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundSelfDestruct : MonoBehaviour
{
	public bool AbleToDestruct;
	public AudioSource Audio;

	private void Update()
	{
		if (AbleToDestruct && Audio != null && !Audio.isPlaying)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
