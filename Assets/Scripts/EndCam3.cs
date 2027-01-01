using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class EndCam3 : MonoBehaviour
{
	public GameObject BloodScreen;
	public Image Black;
	public Gameovers GO;
	public GameObject GrandpaVoice;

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
}
