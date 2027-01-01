using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Ladder_EndPoint : MonoBehaviour
{
	public Ladder_Trigger LT;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			if (LT == null || !LT.Climbing) return;
			LT.StopClimbing();
		}
}
