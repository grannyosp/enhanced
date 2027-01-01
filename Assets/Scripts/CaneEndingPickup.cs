using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CaneEndingPickup : MonoBehaviour
{
	public GameObject CallSound;
	public Transform SquidPos;
	public GameObject Squid;
	public GameObject SquidAngry;
	public Animation SquidAnim;
	public GameObject WPSignal;
	public bool SquidAppeared;
	public GameObject Splash;

		// Cane ending: the squid surfaces at the lake; touching the weapon game-over collider calls it to attack.
		private void Start()
		{
			WPSignal.SetActive(true);
			Squid.SetActive(true);
			Squid.transform.position = SquidPos.position;
			Squid.transform.rotation = SquidPos.rotation;
			SquidAnim.Play("Splash");
			Splash.SetActive(true);
		}
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.name != "GameOverCollider_Weapon") return;
			CallSound.SetActive(true);
			if (SquidAppeared) return;
			SquidAppeared = true;
			StartCoroutine(SquidAppearance());
		}
		private IEnumerator SquidAppearance()
		{
			yield return new WaitForSeconds(1f);
			SquidAngry.SetActive(true);
			SquidAnim.Play("attack");
		}
}
