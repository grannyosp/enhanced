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

public class SquidAttack : MonoBehaviour
{
	public bool GotIn;
	public float TimerCatch;
	public AudioClip Splash;
	public GameObject Monster;
	public Animation MonsterAnim;
	public Transform CatchPlayerPos;
	public AudioSource AttackS;
	public PlayerStatus PS;
	public GameObject SplashRev;
	public Transform PosBack;
	public AI_Granny Granny;
	public AI_Grandpa Grandpa;
	public FootStep F;

		// Walking into the lake: the squid grabs and eats the player (Granny and Grandpa stop), then dives back.
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag == "Player" && !GotIn)
			{
				if (PlayerPrefs.GetInt("Granny") == 1) Granny.StopAI();
				if (PlayerPrefs.GetInt("Grandpa") == 1) Grandpa.StopAI();
				StartCoroutine(CatchWaiter());
				GotIn = true;
				AudioSource.PlayClipAtPoint(Splash, other.transform.position);
				PS.Player.GetComponent<MobileFPS>().InWeb = true;
				PS.Player.GetComponent<MobileFPS>().CanFade = true;
				F.Water = true;
				F.House = false;
			}
			if (other.gameObject.tag == "granny" && !GetComponent<AudioSource>().isPlaying) GetComponent<AudioSource>().Play();
			if (other.gameObject.tag == "granpa" && !GetComponent<AudioSource>().isPlaying) GetComponent<AudioSource>().Play();
		}
		private IEnumerator CatchWaiter()
		{
			yield return new WaitForSeconds(TimerCatch);
			if (Monster != null)
			{
				Monster.SetActive(true);
				if (CatchPlayerPos != null) Monster.transform.position = CatchPlayerPos.position;
			}
			if (MonsterAnim != null) MonsterAnim.Play("attack");
			if (AttackS != null) AttackS.Play();
			if (PS != null)
			{
				PS.SquidDeath();
				AnimationClip eatenClip = PS.FindPlayerClip("playerEaten_0") ?? PS.FindPlayerClip("PlayerEaten");
				if (eatenClip != null && PS.ShakeAnim != null)
				{
					if (PS.ShakeAnim.GetClip(eatenClip.name) == null)
						PS.ShakeAnim.AddClip(eatenClip, eatenClip.name);
					PS.ShakeAnim.Play(eatenClip.name);
				}
			}
			yield return new WaitForSeconds(6f);
			if (Monster != null && PosBack != null) Monster.transform.position = PosBack.position;
			if (MonsterAnim != null) MonsterAnim.Play("idle_0");
			GotIn = false;
		}
}
