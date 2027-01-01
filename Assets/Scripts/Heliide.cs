using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Heliide : MonoBehaviour
{
	public PlayerStatus PlayerStatus;
	public bool InHeli;
	public bool Near;
	public Image ButtonSprite;
	public Sprite InSprite;
	public Sprite OutSprite;
	public AudioSource Audio;
	public Transform PlayerNewPos;
	public GameObject Player;
	public GameObject OriginalCam;
	public GameObject CamInside;
	public GameObject CamHand;
	public float TimerAgain;
	public float MaxAgain;
	public FollowHand Handheld;
	public Canvas Canvas;
	public PickRay RayP;
	public PlayerStatus StatusPL;
	public AI_Slendrina AISlendrina;

		public bool IsPromptVisible { get; private set; }
		public Sprite CurrentPromptSprite { get; private set; }
		private bool hideRequested;
		public void RequestHideToggle() { hideRequested = true; }
		private void Start()
		{
		}
		private bool ConsumeHideRequest()
		{
			if (hideRequested) { hideRequested = false; return true; }
			if (Granny2Enhanced.Input.InputAssetManager.Instance.PrimaryInteractPressed) return true;
			return false;
		}
		// Hiding inside the helicopter (touch button to get in/out).
		private void Update()
		{
			if (TimerAgain < MaxAgain) TimerAgain += Time.deltaTime;
			bool ready = TimerAgain >= MaxAgain;
			Sprite desiredSprite = InHeli ? OutSprite : InSprite;
			CurrentPromptSprite = desiredSprite;
			if (ButtonSprite != null)
			{
				ButtonSprite.enabled = ready;
				ButtonSprite.sprite = desiredSprite;
			}
			CrouchHolder crouch = Player != null ? Player.GetComponent<CrouchHolder>() : null;
			bool canShow = Near && StatusPL != null && !StatusPL.IsJumpscared && !StatusPL.Killed
				&& crouch != null && crouch.Starter && (AISlendrina == null || !AISlendrina.PlayerCaughtAttention);
			IsPromptVisible = canShow && ready;
			if (canShow)
			{
				if (ButtonSprite != null) ButtonSprite.gameObject.SetActive(true);
				if (!ConsumeHideRequest() || TimerAgain <= .9f || Paused.IsPaused) return;
				if (!InHeli)
				{
					if (RayP != null && RayP.T_HighlightItem != null) RayP.T_HighlightItem.SetActive(false);
					Player.SetActive(false);
					Player.GetComponent<MobileFPS>().ResetRotation();
					Player.transform.position = PlayerNewPos.position;
					Player.transform.rotation = PlayerNewPos.rotation;
					if (Canvas != null) Canvas.enabled = false;
					TimerAgain = 0;
					if (Handheld != null) Handheld.Head = CamHand;
					if (CamInside != null) CamInside.SetActive(true);
					InHeli = true;
				}
				else
				{
					Player.SetActive(true);
					if (Handheld != null) Handheld.Head = OriginalCam;
					TimerAgain = 0;
					if (Canvas != null) Canvas.enabled = true;
					crouch.StopCrouch();
					if (CamInside != null) CamInside.SetActive(false);
					InHeli = false;
				}
				if (Audio != null) Audio.Play();
				return;
			}
			if (ButtonSprite != null) ButtonSprite.gameObject.SetActive(false);
		}
		public void DisableDeath()
		{
			if (Handheld != null) Handheld.Head = OriginalCam;
			TimerAgain = 0;
			if (Canvas != null) Canvas.enabled = true;
		}
		public void ExitByForce()
		{
			if (Player != null) Player.SetActive(true);
			if (Handheld != null) Handheld.Head = OriginalCam;
			TimerAgain = 0;
			if (Canvas != null) Canvas.enabled = true;
			if (CamInside != null) CamInside.SetActive(false);
		}
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag == "Player") Near = true;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") Near = false;
		}
}
