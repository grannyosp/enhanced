using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CrouchHolder : MonoBehaviour
{
	[Header("Core")]
	public CharacterController controller;
	public MobileFPS FPS2;
	public FallingHolder HolderF;
	public FootStep StepsHold;
	public KeyCode CrouchKey;
	public Transform checkGround;
	[Header("Animations")]
	public Animation Cam;
	public Animation Anim;
	[Header("Audio")]
	public AudioClip C;
	public AudioClip S;
	public AudioSource Hold;
	[Header("Crouch/Stand State")]
	public bool On1;
	public bool On2;
	public bool isCrouching;
	public bool IsCrouched;
	public bool Starter;
	public bool Disabled;
	[Header("Above Obstacle Check")]
	public Transform UpCheck;
	public float RadiusSphere;
	public float RadiusSphere2;
	public float RadiusSphere3;
	public bool IsBelow;
	public LayerMask MasksCrouch;
	[Header("Character Controller (Unusued)")]
	public Vector3 originalCenter;
	public float originalHeight;
	public Vector3 originalPosition;

	private PlayerCrouch _playerCrouch;

	public CrouchHolder()
	{
		Starter = true;
		RadiusSphere = .5f;
		RadiusSphere2 = .5f;
		RadiusSphere3 = 2f;
	}

	private void Start()
	{
		if (controller != null)
		{
			originalCenter = controller.center;
			originalHeight = controller.height;
		}
		EnsurePlayerCrouch();
	}

	private PlayerCrouch EnsurePlayerCrouch()
	{
		if (_playerCrouch == null)
		{
			_playerCrouch = GetComponent<PlayerCrouch>();
			if (_playerCrouch == null) _playerCrouch = gameObject.AddComponent<PlayerCrouch>();
			_playerCrouch.Initialize(this, FPS2 != null ? FPS2 : GetComponent<MobileFPS>());
		}
		return _playerCrouch;
	}

	public void ToggleCrouch()
	{
		if ((HolderF != null && (HolderF.isLanding || HolderF.isFalling)) || Disabled || Paused.IsPaused)
			return;
		var pc = EnsurePlayerCrouch();
		pc.Disabled = Disabled;
		pc.ToggleCrouch();
	}

	private void Update()
	{
		// Keep footstep floor detection active; crouch input and smooth transitions live in PlayerCrouch.
		if (checkGround != null && StepsHold != null)
		{
			if (Physics.Raycast(checkGround.transform.position, Vector3.down, out RaycastHit hit, 1f))
			{
				UnityEngine.Debug.DrawRay(checkGround.transform.position, Vector3.down * hit.distance, Color.green);
				if (hit.collider.CompareTag("golv") || hit.collider.CompareTag("Noice")) WhichFloor(false, true, false);
				else if (hit.collider.CompareTag("water")) WhichFloor(false, false, true);
				else if (hit.collider.CompareTag("grass")) WhichFloor(true, false, false);
			}
		}

		if (_playerCrouch != null)
		{
			IsCrouched = _playerCrouch.IsCrouched;
			isCrouching = _playerCrouch.IsCrouched;
			Starter = true;
		}
	}

	public bool CanStandUp()
	{
		return EnsurePlayerCrouch().CanStandUp();
	}

	public void WhichFloor(bool outside, bool house, bool water)
	{
		if (StepsHold == null) return;
		StepsHold.Outside = outside;
		StepsHold.House = house;
		StepsHold.Water = water;
	}

	public void StartCrouch()
	{
		EnsurePlayerCrouch().StartCrouch();
	}

	public void StopCrouch()
	{
		EnsurePlayerCrouch().StopCrouch();
	}

	public void ResetToStanding()
	{
		EnsurePlayerCrouch().ForceStandForJumpscare();
	}

	public void CrouchStopJumpscare()
	{
		EnsurePlayerCrouch().ForceStandForJumpscare();
	}
}
