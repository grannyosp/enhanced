using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Nosctivation : MonoBehaviour
{
	public AudioSource soundAppearance;
	public GameObject CavernEnemy;
	public GameObject musicCavern;
	public BGManager BGM;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			CavernEnemy.SetActive(true);
			soundAppearance.Play();
			BGM.caveAvailable = true;
			var music = musicCavern.GetComponent<AudioSource>();
			music.Play();
			music.volume = 0.2f;
			CavernEnemy.GetComponent<AI_Nos>().enabled = true;
			Destroy(gameObject);
		}
}
