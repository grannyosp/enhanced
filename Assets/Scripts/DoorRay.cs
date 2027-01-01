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

public class DoorRay : MonoBehaviour
{
	[Header("Main Components")]
	public float RaycastDis;
	public GameObject Ring;
	public bool buttonClicked;
	public GameObject Player;
	public PickRay PickRay;
	public PlayerStatus PlayerStatus;
	public HandleObjects OM;
	public KeyCode InteractKey;
	public ScreenEffects ScreenEffects;
	public WindowJumping WJ;
	public JumpWindowTrigger JWT;
	[Header("Noisy Points Related")]
	public GameObject NoiseGranny;
	public GameObject NoiseGrandpa;
	public Transform ToiletNoiseSpawn;
	public Transform PianoNoiseSpawn;
	[Header("Sound effects")]
	public AudioSource Audio;
	public AudioClip Radio;
	public AudioClip PickFlashlight;
	[Header("Others")]
	public Security S;
	public BGManager BG;
	public FlashLightManager FLM;
	public GameObject ScrewOutHandwheelName;
	public GameObject GridClose;
	public GameObject GridOpen;
	public Transform SpawnGridNoises;
	public EscapeRouteChecks ERC;

		public DoorRay() { RaycastDis = 5f; }
		public bool IsHoveringDoor { get; private set; }
		public void RequestInteract() { buttonClicked = true; }
		private void Start()
		{
		}
		// Shows the interact ring; returns true when the player pressed interact this frame (consumes the press).
		private bool ShowRing()
		{
			IsHoveringDoor = true;
			if (PickRay != null && PickRay.T_HighlightItem != null) PickRay.T_HighlightItem.SetActive(false);
			if (Ring != null) Ring.SetActive(true);
			if (Granny2Enhanced.Input.InputAssetManager.Instance.PrimaryInteractPressed)
			{
				buttonClicked = false;
				return true;
			}
			if (!buttonClicked) return false;
			buttonClicked = false;
			return true;
		}
		// The interact ray for doors, drawers, windows and the house's interactive objects.
		private void Update()
		{
			IsHoveringDoor = false;
			if (Paused.IsPaused) return;
			FallingHolder falling = Player.GetComponent<FallingHolder>();
			Vector3 forward = transform.TransformDirection(Vector3.forward);
			UnityEngine.Debug.DrawRay(transform.position, forward * RaycastDis, Color.green);
			RaycastHit hit;
			if (!Physics.Raycast(transform.position, forward, out hit, RaycastDis) || (falling != null && (falling.isFalling || falling.isLanding)) || (WJ != null && WJ.IsJumping) || (PlayerStatus != null && PlayerStatus.IsJumpscared))
			{
				if (Ring != null) Ring.SetActive(false);
				return;
			}
			GameObject target = hit.collider.gameObject;
			DoorLogic door = target.GetComponent<DoorLogic>();
			if (door && !door.AnimatedObject.isPlaying && target.name != "DoorHouseSecurity")
			{
				if (!ShowRing()) return;
				door.OpeningClosingAttempts();
				if (Ring != null) Ring.SetActive(false);
				return;
			}
			Animated animated = target.GetComponent<Animated>();
			if (animated && !animated.AnimatedObject.isPlaying)
			{
				if (!ShowRing()) return;
				animated.OpeningClosingAttempts();
				if (Ring != null) Ring.SetActive(false);
				return;
			}
			CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
			Animation targetAnim = target.GetComponent<Animation>();
			bool windowFree = target.name == "WindowOpen" && JWT != null && JWT.PlayerNear && (targetAnim == null || !targetAnim.isPlaying)
				&& crouch != null && (crouch.Anim == null || !crouch.Anim.isPlaying) && !crouch.IsCrouched;
			if (windowFree && !BG.InOutside)
			{
				if (!ShowRing()) return;
				WJ.JumpOutside();
				if (Ring != null) Ring.SetActive(false);
				return;
			}
			if (windowFree && BG.InOutside)
			{
				if (!ShowRing()) return;
				WJ.JumpInside();
				if (Ring != null) Ring.SetActive(false);
				return;
			}
			if (target.name == "FlashLightOnGround")
			{
				if (!ShowRing()) return;
				if (Ring != null) Ring.SetActive(false);
				Audio.PlayOneShot(PickFlashlight);
				target.SetActive(false);
				FLM.InHandFlashLight.SetActive(true);
				return;
			}
			if (target.name == "PlayColliderPiano")
			{
				// The piano is loud: Granny comes.
				if (!ShowRing()) return;
				hit.collider.GetComponent<AudioSource>().Play();
				Instantiate(NoiseGranny, PianoNoiseSpawn.position, Quaternion.identity);
				return;
			}
			if (target.name == "CamButtonPress" && !S.Running)
			{
				if (!ShowRing()) return;
				hit.collider.GetComponent<AudioSource>().Play();
				S.StartTheProcess();
				return;
			}
			if (target.name == "ScreenChangeInteract" && !S.EndProcessing && S.Running && !hit.collider.GetComponent<AudioSource>().isPlaying)
			{
				if (!ShowRing()) return;
				hit.collider.GetComponent<AudioSource>().Play();
				S.SwitchCamera();
				return;
			}
			IronMaiden maiden = target.GetComponent<IronMaiden>();
			if (maiden && !maiden.Noisy.isPlaying)
			{
				if (!ShowRing()) return;
				maiden.SwitchIt();
				return;
			}
			Interactive interactive = hit.collider.GetComponent<Interactive>();
			AudioSource sound = hit.collider.GetComponent<AudioSource>();
			if (interactive && interactive.enabled && sound && !sound.isPlaying)
			{
				if (!ShowRing()) return;
				interactive.Interacted();
				// Noisy interactions call the enemies.
				if (target.name == "MicroDoor") Instantiate(NoiseGranny, target.transform.position, Quaternion.identity);
				if (target.name == "NoisyToilet")
				{
					Instantiate(NoiseGranny, ToiletNoiseSpawn.position, Quaternion.identity);
					Instantiate(NoiseGrandpa, ToiletNoiseSpawn.position, Quaternion.identity);
				}
				return;
			}
			DoorLockHandle lockHandle = hit.collider.GetComponent<DoorLockHandle>();
			if (lockHandle && lockHandle.doorBedroomAnim.Closed && !lockHandle.hanLockAnim.isPlaying && hit.collider.enabled
				&& !(sound && sound.isPlaying))
			{
				if (!ShowRing()) return;
				lockHandle.ChangeLockStatus();
				return;
			}
			if (interactive && interactive.enabled && !sound)
			{
				if (!ShowRing()) return;
				interactive.Interacted();
				return;
			}
			if (target.name == "PlacedHandWheel" && !(sound && sound.isPlaying))
			{
				if (!ShowRing()) return;
				int diff = PlayerPrefs.GetInt("Diff");
				if (PlayerPrefs.GetInt("EL") == 1 || diff == 2 || diff == 3 || diff == 4)
				{
					// On harder settings the main door's handwheel is screwed down until it is taken out.
					if (ScrewOutHandwheelName.name != "ScrewedOutMainDoor")
					{
						target.GetComponent<Animation>().Play("handWheelBlocked");
						hit.collider.GetComponent<AudioSource>().Play();
						PickRay.TimedTextInitiate("Something is blocking this off");
						return;
					}
				}
				target.GetComponent<Animation>().Play("handWheelSpinn");
				target.name = "SpinningHandwheel";
				StartCoroutine(OpenUpMainDoorGrid());
				return;
			}
			if (Ring != null) Ring.SetActive(false);
		}
		private void HandleButtonClick()
		{
			buttonClicked = true;
		}
		private IEnumerator OpenUpMainDoorGrid()
		{
			yield return new WaitForSeconds(2f);
			GridClose.SetActive(false);
			GridOpen.SetActive(true);
			ERC.GridUp = true;
			Instantiate(NoiseGranny, SpawnGridNoises.position, Quaternion.identity);
			Instantiate(NoiseGrandpa, SpawnGridNoises.position, Quaternion.identity);
		}
}
