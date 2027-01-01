using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TriggerBYDoor : MonoBehaviour
{
	public AI_Baby AI;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.GetComponent<BabyDetectors>())
				AI.BackyardDoor();
		}
}
