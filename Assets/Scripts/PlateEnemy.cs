using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlateEnemy : MonoBehaviour
{
	public float CurrentPlate;
	public Minigame MG;
	public Animation Anim;
	public AnimationClip Clip;
	public GameObject NoiseHit;

		private void OnCollisionEnter(Collision other)
		{
			if (other.gameObject.name == "ShootTaser(Clone)") PlateKill();
		}
		public void PlateKill()
		{
			GetComponent<BoxCollider>().enabled = false;
			Anim.Play(Clip.name);
			NoiseHit.SetActive(true);
			Color green = new Color(0f, 1f, 0f, 1f);
			if (CurrentPlate == 0f) { MG.L1.material.color = green; MG.HitPlate1 = true; }
			if (CurrentPlate == 1f) { MG.L2.material.color = green; MG.HitPlate2 = true; }
			if (CurrentPlate == 2f) { MG.L3.material.color = green; MG.HitPlate3 = true; }
		}
}
