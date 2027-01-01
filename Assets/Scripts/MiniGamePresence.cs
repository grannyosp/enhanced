using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MiniGamePresence : MonoBehaviour
{
	public Minigame MG;
	public PlayerStatus PS;

		private void Update()
		{
			if (PS.Killed || MG.BeatGame) MG.Running = false;
		}
		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag == "Player" && !MG.BeatGame) MG.Running = true;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") MG.Running = false;
		}
}
