using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HideCavern : MonoBehaviour
{
	public PlayerStatus PlayerStatus;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag == "Player") PlayerStatus.HidingFromMom = true;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") PlayerStatus.HidingFromMom = false;
		}
}
