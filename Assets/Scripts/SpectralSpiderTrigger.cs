using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SpectralSpiderTrigger : MonoBehaviour
{
	public AI_Spiders AI;

		private void OnTriggerEnter(Collider other)
		{
			if ((AI.AngryTriggerLayers.value >> (other.gameObject.layer & 31) & 1) != 0)
				AI.AttackLogic();
		}
}
