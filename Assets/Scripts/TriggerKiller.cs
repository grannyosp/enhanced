using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TriggerKiller : MonoBehaviour
{
	public EnemyController EC;
	public PlayerStatus PS;

		private void OnTriggerEnter(Collider hit)
		{
			if (hit.gameObject.tag == "granpa" && !EC.GrandpaKilled) EC.GrandpaDeath();
			if (hit.gameObject.tag == "granny" && !EC.GrannyKilled) EC.GrannyDeath();
			if (hit.gameObject.tag != "Player") return;
			var falling = PS.Player.GetComponent<FallingHolder>();
			if (falling.isFalling || falling.isLanding) return;
			PS.NormalDeath(false);
		}
}
