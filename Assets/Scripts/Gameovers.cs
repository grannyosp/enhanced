using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Gameovers : MonoBehaviour
{
	public GameObject Scene1;
	public GameObject Scene2;
	public GameObject Scene3;
	public GameObject Scene4;
	public GameObject GrannyStuff;
	public GameObject GrandpaStuff;
	public GameObject GrannyThere;
	public GameObject Granpa;
	public Transform PosGrannyEnd_Maiden;
	public Transform PosGrandpaEnd_Maiden;
	public Transform PosGrannyEnd_Squid;
	public Transform PosGrandpaEnd_Squid;
	public Transform PosGrannyEnd_BY;
	public Transform PosGrandpaEnd_BY;
	public Transform PosGrannyEnd_Door;
	public GameObject BG;
	public GameObject OldB;
	public GameObject GameOverBox;
	public bool Fadin;
	public Image Black;
	public Color BlackColor;
	public bool AbleBlack;
	public float Speed;
	public float Speed2;
	public GameObject TextEnd;
	public GameObject BGN;
	public GameObject MainUIElem;
	public GameObject Oldteeth;
	public GameObject Creepyteeth;
	public GameObject HeliManualUI;
	public AI_Baby AIBaby;

		private static void SetActiveSafe(GameObject obj, bool active)
		{
			if (obj != null && obj.activeSelf != active)
				obj.SetActive(active);
		}
		public Gameovers() { Speed = 2f; Speed2 = 1.5f; }
		// Black overlay fades out while Fadin, otherwise fades in.
		private void Update()
		{
			if (!AbleBlack) return;
			if (Black != null) Black.color = BlackColor;
			Granny2Enhanced.UI.GameHUDController.Instance?.SetEndingBlackAlpha(BlackColor.a);
			float a = BlackColor.a + (Fadin ? -Time.deltaTime * Speed : Time.deltaTime * Speed2);
			BlackColor.a = Mathf.Clamp01(a);
		}
		public void GameOverCall()
		{
			if (Granny2Enhanced.UI.GameHUDController.Instance != null) Granny2Enhanced.UI.GameHUDController.Instance.HideForEnding();
			foreach (string name in new[] { "GrannyFreezeDoll(Clone)", "GrandpaFreezeDoll(Clone)", "Shotgun(Clone)", "GrannyRagdoll(Clone)", "GranpaRagdoll(Clone)" })
			{
				GameObject leftover = GameObject.Find(name);
				if (leftover != null) Destroy(leftover);
			}
			SetActiveSafe(GrannyThere, false);
			SetActiveSafe(Granpa, false);
			SetActiveSafe(OldB, false);
			if (Black != null) SetActiveSafe(Black.gameObject, true);
			if (BG != null && GameOverBox != null) BG.transform.parent = GameOverBox.transform;
			AbleBlack = true;
			StartCoroutine(GameOverStart());
			RenderSettings.fog = false;
			SetActiveSafe(MainUIElem, false);
			SetActiveSafe(HeliManualUI, false);
		}
		public void EndProcess()
		{
			if (Granny2Enhanced.UI.GameHUDController.Instance != null) Granny2Enhanced.UI.GameHUDController.Instance.HideForEnding();
			StartCoroutine(EndOver());
		}
		internal IEnumerator EndOver()
		{
			yield return new WaitForSeconds(2f);
			SetActiveSafe(TextEnd, true);
			Granny2Enhanced.UI.GameHUDController.Instance?.SetGameOverTextAlpha(1f);
			yield return new WaitForSeconds(4f);
			Image image = TextEnd != null ? TextEnd.GetComponent<Image>() : null;
			if (image != null) image.CrossFadeAlpha(0, 1.5f, false);
			Granny2Enhanced.UI.GameHUDController.Instance?.FadeGameOverTextAlpha(0f, 1.5f);
			yield return new WaitForSeconds(3.5f);
			SceneManager.LoadScene("Menu");
		}
		private void PlaceGranny(string anim, Transform pos)
		{
			if (GrannyThere == null) return;
			SetActiveSafe(GrannyThere, true);
			AI_Granny granny = GrannyThere.GetComponent<AI_Granny>();
			if (granny != null)
			{
				if (granny.EnemyVision != null) granny.EnemyVision.enabled = false;
				if (granny.Agent != null) granny.Agent.enabled = false;
				granny.enabled = false;
				if (granny.Anim != null)
				{
					if (granny.Idle != null) granny.Anim.Play(granny.Idle.name);
					granny.Anim.Play(anim);
				}
			}
			if (pos != null)
			{
				GrannyThere.transform.position = pos.position;
				GrannyThere.transform.rotation = pos.rotation;
			}
			SetActiveSafe(Oldteeth, false);
			SetActiveSafe(Creepyteeth, true);
		}
		private void PlaceGrandpa(string anim, Transform pos)
		{
			if (Granpa == null) return;
			SetActiveSafe(Granpa, true);
			AI_Grandpa grandpa = Granpa.GetComponent<AI_Grandpa>();
			if (grandpa != null)
			{
				if (grandpa.EnemyVision != null) grandpa.EnemyVision.enabled = false;
				if (grandpa.Agent != null) grandpa.Agent.enabled = false;
				if (grandpa.Anim != null) grandpa.Anim.Play(anim);
				grandpa.enabled = false;
				if (PlayerPrefs.GetInt("GrandpaWP") == 0) SetActiveSafe(grandpa.Cane, true);
				else if (PlayerPrefs.GetInt("GrandpaWP") == 1) SetActiveSafe(grandpa.Shotgun, true);
			}
			if (pos != null)
			{
				Granpa.transform.position = pos.position;
				Granpa.transform.rotation = pos.rotation;
			}
		}
		// The game-over scenes rotate: iron maiden, boat (squid), backyard (skipped once the baby is dead), front door.
		private IEnumerator GameOverStart()
		{
			yield return new WaitForSeconds(0);
			int which = PlayerPrefs.GetInt("GameOverWhich");
			if (which == 2 && AIBaby != null && AIBaby.Killed) which = 3;
			SetActiveSafe(GrannyStuff, true);
			SetActiveSafe(GrandpaStuff, true);
			switch (which)
			{
				case 0:
					SetActiveSafe(Scene1, true);
					PlaceGranny("MaidenEnding", PosGrannyEnd_Maiden);
					PlayerPrefs.SetInt("GameOverWhich", 1);
					PlaceGrandpa("MaidenEnding", PosGrandpaEnd_Maiden);
					break;
				case 1:
					SetActiveSafe(Scene2, true);
					PlaceGranny("BoatEnding", PosGrannyEnd_Squid);
					PlayerPrefs.SetInt("GameOverWhich", 2);
					PlaceGrandpa("BoatEnding", PosGrandpaEnd_Squid);
					break;
				case 2:
					SetActiveSafe(Scene3, true);
					if (AIBaby != null)
					{
						AIBaby.enabled = false;
						if (AIBaby.Agent != null) AIBaby.Agent.enabled = false;
						if (AIBaby.Anim != null && AIBaby.Idle != null) AIBaby.Anim.CrossFade(AIBaby.Idle.name);
					}
					PlaceGranny("BYEnding", PosGrannyEnd_BY);
					PlayerPrefs.SetInt("GameOverWhich", 3);
					PlaceGrandpa("Grandpa_Idle", PosGrandpaEnd_BY);
					break;
				case 3:
					SetActiveSafe(Scene4, true);
					PlaceGranny("DoorEnding", PosGrannyEnd_Door);
					var ag = GrannyThere != null ? GrannyThere.GetComponent<AI_Granny>() : null;
					if (ag != null) SetActiveSafe(ag.NormalWeapon, true);
					PlayerPrefs.SetInt("GameOverWhich", 0);
					break;
			}
			GameObject leftover = GameObject.Find("P_R_D(Clone)");
			if (leftover != null) Destroy(leftover);
		}
}
