using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundInitiate : MonoBehaviour
{
	public AudioSource Audio;
	public AudioClip Clip1;
	public AudioClip Clip2;
	public AudioClip Clip3;
	public Animation ItemSpin;
	public ParticleSystem P;
	public GameObject ItemText;

	public void SoundPlay1()
	{
		Audio.pitch = 1f;
		Audio.PlayOneShot(Clip1);
	}

	public void SoundPlay2()
	{
		Audio.pitch = 1f;
		Audio.PlayOneShot(Clip2);
	}

	public void SoundPlay3()
	{
		Audio.pitch = 1.4f;
		Audio.PlayOneShot(Clip3);
		ItemSpin.Play("SpinItem");
		P.Play();
		ItemText.SetActive(true);
	}
}
