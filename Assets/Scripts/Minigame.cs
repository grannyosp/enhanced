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

public class Minigame : MonoBehaviour
{
	[Header("Main Stuff")]
	public bool HitPlate1;
	public bool HitPlate2;
	public bool HitPlate3;
	public Animation Plate1;
	public Animation Plate2;
	public Animation Plate3;
	public GameObject MonkeyingAround;
	public Renderer L1;
	public Renderer L2;
	public Renderer L3;
	[Header("Values & Others")]
	public bool Running;
	public bool BeatGame;
	public GameObject Door;
	public Animation Handle;

		// The shooting-gallery minigame: hit all three moving plates with the taser to unlock the door.
		private void Start()
		{
			StartCoroutine(TimerStartAll());
		}
		private void Update()
		{
			if (HitPlate1 && HitPlate2 && HitPlate3 && !BeatGame)
			{
				BeatGame = true;
				Door.GetComponent<Animated>().Locked = false;
				Handle.Play("tavelLockOpen");
				Running = false;
			}
			AudioSource music = MonkeyingAround.GetComponent<AudioSource>();
			if (!Running) music.volume -= Time.deltaTime * 1.5f;
			else music.volume += Time.deltaTime * 1.5f;
		}
		private IEnumerator TimerStartAll()
		{
			yield return new WaitForSeconds(.1f);
			Plate1.Play("Skjutplatta1");
			yield return new WaitForSeconds(.1f);
			Plate2.Play("Skjutplatta2");
			yield return new WaitForSeconds(.1f);
			Plate3.Play("Skjutplatta3");
		}
}
