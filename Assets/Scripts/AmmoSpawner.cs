using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AmmoSpawner : MonoBehaviour
{
	public AudioSource Sound;
	public Transform SpawnP;
	public GameObject Ammo;

		public void SpawnAmmo()
		{
			Sound.Play();
			Instantiate(Ammo, SpawnP.position, SpawnP.rotation);
		}
}
