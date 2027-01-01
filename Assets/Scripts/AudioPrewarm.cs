using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioPrewarm : MonoBehaviour
{
	public AudioClip[] Clip;

	private void Start()
	{
		foreach (AudioClip clip in Clip)
		{
			if (clip == null)
			{
				break;
			}
			clip.LoadAudioData();
		}
		UnityEngine.Object.Destroy(GetComponent<AudioPrewarm>());
	}
}
