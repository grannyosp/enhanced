using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MobileFPS : MonoBehaviour
{
	[Header("Core")]
	public Transform playerCamera;
	public CharacterController characterController;
	public Camera playerCamera2;
	public Transform CamPivot;
	[Header("Movement Related")]
	public float moveSpeed;
	public float SpeedMove;
	public float SpeedMoveCrouch;
	public float FallSpeed;
	public bool isMoving;
#pragma warning disable 0169
	private Vector3 moveDirection;
#pragma warning restore 0169
	[Header("Camera Rotate")]
	public float cameraRotationSpeed;
	public float maxXRotation;
	public float minXRotation;
	public Animation CameraAnim;
	public bool RotateXReser;
	public float rotationX;
	public float SpeedFade;
	[Header("Player Status")]
	public bool IsCrouched;
	public bool isAllowedToMove;
	public bool AbleToMove;
	public bool CanFade;
	public bool CamK;
	public bool InWeb;
	[Header("Ground Checking")]
	public Transform groundCheck;
	public float groundCheckRadius;
	public LayerMask groundLayerMask;
	[Header("Other Components")]
	public FallingHolder FallingHolder;
	public PlayerStatus PS;
	public Days SystemDay;
	[Header("Platform Related")]
	public GameObject PlayerStuff;
	public bool InElev;
	public float ElevatorYAxis;
	public Vector3 LastElevPos;
	public GameObject ElevatorObj;
	public bool WasOnPlatform;

	private PlayerMovement _playerMovement;
	private PlayerLook _playerLook;
	private PlayerCrouch _playerCrouch;
	private PlayerInteraction _playerInteraction;

	public MobileFPS()
	{
		moveSpeed = 5f;
		SpeedMove = 6f;
		SpeedMoveCrouch = 2.8f;
		FallSpeed = 9.81f;
		cameraRotationSpeed = 2f;
		maxXRotation = 80f;
		minXRotation = -80f;
		isAllowedToMove = true;
		AbleToMove = true;
		CamK = true;
		groundCheckRadius = 0.1f;
	}

	private void Awake()
	{
		cameraRotationSpeed = PlayerPrefs.GetFloat(GameSettingsKeys.Sensitivity, 2f);
		InstallModularComponents();
	}

	private void Start()
	{
		InstallModularComponents();
	}

	private void InstallModularComponents()
	{
		if (_playerCrouch == null)
		{
			_playerCrouch = GetComponent<PlayerCrouch>();
			if (_playerCrouch == null) _playerCrouch = gameObject.AddComponent<PlayerCrouch>();
			_playerCrouch.Initialize(GetComponent<CrouchHolder>(), this);
		}
		if (_playerMovement == null)
		{
			_playerMovement = GetComponent<PlayerMovement>();
			if (_playerMovement == null) _playerMovement = gameObject.AddComponent<PlayerMovement>();
			_playerMovement.Initialize(this, _playerCrouch);
		}
		if (_playerLook == null)
		{
			_playerLook = GetComponent<PlayerLook>();
			if (_playerLook == null) _playerLook = gameObject.AddComponent<PlayerLook>();
			_playerLook.Initialize(this);
		}
		if (_playerInteraction == null)
		{
			_playerInteraction = GetComponent<PlayerInteraction>();
			if (_playerInteraction == null) _playerInteraction = gameObject.AddComponent<PlayerInteraction>();
			_playerInteraction.Initialize(PS);
		}
	}

	private void Update()
	{
		// Keep legacy head-bob Animation in sync if present and no HeadBobController is attached.
		if (CameraAnim != null && CameraAnim.GetComponent<HeadBobController>() == null)
		{
			if (Paused.IsPaused || !isAllowedToMove || !AbleToMove || !isMoving)
			{
				if (CameraAnim.GetClip("idle") != null) CameraAnim.CrossFade("idle");
			}
			else
			{
				float bobSpeed = IsCrouched ? 0.7f : 1f;
				if (CameraAnim["HeadBobAnimation"] != null) CameraAnim["HeadBobAnimation"].speed = bobSpeed;
				if (CameraAnim["HeadBobAnimation2"] != null) CameraAnim["HeadBobAnimation2"].speed = bobSpeed;
				if (CameraAnim["HeadBobAnimation3"] != null) CameraAnim["HeadBobAnimation3"].speed = bobSpeed;
				string bob = HeadBobForDay();
				if (bob != null && CameraAnim.GetClip(bob) != null)
					CameraAnim.CrossFade(bob);
			}
		}
	}

	private string HeadBobForDay()
	{
		if (!GameSettingsKeys.GetBool(GameSettingsKeys.LimpingEnabled, false))
			return "HeadBobAnimation";

		float day = SystemDay != null ? SystemDay.CurrentDay : 1f;
		if (day == 1f || day == 2f || day == 6f) return "HeadBobAnimation";
		if (day == 3f) return "HeadBobAnimation2";
		if (day == 4f || day == 5f) return "HeadBobAnimation3";
		return null;
	}

	public void ApplyFinalMovements() { }
	public void HandleVerticalMovement() { }

	public void AdjustSpeed(float newSpeed)
	{
		cameraRotationSpeed = newSpeed;
		if (_playerLook != null) _playerLook.SetSensitivity(newSpeed);
	}

	public void ReserRotation()
	{
		CanFade = true;
	}

	public void DragHead()
	{
		if (_playerLook != null) _playerLook.DragHead(0.35f);
	}

	public void ResetRotationSlendrina()
	{
		if (CameraAnim != null) CameraAnim.enabled = false;
		if (_playerLook != null) _playerLook.SyncPitchFromCamera();
		else if (playerCamera != null)
		{
			rotationX = playerCamera.localRotation.x;
			playerCamera.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
		}
		if (CameraAnim != null) CameraAnim.enabled = true;
	}

	public void ResetRotation()
	{
		if (CameraAnim != null) CameraAnim.enabled = false;
		rotationX = 0f;
		if (_playerLook != null) _playerLook.ResetLook();
		else if (playerCamera != null) playerCamera.localRotation = Quaternion.identity;
		if (CameraAnim != null) CameraAnim.enabled = true;
	}

	public void OnControllerColliderHit(ControllerColliderHit OBJ)
	{
		Rigidbody body = OBJ.collider.GetComponent<Rigidbody>();
		if (body != null && !body.isKinematic && OBJ.moveDirection.y >= -0.2f)
		{
			body.linearVelocity = new Vector3(OBJ.moveDirection.x * 3.6f, 0f, OBJ.moveDirection.z * 3.6f);
		}
	}
}
