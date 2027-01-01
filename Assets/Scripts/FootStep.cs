using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FootStep : MonoBehaviour
{
	public AudioClip W1;
	public AudioClip W2;
	public AudioClip W3;
	public AudioClip W4;
	public AudioClip W5;
	public AudioClip W1M;
	public AudioClip W2M;
	public AudioClip W3M;
	public AudioClip W4M;
	public AudioClip W5M;
	public AudioClip O1;
	public AudioClip O2;
	public AudioClip O3;
	public AudioClip O4;
	public AudioClip O5;
	public AudioClip S1;
	public AudioClip S2;
	public AudioClip S3;
	public AudioClip S4;
	public AudioSource FeetManager;
	public bool Water;
	public bool Outside;
	public bool House;

		// Player footstep: house (nightmare variants with NM textures), outside, or water.
		public void PlaySound()
		{
			AudioClip[] clips;
			if (House) clips = PlayerPrefs.GetInt("Textures") == 1 ? new[] { W1M, W2M, W3M, W4M, W5M } : new[] { W1, W2, W3, W4, W5 };
			else if (Outside) clips = new[] { O1, O2, O3, O4, O5 };
			else if (Water) clips = new[] { S1, S2, S3, S4 };
			else return;
			FeetManager.PlayOneShot(clips[UnityEngine.Random.Range(0, clips.Length)]);
		}
}
