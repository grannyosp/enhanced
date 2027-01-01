using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LocationSpawnChange : MonoBehaviour
{
	public HE_Spawn HE;
	public float LocationPoint;

	// Enhanced has only the two house floors and sets HE_Spawn's flags directly.
	private void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag != "Player") return;
		if (LocationPoint == 1f) { HE.Floor1 = true; HE.Floor2 = false; }
		if (LocationPoint == 2f) { HE.Floor1 = false; HE.Floor2 = true; }
	}
}
