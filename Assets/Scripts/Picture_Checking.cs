using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Picture_Checking : MonoBehaviour
{
	public bool Opened;
	public GameObject P1;
	public GameObject P2;
	public GameObject P3;
	public Animation DoorLock;
	public GameObject Door;

		private void Update()
		{
			if (!P1.activeSelf || !P2.activeSelf || !P3.activeSelf || Opened) return;
			Opened = true;
			DoorLock.Play("tavelLockOpen");
			DoorLock.GetComponent<AudioSource>().Play();
			Door.GetComponent<Animated>().Locked = false;
			gameObject.name = "FinishedPlacingLogic";
		}
}
