using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Paused : MonoBehaviour
{
	public GameObject pauseMenu;
	public Slider SensSlider;
	public static bool IsPaused;
	public Slider Volume;
	public string PlayerPrefsTest;
	public PlayerStatus PlayerStatus;
	public AudioSource ClickSound;
	public PlayerStatus PS;
	public AudioSource[] AudiosAffected;
	public GameObject KeyBindMenu;
	public GameObject ResMenu;
	public GameObject EscMenu;
	public GameObject MenuData;
	public HandleObjects OM;
	public TMP_Text Data_Diff;
	public TMP_Text Data_Granny;
	public TMP_Text Data_Grandpa;
	public TMP_Text Data_Extras;
	public TMP_Text Data_Preset;
	public TMP_Text Data_S;
	public GameObject SeedSysMain;
	public GameObject SeedSysExtra;
	public GameObject SeedSys10;
	public GameObject SeedSys08;

		private void Start()
		{
			float volume = PlayerPrefs.GetFloat(PlayerPrefsTest, 1f);
			Volume.value = volume;
			AudioListener.volume = volume;
			PlayerPrefs.SetFloat(PlayerPrefsTest, volume);
			Volume.onValueChanged.AddListener(SetVolume);
			pauseMenu.SetActive(false);
			SensSlider.value = PlayerPrefs.GetFloat("sensitivity", 2f);
		}
		private void SetVolume(float volume)
		{
			AudioListener.volume = volume;
			PlayerPrefs.SetFloat(PlayerPrefsTest, volume);
		}
		private void Update()
		{
			if (Granny2Enhanced.Input.InputAssetManager.Instance.PausePressed)
			{
				if (!IsPaused) PauseGame();
				else ResumeGame();
			}
			foreach (var source in AudiosAffected)
			{
				if (source == null) continue;
				if (IsPaused) source.Pause();
				else source.UnPause();
			}
			if (MenuData == null || !MenuData.activeSelf) return;
			string[] difficulties = { "Difficulty : Easy", "Difficulty : Normal", "Difficulty : Hard", "Difficulty : Extreme", "Difficulty : Impossible" };
			int diff = PlayerPrefs.GetInt("Diff");
			if (diff >= 0 && diff <= 4) Data_Diff.text = difficulties[diff];
			Data_Granny.text = PlayerPrefs.GetInt("Granny") == 1 ? (PlayerPrefs.GetInt("GrannyWP") == 1 ? "Granny : On (Grenades)" : "Granny : On (Bat)") : "Granny : Off";
			Data_Grandpa.text = PlayerPrefs.GetInt("Grandpa") == 1 ? (PlayerPrefs.GetInt("GrandpaWP") == 1 ? "Grandpa : On (Shotgun)" : "Grandpa : On (Cane)") : "Grandpa : Off";
			Data_S.text = PlayerPrefs.GetInt("SlendrinaEnemy") != 0 ? "Slendrina : On" : "Slendrina : Off";
			Data_Extras.text = PlayerPrefs.GetInt("Extras") != 0 ? "Extras : On" : "Extras : Off";
			if (PlayerPrefs.GetInt("FlashL") == 1)
			{
				// Seed system: show the seed of the active layout.
				int version = PlayerPrefs.GetInt("CURVERSION");
				GameObject layout;
				if (PlayerPrefs.GetInt("Extras") == 1) layout = SeedSysExtra;
				else if (version == 2) layout = SeedSysMain;
				else if (version == 1) layout = SeedSys10;
				else if (version == 0) layout = SeedSys08;
				else return;
				var seed = layout ? layout.GetComponent<SeedManager>() : null;
				if (seed != null) Data_Preset.text = "Seed : " + seed.Seed.ToString();
			}
			else if (OM != null)
			{
				string[] presets = { "Preset : One", "Preset : Two", "Preset : Three", "Preset : Four", "Preset : Five" };
				for (int i = 0; i < presets.Length; i++)
					if (OM.PresetChoosenCurrent == i) { Data_Preset.text = presets[i]; return; }
			}
		}
		public void PauseGame()
		{
			if (pauseMenu != null) pauseMenu.SetActive(true);
			Granny2Enhanced.UI.GameHUDController.Instance?.SyncPauseMenu(true);
#if !UNITY_ANDROID
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.Confined;
#endif
			Time.timeScale = 0;
			IsPaused = true;
			if (ClickSound != null) ClickSound.volume = 1f;
		}
		public void ResumeGame()
		{
			if (pauseMenu != null) pauseMenu.SetActive(false);
			Granny2Enhanced.UI.GameHUDController.Instance?.SyncPauseMenu(false);
#if !UNITY_ANDROID
			Cursor.visible = false;
#endif
			Time.timeScale = 1f;
			IsPaused = false;
		}
		public void GoToMainMenu()
		{
			Time.timeScale = 1f;
#if !UNITY_ANDROID
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.Confined;
#endif
			IsPaused = false;
			SceneManager.LoadScene("Menu");
		}
		public void RestartP()
		{
			Time.timeScale = 1f;
#if !UNITY_ANDROID
			Cursor.visible = false;
#endif
			IsPaused = false;
			SceneManager.LoadScene("Scene");
		}
		public void SensitivitySlider()
		{
			PlayerPrefs.SetFloat("sensitivity", SensSlider.value);
			PlayerPrefs.Save();
		}
}
