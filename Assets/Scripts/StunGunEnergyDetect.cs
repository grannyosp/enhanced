using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StunGunEnergyDetect : MonoBehaviour
{
	public ParticleSystem ParticlesElec;
	public ParticleSystem ParticlesSmoke;
	public AudioSource ElectricSound;
	public AudioClip PinkEnergySound;
	public AudioClip GassySound;
	public AudioClip elecRainbowSound;
	public GameObject EnergyHitObj;
	public Gradient rainbowGradient;
	public GameObject bloodEffect;

		// The stun gun's hit effect, coloured by the "Colored_StunGun" shop skin (1 red, 2 pink, 3 yellow, 4 gas, 5 rainbow).
		private void Start()
		{
			var elec = ParticlesElec.main;
			var smoke = ParticlesSmoke.main;
			switch (PlayerPrefs.GetInt("Colored_StunGun"))
			{
				case 1:
					SetColor(new Color(1f, 0f, 0f, 1f));
					elec.startSpeed = 1.8f;
					ElectricSound.pitch = .85f;
					break;
				case 2:
					SetColor(new Color(1f, 0f, 1f, 1f));
					elec.simulationSpeed = 3f;
					smoke.simulationSpeed = 1f;
					ElectricSound.pitch = 1.3f;
					ElectricSound.volume = .6f;
					ElectricSound.clip = PinkEnergySound;
					ElectricSound.Play();
					Instantiate(EnergyHitObj, transform.position, Quaternion.identity);
					break;
				case 3:
					SetColor(new Color(1f, .921569f, .0156863f, 1f));
					elec.startSpeed = 3f;
					ElectricSound.pitch = 1.21f;
					break;
				case 4:
					SetColor(new Color(0f, 1f, 0f, 1f));
					elec.startSpeed = .45f;
					ElectricSound.clip = GassySound;
					ElectricSound.Play();
					break;
				case 5:
					elec.startColor = new ParticleSystem.MinMaxGradient(rainbowGradient);
					smoke.startColor = new ParticleSystem.MinMaxGradient(rainbowGradient);
					elec.simulationSpeed = 3f;
					smoke.simulationSpeed = 1f;
					elec.startSpeed = 2.3f;
					ElectricSound.pitch = .98f;
					ElectricSound.volume = .85f;
					ElectricSound.clip = elecRainbowSound;
					ElectricSound.Play();
					break;
			}
			if (PlayerPrefs.GetInt("Textures") != 1) return;
			Instantiate(bloodEffect, transform.position, transform.rotation);
		}
		private void SetColor(Color c)
		{
			var elec = ParticlesElec.main;
			elec.startColor = c;
			var smoke = ParticlesSmoke.main;
			smoke.startColor = c;
		}
}
