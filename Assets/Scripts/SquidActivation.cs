using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SquidActivation : MonoBehaviour
{
	public GameObject Squid;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			Squid.SetActive(true);
			Destroy(gameObject);
		}
}
