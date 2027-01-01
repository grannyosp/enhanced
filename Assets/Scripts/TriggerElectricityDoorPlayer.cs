using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TriggerElectricityDoorPlayer : MonoBehaviour
{
	public bool PlayerInThere;
	public GameObject PlayerBed;
	public AudioSource AudioElectricity;

		private void Update()
		{
			if (!PlayerInThere)
			{
				if (AudioElectricity.volume != 1f) return;
			}
			else
			{
				if (!PlayerBed.activeSelf)
				{
					if (AudioElectricity.volume != 0f) return;
					AudioElectricity.volume = 1f;
					return;
				}
				PlayerInThere = false;
			}
			AudioElectricity.volume = 0f;
		}
		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag == "Player" && !PlayerInThere) PlayerInThere = true;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player" && PlayerInThere) PlayerInThere = false;
		}
}
