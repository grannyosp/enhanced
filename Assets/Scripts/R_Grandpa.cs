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

public class R_Grandpa : MonoBehaviour
{
	public GameObject[] ObjectsDisable;
	public Renderer Skin;
	public Color GrandpaDarken;
	public Color SkinC;
	public float TimerFade;
	public float TimerGone;
	public bool Fadin;
	public Texture_Changing TC;
	public GameObject EC;
	public GameObject Cane;
	public GameObject Shotgun;
	public GameObject SecurityKeyNeck;
	public bool Electrocuted;
	public GameObject Shock;
	public Animation AnimHead;

		public R_Grandpa() { TimerFade = 0.2f; }
		// Grandpa's knocked-out body: holds his weapon (cane, or the shotgun if he still has it) and the security key.
		private void Start()
		{
			EC = GameObject.Find("EnemyController");
			var controller = EC.GetComponent<EnemyController>();
			if (PlayerPrefs.GetInt("GrandpaWP") == 0) Cane.SetActive(true);
			else if (PlayerPrefs.GetInt("GrandpaWP") == 1 && controller.ShotgunGrandpa.activeSelf) Shotgun.SetActive(true);
			if (!controller.SecurityKeyTaken) SecurityKeyNeck.SetActive(true);
			StartCoroutine(TimerGo());
			if (Electrocuted)
			{
				Shock.SetActive(true);
				AnimHead.Play("GrandpaSleepShock");
			}
			Skin.material.color = GrandpaDarken;
		}
		private bool transparentApplied;
		private void Update()
		{
			if (Fadin)
			{
				if (!transparentApplied) { transparentApplied = true; URPRenderHelpers.MakeMaterialTransparent(Skin.material); }
				Skin.material.color = SkinC;
				SkinC.a -= Time.deltaTime * TimerFade;
			}
			SkinC.a = Mathf.Clamp01(SkinC.a);
		}
		private IEnumerator TimerGo()
		{
			yield return new WaitForSeconds(TimerGone);
			TC.enabled = false;
			Fadin = true;
			if (!transparentApplied) { transparentApplied = true; URPRenderHelpers.MakeMaterialTransparent(Skin.material); }
			Skin.material.mainTexture = null;
			foreach (GameObject o in ObjectsDisable)
			{
				if (o == null) break;
				o.SetActive(false);
				if (Shotgun != null) Destroy(Shotgun);
			}
			yield return new WaitForSeconds(3f);
			Destroy(gameObject);
		}
}
