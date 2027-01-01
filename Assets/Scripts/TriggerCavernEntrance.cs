using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TriggerCavernEntrance : MonoBehaviour
{
	public Eyes_Granny EnemyEyes1;
	public Eyes_Grandpa EnemyEyes2;
	public BGManager BGManager;
	public FallingHolder FH;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			if (EnemyEyes1.IsChasing) EnemyEyes1.TimerStopVision = 100f;
			if (EnemyEyes2.IsChasing) EnemyEyes2.TimerStopVision = 100f;
			if (BGManager.InCavern) return;
			BGManager.InAttic = false;
			BGManager.InHouse = false;
			BGManager.InOutside = false;
			BGManager.InCellar = false;
			BGManager.InCavern = true;
			FH.HandleLanding(false);
		}
}
