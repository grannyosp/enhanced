using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/BedHide.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny Legacy port).
public partial class BedHide
{
	public BedHide() { Bed = 1; MaxAgain = 2; }
	private void SetInBed(bool value)
	{
	    if (Bed == 1) PlayerStatus.InBed1 = value;
	    else if (Bed == 2) PlayerStatus.InBed2 = value;
	    else if (Bed == 3) PlayerStatus.InBed3 = value;
	    else if (Bed == 4) PlayerStatus.InBed4 = value;
	    else if (Bed == 5) PlayerStatus.InBed5 = value;
	}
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
	private void Update()
	{
	    NearBed = HideSpot.StillNear(this, Player, NearBed, InBed);
	    if (TimerAgain < MaxAgain) TimerAgain += Time.deltaTime;
	    bool ready = TimerAgain >= MaxAgain;
	    Sprite desiredSprite = InBed ? OutSprite : InSprite;
	    CurrentPromptSprite = desiredSprite;
	    if (ButtonSprite != null)
	    {
	        ButtonSprite.enabled = ready;
	        ButtonSprite.sprite = desiredSprite;
	    }
	    bool canShow = NearBed && StatusPL != null && !StatusPL.IsJumpscared && !StatusPL.Killed
	        && Player != null && Player.GetComponent<CrouchHolder>() != null && Player.GetComponent<CrouchHolder>().Starter
	        && (AISlendrina == null || !AISlendrina.PlayerCaughtAttention);
	    IsPromptVisible = canShow && ready;
	    if (canShow)
	    {
	        if (ButtonSprite != null) ButtonSprite.gameObject.SetActive(true);
	        if (!ConsumeHideRequest() || TimerAgain <= .9f || Paused.IsPaused) return;
	        if (!InBed)
	        {
	            HideSpot.Enter(GrannyEye, GrandpaEye);
	            if (RayP != null && RayP.T_HighlightItem != null) RayP.T_HighlightItem.SetActive(false);
	            Player.SetActive(false);
	            var fps = Player ? Player.GetComponent<MobileFPS>() : null;
	            if (!fps) return;
	            fps.ResetRotation();
	            Player.transform.position = PlayerNewPos.position;
	            Player.transform.rotation = PlayerNewPos.rotation;
	            SetInBed(true);
	            if (Canvas != null) Canvas.enabled = false;
	            TimerAgain = 0;
	            if (Handheld != null) Handheld.Head = CamHand;
	            if (CamInside != null) CamInside.SetActive(true);
	            InBed = true;
	            if (Audio != null && GetIn != null) Audio.PlayOneShot(GetIn);
	        }
	        else
	        {
	            Player.SetActive(true);
	            if (Handheld != null) Handheld.Head = OriginalCam;
	            TimerAgain = 0;
	            SetInBed(false);
	            if (Canvas != null) Canvas.enabled = true;
	            var crouch = Player ? Player.GetComponent<CrouchHolder>() : null;
	            if (!crouch) return;
	            crouch.StopCrouch();
	            if (CamInside != null) CamInside.SetActive(false);
	            InBed = false;
	            if (Audio != null && GetOut != null) Audio.PlayOneShot(GetOut);
	            if (GrannyEye != null) GrannyEye.PlayerSpotted = false;
	            if (GrandpaEye != null) GrandpaEye.PlayerSpotted = false;
	        }
	        return;
	    }
	    if (ButtonSprite != null) ButtonSprite.gameObject.SetActive(false);
	}
	public void DisableDeath() { if (Handheld != null) Handheld.Head = OriginalCam; TimerAgain = 0; if (Canvas != null) Canvas.enabled = true; }
	private void OnTriggerEnter(Collider other) { if (other.gameObject.CompareTag("Player")) NearBed = true; }
	private void OnTriggerExit(Collider other) { if (other.gameObject.CompareTag("Player")) NearBed = false; }
}
