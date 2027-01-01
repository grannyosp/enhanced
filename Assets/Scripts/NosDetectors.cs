using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NosDetectors : MonoBehaviour
{
	public AI_Nos CavernEnemyAI;
	public BGManager BGM;

		public void Injure()
		{
			if (!BGM.InCavern) return;
			CavernEnemyAI.HitNos();
		}
}
