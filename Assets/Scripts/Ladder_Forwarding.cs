using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Ladder_Forwarding : MonoBehaviour
{
	public Ladder_Trigger LT;

		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			if (LT.Climbing) LT.ForwardSlipSpeed = 3.3f;
		}
}
