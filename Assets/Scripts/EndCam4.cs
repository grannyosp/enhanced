using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class EndCam4 : MonoBehaviour
{
	public GameObject BloodScreen;
	public Image Black;
	public Gameovers GO;
	public GameObject GrandpaVoice;
	public GameObject GrannyVoice;
	public GameObject BatHitCeiling;
	public GameObject Electrocuted;
	public GameObject GridClosed;
	public GameObject GridOpen;
	public GameObject SmokeInitiate;

		private void Start()
		{
			if (Electrocuted != null) Electrocuted.SetActive(false);
			if (GridOpen != null) GridOpen.SetActive(false);
			if (GridClosed != null) GridClosed.SetActive(true);
		}
		public void BloodSc()
		{
			if (BloodScreen != null) BloodScreen.SetActive(true);
			Granny2Enhanced.UI.GameHUDController.Instance?.SetEndingBloodVisible(true);
		}
		public void Fade()
		{
			if (GO != null) GO.Fadin = true;
		}
		public void FadeOut()
		{
			if (GO != null) GO.Fadin = false;
		}
		public void Send()
		{
			if (GO != null) GO.EndProcess();
		}
		public void GrandpaNoisy()
		{
			if (GrandpaVoice != null) GrandpaVoice.SetActive(true);
		}
		public void GrannyNoisy()
		{
			if (GrannyVoice != null) GrannyVoice.SetActive(true);
		}
		public void BatNoisy()
		{
			if (BatHitCeiling != null) BatHitCeiling.SetActive(true);
		}
		public void InShock()
		{
			if (Electrocuted != null) Electrocuted.SetActive(true);
			if (SmokeInitiate != null) SmokeInitiate.SetActive(true);
		}
}
