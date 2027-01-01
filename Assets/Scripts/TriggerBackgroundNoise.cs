using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TriggerBackgroundNoise : MonoBehaviour
{
	public BGManager BGManager;
	public bool Attic;
	public bool Outside;
	public bool Inside;
	public bool Sewer;
	public bool Cavern;

		// Which ambience zone the player entered (the sewer trigger uses BGManager's cellar slot).
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			if (Attic) Set(true, false, false, false, false);
			else if (Outside) Set(false, false, true, false, false);
			else if (Inside) Set(false, true, false, false, false);
			else if (Sewer) Set(false, false, false, true, false);
			else if (Cavern) Set(false, false, false, false, true);
		}
		private void Set(bool attic, bool house, bool outside, bool cellar, bool cavern)
		{
			BGManager.InAttic = attic;
			BGManager.InHouse = house;
			BGManager.InOutside = outside;
			BGManager.InCellar = cellar;
			BGManager.InCavern = cavern;
		}
}
