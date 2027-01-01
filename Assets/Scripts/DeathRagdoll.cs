using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathRagdoll : MonoBehaviour
{
	public GameObject Electrify;
	public bool ElectricDeath;
	public Animation Anim;

		private void Start()
		{
			if (!ElectricDeath) return;
			if (Electrify != null) Electrify.SetActive(true);
			if (Anim != null) Anim.Play("playerElectric");
		}
}
