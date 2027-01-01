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

public class HelicopterManager : MonoBehaviour
{
	public Escapes E;
	public GameObject Manual;
	public GameObject KeyHand;
	public GameObject HeadCheck;
	public Transform HeadInsideCam;
	public GameObject UIStart;
	public AudioSource Audio;
	public AudioClip StartAttempt;
	public PickRay Ray;
	public EscapeRouteChecks ERC;
	public bool HelicopterMotion;
	public bool WarnedNoManual;
	public Heliide TriggerHide;
	public Animation HeliShake;
	public Animation HeliAnim;
	public GameObject CrashSound;
	public GameObject FlySound;
	public Image BlackScreen;
	public GameObject AfterCrashObjs;
	public GameObject Player;
	public Transform OutsideHeli;
	public Animation RotorBlade;
	public GameObject LightSpot;
	public AudioSource HurtBody;
	public RayRemoveTraps RayBears;

		// Helicopter escape: with the key and a working helicopter, interact starts it. Without the manual the player
		// is warned once and then crashes; with it the helicopter flies away (Escapes.EscapeHelicopter).
		public bool IsStartVisible { get; private set; }
		private bool startRequested;
		public void RequestStart() { startRequested = true; }
		private void Start()
		{
		}
		private bool ConsumeStartRequest()
		{
			if (startRequested) { startRequested = false; return true; }
			if (Granny2Enhanced.Input.InputAssetManager.Instance.PrimaryInteractPressed) return true;
			return false;
		}
		private void Update()
		{
			bool active = HeadCheck != null && HeadCheck.activeSelf && !HelicopterMotion;
			IsStartVisible = active;
			if (HeadCheck == null || !HeadCheck.activeSelf) { if (UIStart != null) UIStart.SetActive(false); return; }
			if (UIStart != null) UIStart.SetActive(true);
			if (!ConsumeStartRequest() || HelicopterMotion) return;
			if (KeyHand == null || !KeyHand.activeSelf) { Ray?.TimedTextInitiate("I need a helicopter key"); return; }
			if (ERC == null || !ERC.HelicopterAvailable)
			{
				if (Audio != null && StartAttempt != null) Audio.PlayOneShot(StartAttempt);
				Ray?.TimedTextInitiate("I can not start the helicopter yet");
				return;
			}
			if (!ERC.TookManual && !WarnedNoManual)
			{
				WarnedNoManual = true;
				Ray?.TimedTextInitiate("I can't control a helicopter. this can wind up badly");
				return;
			}
			if (Audio != null && StartAttempt != null) Audio.PlayOneShot(StartAttempt);
			IsStartVisible = false;
			if (UIStart != null)
			{
				var img = UIStart.GetComponent<Image>();
				if (img != null) img.enabled = false;
			}
			KeyHand.SetActive(false);
			if (TriggerHide != null) { TriggerHide.InHeli = false; TriggerHide.Near = false; }
			if (HeliShake != null) HeliShake.Play("helicopterShake");
			if (RotorBlade != null) RotorBlade.CrossFade("HelicopterRotor");
			if (!ERC.TookManual)
			{
				if (Ray != null) Ray.OffHoldingItemLogic();
				HelicopterMotion = true;
				if (CrashSound != null) CrashSound.SetActive(true);
				StartCoroutine(TimerCrash());
				StartCoroutine(TimerSpeedUpRotorBlades());
				return;
			}
			if (E != null && E.MusicHelicopter != null) E.MusicHelicopter.SetActive(true);
			if (Ray != null) Ray.OffHoldingItemLogic();
			HelicopterMotion = true;
			if (FlySound != null) FlySound.SetActive(true);
			E?.InitiateHeli();
			StartCoroutine(TimerLeaveHouse());
			StartCoroutine(TimerSpeedUpRotorBlades());
		}
		private IEnumerator TimerSpeedUpRotorBlades()
		{
			yield return new WaitForSeconds(4f);
			foreach (float speed in new[] { 1.1f, 1.3f, 1.4f, 1.6f, 1.8f, 2.1f, 2.5f })
			{
				RotorBlade["HelicopterRotor"].speed = speed;
				if (speed == 2.5f) yield break;
				yield return new WaitForSeconds(1f);
			}
		}
		private IEnumerator TimerLeaveHouse()
		{
			yield return new WaitForSeconds(12f);
			HeliAnim.Play("HelicopterFly");
			yield return new WaitForSeconds(5.1f);
			E.EscapeHelicopter();
		}
		private IEnumerator TimerCrash()
		{
			yield return new WaitForSeconds(10.8f);
			HeliAnim.Play("HelicopterCrash");
			yield return new WaitForSeconds(12f);
			RotorBlade.Stop();
			if (BlackScreen != null) BlackScreen.CrossFadeAlpha(1f, .5f, false);
			Granny2Enhanced.UI.GameHUDController.Instance?.SetBlackStartAlpha(1f);
			HurtBody.volume = 0;
			HeliShake.Stop();
			yield return new WaitForSeconds(3.5f);
			AfterCrashObjs.SetActive(true);
			TriggerHide.ExitByForce();
			TriggerHide.gameObject.SetActive(false);
			Player.GetComponent<CharacterController>().enabled = false;
			Player.transform.position = OutsideHeli.position;
			Player.GetComponent<MobileFPS>().ResetRotation();
			Player.GetComponent<CharacterController>().enabled = true;
			Player.GetComponent<FallingHolder>().HandleLanding(true);
			yield return new WaitForSeconds(2f);
			if (BlackScreen != null) BlackScreen.CrossFadeAlpha(0f, 1f, false);
			Granny2Enhanced.UI.GameHUDController.Instance?.SetBlackStartAlpha(0f);
			HurtBody.volume = .7f;
		}
}
