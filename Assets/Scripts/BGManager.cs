using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class BGManager : MonoBehaviour
{
	public GameObject MusicG;
	public Toggle Music;
	public AudioSource Attic;
	public AudioSource Outside;
	public AudioSource House;
	public AudioSource Cellar;
	public AudioSource CavernBG;
	public AudioSource HouseMusic;
	public AudioSource CavernMusic;
	public AudioSource ChaseNormal;
	public AudioSource OtherChase;
	public bool CanFade;
	public bool InAttic;
	public bool InHouse;
	public bool InOutside;
	public bool InCellar;
	public bool InCavern;
	public float Speed;
	public float MaxHouse;
	public float MaxAttic;
	public float MaxOutside;
	public float MaxCellar;
	public float MaxCavernBG;
	public float MaxHouseMusic;
	public float MaxCavernMusic;
	public bool GrannyHunting;
	public bool OtherHunting;
	public float MaxGranny;
	public float MaxOther;
	public float FadeBackBG;
	public float SpeedChaseFade;
	public bool caveAvailable;

		public BGManager()
		{
			MaxHouse = .7f; MaxAttic = .7f; MaxOutside = .7f; MaxCellar = .5f; MaxCavernBG = .3f; MaxHouseMusic = .3f;
			MaxGranny = .8f; MaxOther = .7f; SpeedChaseFade = 2f;
		}
		private void Start()
		{
			int music = PlayerPrefs.GetInt("Music", 1);
			if (Music != null) Music.isOn = music == 1;
			if (MusicG != null) MusicG.SetActive(music == 1);
		}
		private void FadeIn(AudioSource source, float max, float speed)
		{
			if (source != null && source.volume < max) source.volume += max * speed * Time.deltaTime;
		}
		private void FadeOut(AudioSource source, float speed)
		{
			if (source != null && source.volume > 0f) source.volume -= speed * .4f * Time.deltaTime;
		}
		private void FadeChase(AudioSource chase)
		{
			if (chase == null) return;
			chase.volume -= SpeedChaseFade * Time.deltaTime;
			if (chase.isPlaying && chase.volume <= 0f) chase.Stop();
		}
		// Background ambience and music: the zone the player is in (attic, house, outside, sewer/cellar, cavern) fades its
		// loop in and the others out; chase music while Granny/Grandpa (ChaseNormal) or the Nos (OtherChase) hunt.
		private void Update()
		{
			if (!GrannyHunting)
			{
				FadeChase(ChaseNormal);
				if (!InCavern)
				{
					FadeIn(HouseMusic, MaxHouseMusic, FadeBackBG);
					FadeOut(CavernMusic, FadeBackBG);
				}
				else FadeOut(HouseMusic, FadeBackBG);
			}
			else
			{
				if (ChaseNormal != null && ChaseNormal.volume < MaxGranny) ChaseNormal.volume += SpeedChaseFade * Time.deltaTime;
				FadeOut(HouseMusic, FadeBackBG);
				if (ChaseNormal != null && !ChaseNormal.isPlaying) ChaseNormal.Play();
			}
			if (CanFade)
			{
				if (!InCavern)
				{
					if (InAttic) { FadeIn(Attic, MaxAttic, Speed); FadeOut(House, Speed); FadeOut(Outside, Speed); FadeOut(Cellar, Speed); }
					else if (InHouse) { FadeIn(House, MaxHouse, Speed); FadeOut(Attic, Speed); FadeOut(Outside, Speed); FadeOut(Cellar, Speed); }
					else if (InOutside) { FadeIn(Outside, MaxOutside, Speed); FadeOut(Attic, Speed); FadeOut(House, Speed); FadeOut(Cellar, Speed); }
					else if (InCellar) { FadeIn(Cellar, MaxCellar, Speed); FadeOut(Outside, Speed); FadeOut(Attic, Speed); FadeOut(House, Speed); }
					FadeOut(CavernBG, Speed);
					FadeChase(OtherChase);
				}
				else
				{
					if (!OtherHunting)
					{
						FadeChase(OtherChase);
						if (CavernMusic != null && CavernMusic.volume < MaxCavernMusic && caveAvailable) CavernMusic.volume += MaxCavernMusic * FadeBackBG * Time.deltaTime;
					}
					else
					{
						if (OtherChase != null && OtherChase.volume < MaxOther) OtherChase.volume += SpeedChaseFade * Time.deltaTime;
						FadeOut(CavernMusic, FadeBackBG);
						if (OtherChase != null && !OtherChase.isPlaying) OtherChase.Play();
					}
					FadeIn(CavernBG, MaxCavernBG, Speed);
					FadeOut(Cellar, Speed);
					FadeOut(Outside, Speed);
					FadeOut(Attic, Speed);
					FadeOut(House, Speed);
				}
			}
			bool musicOn = Music != null ? Music.isOn : PlayerPrefs.GetInt("Music", 1) == 1;
			if (MusicG != null && MusicG.activeSelf != musicOn)
				MusicG.SetActive(musicOn);
			if (Music != null)
			{
				int desired = musicOn ? 1 : 0;
				if (PlayerPrefs.GetInt("Music", 1) != desired)
				{
					PlayerPrefs.SetInt("Music", desired);
					PlayerPrefs.Save();
				}
			}
		}
}
