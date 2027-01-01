using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BabyDetectors : MonoBehaviour
{
	public AI_Baby BabyAI;

		public void UnaliveGun()
		{
			BabyAI.UnaliveBaby(BabyAI.DeadShot);
		}
		public void UnaliveTaserGun()
		{
			BabyAI.UnaliveBaby(BabyAI.DeadElec);
		}
}
