using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Ladder_Trigger : MonoBehaviour
{
	public RayRemoveTraps RayTraps;
	public GameObject Player;
	public GameObject LadderInteractive;
	public GameObject ClimbingSound;
	public bool PlayerClose;
	public bool Climbing;
	public float ForwardSlipSpeed;
	public float SpeedClimb;
	public float CurrentVerticalPosPlayer;

		public bool IsClimbVisible { get; private set; }
		private static Ladder_Trigger _activeLadder;
		public static bool IsAnyClimbing => _activeLadder != null && _activeLadder.Climbing;

		private bool climbRequested;
		private CharacterController _playerController;

		public void RequestClimb() { climbRequested = true; }

		private void Start()
		{
			ForwardSlipSpeed = 0f;
			if (Player != null)
				_playerController = Player.GetComponent<CharacterController>();
		}

		private void OnDisable()
		{
			if (_activeLadder == this)
				_activeLadder = null;
		}

		private void OnDestroy()
		{
			if (_activeLadder == this)
				_activeLadder = null;
		}

		private bool ConsumeClimbRequest()
		{
			if (climbRequested) { climbRequested = false; return true; }
			if (Granny2Enhanced.Input.InputAssetManager.Instance.PrimaryInteractPressed) return true;
			return false;
		}

		// Near the ladder, looking at it and standing still on the ground: interact starts climbing (up, and onto the
		// top once ForwardTravel sets the slip speed).
		private void Update()
		{
			if (Player == null) return;
			CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
			FallingHolder falling = Player.GetComponent<FallingHolder>();
			MobileFPS fps = Player.GetComponent<MobileFPS>();
			if (crouch == null || falling == null || fps == null) return;

			if (PlayerClose && RayTraps != null && RayTraps.LadderHit && crouch.Starter && !falling.isFalling && !falling.isLanding && !Climbing
				&& fps.isAllowedToMove && !crouch.Disabled)
			{
				IsClimbVisible = true;
				if (LadderInteractive != null) LadderInteractive.SetActive(true);
				if (ConsumeClimbRequest())
				{
					Climbing = true;
					IsClimbVisible = false;
					_activeLadder = this;
					climbRequested = false;
					fps.isAllowedToMove = false;
					crouch.Disabled = true;
					if (ClimbingSound != null) ClimbingSound.SetActive(true);
					falling.isFalling = false;
					falling.fallDuration = 0f;
					falling.DurateCan = 0f;
					if (falling.Falling != null) falling.Falling.volume = 0f;
					if (_playerController == null) _playerController = Player.GetComponent<CharacterController>();
					var pm = Player.GetComponent<PlayerMovement>();
					if (pm != null) pm.ResetVelocity();
				}
			}
			else
			{
				IsClimbVisible = false;
				if (LadderInteractive != null) LadderInteractive.SetActive(false);
			}

			if (!Climbing) return;

			_activeLadder = this;
			Vector3 delta = new Vector3(0f, SpeedClimb, ForwardSlipSpeed) * Time.deltaTime;
			if (_playerController == null) _playerController = Player.GetComponent<CharacterController>();
			if (_playerController != null && _playerController.enabled)
			{
				_playerController.Move(delta);
			}
			else
			{
				Player.transform.position += delta;
			}
		}

		public void ForwardTravel()
		{
			ForwardSlipSpeed = 3.3f;
		}

		public void StopClimbing()
		{
			Climbing = false;
			if (_activeLadder == this) _activeLadder = null;
			if (Player != null)
			{
				var fps = Player.GetComponent<MobileFPS>();
				if (fps != null) fps.isAllowedToMove = true;
				var crouch = Player.GetComponent<CrouchHolder>();
				if (crouch != null) crouch.Disabled = false;
				var pm = Player.GetComponent<PlayerMovement>();
				if (pm != null) pm.ResetVelocity();
			}
			if (ClimbingSound != null) ClimbingSound.SetActive(false);
			ForwardSlipSpeed = 0f;
		}

		public void ForcedStopClimbing()
		{
			Climbing = false;
			if (_activeLadder == this) _activeLadder = null;
			if (ClimbingSound != null) ClimbingSound.SetActive(false);
			ForwardSlipSpeed = 0f;
		}

		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag == "Player") PlayerClose = true;
		}

		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") PlayerClose = false;
		}
}
