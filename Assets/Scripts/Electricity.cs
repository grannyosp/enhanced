using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Electricity : MonoBehaviour
{
	public PlayerStatus PlayerStatus;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			var status = PlayerStatus.GetComponent<PlayerStatus>();
			if (status != null) status.NormalDeath(true);
		}
}
