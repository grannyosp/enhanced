using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/EndCam1_1.c (Granny 2 Enhanced, IL2CPP x64).
public partial class EndCam1_1
{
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
		public void MaidenLogic()
		{
			if (IM != null) IM.SwitchIt();
		}
		public void Send()
		{
			if (GO != null) GO.EndProcess();
		}
		public void LaughterOn()
		{
			if (GrannyLaughter != null) GrannyLaughter.SetActive(true);
		}
}
