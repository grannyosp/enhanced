using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;
using com.ootii.Actors.BoneControllers;

public class AI_Granny : MonoBehaviour
{
	[Header("Allies")]
	public AI_Grandpa Ally;
	[Header("Animation")]
	public Animation Anim;
	public AnimationClip Idle;
	public AnimationClip WalkAnim;
	public AnimationClip JumpscarePlayer;
	public AnimationClip UnderBed;
	public AnimationClip Search;
	public AnimationClip Shoot;
	public AnimationClip Stunned;
	[Header("Attacks")]
	public AudioSource JumpscareHit;
	public AudioSource JumpscareHitNM;
	public AudioSource JumpscareBed;
	public AudioSource HitSound;
	public float DistanceJumpscare;
	[Header("Floats")]
	public float Walk_Speed;
	public float Run_Speed;
	public float Walk_Anim;
	public float Run_Anim;
	[Header("Navigation")]
	public NavMeshAgent Agent;
	public Vector3 CurrentTarget;
	public int CurrentWaypoint;
	public List<Transform> Waypoints;
	public int WaypointNumb;
	public Transform Player;
	public BoneController BC;
	public Transform PlayerHead;
	public PlayerStatus PlayerStatus;
	public WindowJumping WJ;
	public Furniture Furni;
	public bool UnSeenPlayer;
	public Eyes_Granny EnemyVision;
	public bool IsDying;
	public GameObject NormalWeapon;
	public MeshRenderer RGBat;
	public bool EquippedWP;
	public bool Throwing;
	public float TimerShoot;
	public float TimerMaxShoot;
	public bool CaughtPlayer;
	public bool IsOpeningDoor;
	public bool IsSearching;
	public bool IsAngry;
	public bool IsFollowingSound;
	public bool IsChasing;
	public bool IsWalking;
	public bool IsIdle;
	public float TimerNearNoise;
	public float TimerMaxNoise;
	public float TimerMaxNewNav;
	public float TimerChoosing;
	public float SearchTimer;
	public float MaxSearch;
	public AudioSource GrannyVoiceSource;
	public AudioClip[] VoiceLinesEnemy;
	public float DistanceFromNav;
	public float DistanceFromPlayer;
	public bool PlayerClose;
	public float DoorDistance;
	public float TimerDoorOpening;
	public float TimerMaxDoor;
	public bool CanOpenClosets;
	public bool InSecurityRoom;
	public float LockedDoorAttempts;
	public AudioClip LockedDoor;
	public TeddyHunt TH;
	public GameObject NoiseObj;
	public Transform OpenDoorRay;
	public string NoiseObjectTag;
	public BGManager MusicBG;
	public ScreenEffects ScreenEffects;
	public bool TrapPregnant;
	public float TimerDropTrap;
	public float TimerMaxTrap;
	public float TimerAfterSearchTrap;
	public float TimerAfterSearchTrapMax;
	public GameObject BearTrap;
	public GameObject BearTrapNM;
	public Transform PointTrap;
	public float MaxTraps;
	public GameObject[] traps;
	public bool PlacingTrap;
	public bool NeedsToBirthTrap;
	public float DistanceRayPL;
	public Transform RayCheckP;
	public bool PlayerTouchedRay;
	public LayerMask LayerExP;
	public Transform BedCam1;
	public Transform BedCam2;
	public Transform BedCam3;
	public Transform BedCam4;
	public Transform BedCam5;
	public float TimerBedCaught;
	public float MaxBedCaughtTimer;
	public Vector3 PlayerPos;
	public Transform PlayerSpot;
	public EnemyController EC;
	public Paused Pause;
	public AudioSource FootstepS;
	public LayerMask LayerEx;
	public Vector3 DefaultRaycastDoors;
	[Header("Routines")]
	public GameObject DishesDone;
	public AnimationClip WashingDishes;
	public Transform SP_Dishes;
	public float TimerWashingDishes;
	public float TimerMaxDishes;
	public bool AtDishes;
	public GameObject PianoSing;
	public AnimationClip PianoKeyPressing;
	public Transform SP_Piano;
	public float TimerPianoSing;
	public float TimerMaxPiano;
	public bool AtPiano;
	public GameObject PianoDoor;

	private const float Still = 1e-10f;
	private const float DoorConeAngle = 60f;
	private const int DoorRayCount = 5;
	private const float StuckThresholdSeconds = 2.5f;
	private const float StuckMinMoveSqr = 0.0025f;

	private float _stuckTimer;
	private Vector3 _lastProgressPosition;
	private bool _hasProgressPosition;
	private NavMeshPath _reusablePath;

	public AI_Granny()
	{
		DistanceJumpscare = 1.5f; Walk_Speed = 3f; Run_Speed = 5f; Walk_Anim = 1.1f; Run_Anim = 1.2f; TimerMaxShoot = 3f;
		TimerMaxNoise = .1f; TimerMaxNewNav = 5f; MaxSearch = 5f; DistanceFromNav = 2f; DistanceFromPlayer = 1.5f;
		DoorDistance = 4f; TimerMaxDoor = 2f; NoiseObjectTag = "noiseobject"; TrapPregnant = true;
		TimerMaxTrap = 2f; TimerAfterSearchTrapMax = 6f; MaxTraps = 5f; DistanceRayPL = 6f; MaxBedCaughtTimer = 2.5f;
	}

	private void Start()
	{
		_reusablePath = new NavMeshPath();
		ApplyDifficultySettings();

		// Grenades replace her bat.
		if (PlayerPrefs.GetInt(GameSettingsKeys.GrannyWeapon, 0) == 1)
		{
			if (NormalWeapon != null) NormalWeapon.SetActive(false);
			EquippedWP = true;
			if (RGBat != null) RGBat.enabled = false;
		}
		EnsureAgentOnNavMesh();
	}

	private void ApplyDifficultySettings()
	{
		switch (PlayerPrefs.GetInt(GameSettingsKeys.Difficulty, 1))
		{
			case 0: Walk_Speed = 1.75f; Walk_Anim = 0.85f; Run_Speed = 2.5f; Run_Anim = 1.25f; TimerMaxShoot = 2f; break;
			case 1: Walk_Speed = 3.2f; Walk_Anim = 1.0f; Run_Speed = 3.8f; Run_Anim = 1.9f; TimerMaxShoot = 1.5f; break;
			case 2: Walk_Speed = 4.0f; Walk_Anim = 1.35f; Run_Speed = 5.0f; Run_Anim = 2.5f; TimerMaxShoot = 1f; break;
			case 3: Walk_Speed = 5.5f; Walk_Anim = 2.2f; Run_Speed = 8.5f; Run_Anim = 4.25f; TimerMaxShoot = 0.6f; break;
			case 4: Walk_Speed = 6.5f; Walk_Anim = 2.6f; Run_Speed = 10.5f; Run_Anim = 5.0f; DistanceJumpscare = 3.5f; TimerMaxShoot = 0.2f; break;
		}
	}

	private void SetLookTarget(Transform target)
	{
		if (BC == null) return;
		var look = BC.GetMotor<LookAtMotor>();
		if (look != null) look.TargetTransform = target;
		else BoneLookFallback.SetTarget(BC, target);
	}

	private bool Stationary => Agent == null || !Agent.enabled || !Agent.isOnNavMesh || Agent.velocity.sqrMagnitude < Still;

	private void FixedUpdate()
	{
		if (Paused.IsPaused || Player == null || Agent == null || PlayerStatus == null) return;
		if (IsDying) return;
		if (PlayerStatus.Killed)
		{
			SetAgentStopped(true);
			return;
		}
		if (!Agent.enabled) return;

		EnsureAgentOnNavMesh();

		DistanceFromPlayer = Vector3.Distance(transform.position, Player.position);
		PlayerClose = DistanceFromPlayer <= DistanceJumpscare;

		if (RayCheckP != null)
		{
			RayCheckP.LookAt(Player.position);
			Vector3 rayDir = RayCheckP.TransformDirection(Vector3.forward);
			UnityEngine.Debug.DrawRay(RayCheckP.position, rayDir * DistanceRayPL, Color.red);
			PlayerTouchedRay = Physics.Raycast(RayCheckP.position, rayDir, out RaycastHit playerHit, DistanceRayPL, LayerExP)
				&& playerHit.collider != null && playerHit.collider.CompareTag("Player");
			if (PlayerClose && PlayerTouchedRay && !IsChasing && !PlayerStatus.HidingFromHouseEnemy)
				ChaseAction();
		}

		var falling = Player.GetComponent<FallingHolder>();
		bool isFalling = falling != null && falling.isFalling;
		bool isLanding = falling != null && falling.isLanding;
		bool isJumping = WJ != null && WJ.IsJumping;
		bool allyCaught = Ally != null && Ally.CaughtPlayer;
		bool inAnyBed = PlayerStatus.InBed1 || PlayerStatus.InBed2 || PlayerStatus.InBed3 || PlayerStatus.InBed4 || PlayerStatus.InBed5;

		if (!CaughtPlayer && !IsDying)
		{
			CheckDoors();
			RefreshTraps();

			bool shouldLook = !Throwing && (IsChasing || (EnemyVision != null && EnemyVision.Seeing));
			if (BC != null) BC.enabled = shouldLook;
			if (shouldLook && PlayerHead != null) SetLookTarget(PlayerHead.transform);

			var noise = FindNoiseObject();
			if (noise != null && !IsChasing && !IsAngry && !IsDying)
			{
				IsFollowingSound = true;
				IsWalking = false;
				IsIdle = false;
				IsSearching = false;
				AtDishes = false;
				AtPiano = false;
				ResetCertainTimer();
				NoiseObj = noise;
			}

			if (NeedsToBirthTrap)
			{
				TimerAfterSearchTrap += Time.fixedDeltaTime;
				if (TimerAfterSearchTrap >= TimerAfterSearchTrapMax)
				{
					PlacingTrap = true;
					NeedsToBirthTrap = false;
					TimerAfterSearchTrap = 0f;
				}
			}
			else TimerAfterSearchTrap = 0f;

			if (PlacingTrap)
			{
				TimerDropTrap += Time.fixedDeltaTime;
				if (TimerDropTrap >= TimerMaxTrap)
				{
					SpawnBearTrap();
					PlacingTrap = false;
					TimerDropTrap = 0f;
				}
			}
			else TimerDropTrap = 0f;

			if (IsAngry && !IsChasing) ChaseAction();
			if (FootstepS != null)
				FootstepS.volume = PlacingTrap || IsOpeningDoor ? Mathf.Max(0f, FootstepS.volume - Time.fixedDeltaTime * 1.5f) : 1f;

			// Grenade Granny throws grenades while she can see the player.
			if (EquippedWP && !Throwing && EnemyVision != null && EnemyVision.Seeing && IsChasing
				&& !isLanding && !isFalling && !PlayerStatus.HidingUnderThings)
			{
				TimerShoot += Time.fixedDeltaTime;
				if (TimerShoot >= TimerMaxShoot)
				{
					TimerShoot = 0f;
					Throwing = true;
					StartCoroutine(GrenadeThrowing());
				}
			}

			UpdateState();
			UpdateStuckRecovery();
			UpdateAnimation();

			if (DistanceFromPlayer <= DistanceJumpscare && IsChasing && !allyCaught && !Throwing
				&& !isJumping && !isLanding && !isFalling && !PlayerStatus.HidingUnderThings
				&& EnemyVision != null && EnemyVision.Seeing && !inAnyBed)
			{
				Agent.speed = 0f;
				Agent.enabled = false;
				CaughtPlayer = true;
				PlayerStatus.GrannyCaughtYou();
				MurderNoiseObjs();
				if (BC != null) BC.enabled = false;
				if (MusicBG != null) MusicBG.GrannyHunting = false;
				if (ScreenEffects != null) ScreenEffects.NormalSee = false;
				if (JumpscareHit != null) JumpscareHit.Play();
				if (PlayerPrefs.GetInt(GameSettingsKeys.NightmareMode, 0) == 1 && JumpscareHitNM != null) JumpscareHitNM.Play();
				if (Ally != null && Ally.gameObject.activeSelf) Ally.StopAI();
				PlayClip(JumpscarePlayer);
				StartCoroutine(SmackTimer());
				AtDishes = false;
				AtPiano = false;
			}
		}

		if (CaughtPlayer)
		{
			var target = BedTarget();
			if (target != null) LookAtThings(target.gameObject, 15f);
		}
		if (DishesDone != null) DishesDone.SetActive(AtDishes);
		if (PianoSing != null) PianoSing.SetActive(AtPiano);
	}

	private Vector3 HiddenPlayerTarget()
	{
		if (PlayerStatus != null)
		{
			if (PlayerStatus.InBed1 && BedCam1 != null) return BedCam1.position;
			if (PlayerStatus.InBed2 && BedCam2 != null) return BedCam2.position;
			if (PlayerStatus.InBed3 && BedCam3 != null) return BedCam3.position;
			if (PlayerStatus.InBed4 && BedCam4 != null) return BedCam4.position;
			if (PlayerStatus.InBed5 && BedCam5 != null) return BedCam5.position;
		}
		if (PlayerPos != Vector3.zero) return PlayerPos;
		return Player != null ? Player.position : transform.position;
	}

	private Transform BedTarget()
	{
		if (PlayerStatus != null)
		{
			if (PlayerStatus.InBed1 && BedCam1 != null) return BedCam1;
			if (PlayerStatus.InBed2 && BedCam2 != null) return BedCam2;
			if (PlayerStatus.InBed3 && BedCam3 != null) return BedCam3;
			if (PlayerStatus.InBed4 && BedCam4 != null) return BedCam4;
			if (PlayerStatus.InBed5 && BedCam5 != null) return BedCam5;
		}
		return Player;
	}

	private void CheckDoors()
	{
		if (OpenDoorRay == null) return;

		float bestDist = float.MaxValue;
		RaycastHit bestHit = default;
		DoorLogic bestDoor = null;
		Animated bestAnimated = null;
		string bestName = null;

		for (int i = 0; i < DoorRayCount; i++)
		{
			float angle = DoorRayCount == 1 ? 0f : Mathf.Lerp(-DoorConeAngle, DoorConeAngle, i / (float)(DoorRayCount - 1));
			Vector3 dir = Quaternion.AngleAxis(angle, Vector3.up) * OpenDoorRay.forward;
			UnityEngine.Debug.DrawRay(OpenDoorRay.position, dir * DoorDistance, Color.yellow);
			if (!Physics.Raycast(OpenDoorRay.position, dir, out RaycastHit hit, DoorDistance, LayerEx))
				continue;
			if (hit.collider == null || hit.distance >= bestDist) continue;

			var d = hit.collider.GetComponentInParent<DoorLogic>();
			var a = d == null ? hit.collider.GetComponentInParent<Animated>() : null;
			if (d == null && a == null) continue;

			bestDist = hit.distance;
			bestHit = hit;
			bestDoor = d;
			bestAnimated = a;
			bestName = d != null ? d.gameObject.name : a.gameObject.name;
		}

		if (bestDoor == null && bestAnimated == null)
		{
			TimerDoorOpening = 0f;
			LockedDoorAttempts = 0;
			IsOpeningDoor = false;
			SetAgentStopped(false);
			return;
		}

		if (bestDoor != null)
		{
			if (bestDoor.EnemyPassingThrough)
			{
				IsOpeningDoor = false;
				SetAgentStopped(false);
				return;
			}
			if (bestName != "DoorHouseSecurity" && bestDoor.Closed && !bestDoor.Locked)
			{
				IsOpeningDoor = true;
				TimerMaxDoor = 2f;
				LockedDoorAttempts = 0;
				TimerDoorOpening += Time.fixedDeltaTime;
				if (TimerDoorOpening >= TimerMaxDoor) { bestDoor.OpeningClosingAttempts(); TimerDoorOpening = 0f; }
				return;
			}
			if (bestName != "DoorHouseSecurity" && bestDoor.Locked && !IsSearching)
			{
				TimerDoorOpening += Time.fixedDeltaTime;
				LockedDoorAttempts = 0;
				IsOpeningDoor = IsFollowingSound;
				SetAgentStopped(IsFollowingSound);
				if (bestDoor.AnimatedObject == null || !bestDoor.AnimatedObject.isPlaying) bestDoor.OpeningClosingAttempts();
				return;
			}
			if (bestName == "DoorHouseSecurity" && bestDoor.Locked)
			{
				IsOpeningDoor = true;
				TimerMaxDoor = 2f;
				TimerDoorOpening += Time.fixedDeltaTime;
				if (TimerDoorOpening > .8f && LockedDoorAttempts == 0) LockedDoorAttempts = 1;
				else if (TimerDoorOpening > 1.6f && LockedDoorAttempts == 1) LockedDoorAttempts = 2;
				else if (TimerDoorOpening > 2.4f && LockedDoorAttempts == 2) LockedDoorAttempts = 3;
				else if (TimerDoorOpening > 4.3f && LockedDoorAttempts == 3) { LockedDoorAttempts = 0; bestDoor.EnemyOpeningFromLockState(); return; }
				else return;
				bestDoor.OpeningClosingAttempts();
				return;
			}
		}

		if (bestAnimated != null)
		{
			bool open = false;
			float speed = 1f;
			if (bestName == "DoorBedroomAttach" && bestAnimated.Closed && !bestAnimated.Locked) open = true;
			else if (bestName == "BackyardDoorBaby" && bestAnimated.Closed) open = true;
			else if (bestName == "DoorsWashin" && bestAnimated.Closed && (bestAnimated.AnimatedObject == null || !bestAnimated.AnimatedObject.isPlaying)) { open = true; speed = 2f; }
			else if (bestName == "HideLockerDoor" && bestAnimated.Closed && CanOpenClosets) open = true;

			if (open)
			{
				IsOpeningDoor = true;
				TimerMaxDoor = 1f;
				LockedDoorAttempts = 0;
				TimerDoorOpening += Time.fixedDeltaTime * speed;
				SetAgentStopped(true);
				if (TimerDoorOpening < TimerMaxDoor) return;
				bestAnimated.OpeningClosingAttempts();
				TimerDoorOpening = 0f;
				return;
			}
			SetAgentStopped(bestName == "HideLockerDoor" && bestAnimated.Closed && IsChasing);
		}
		IsOpeningDoor = false;
		TimerDoorOpening = 0f;
	}

	private void UpdateState()
	{
		if (IsChasing && !CaughtPlayer)
		{
			if (ScreenEffects != null) ScreenEffects.NormalSee = true;
			CurrentTarget = PlayerSpot != null ? PlayerSpot.transform.position : Player.position;
			if (EnemyVision != null && EnemyVision.IsChasing)
			{
				if (MusicBG != null) MusicBG.GrannyHunting = true;
				if (BC != null) BC.enabled = !Throwing;
			}
			else if (BC != null) BC.enabled = false;

			IsWalking = false;
			IsIdle = false;
			IsFollowingSound = false;
			Vector3 chaseDest = PlayerStatus.HidingUnderThings ? HiddenPlayerTarget() : CurrentTarget;
			MoveTo(chaseDest);

			bool playerSpotted = EnemyVision != null && EnemyVision.PlayerSpotted;
			if (UnSeenPlayer && !IsAngry && !playerSpotted && Stationary && !IsOpeningDoor
				&& Vector3.Distance(transform.position, chaseDest) <= (Agent.isStopped ? 5f : 2.5f))
			{
				if (EnemyVision != null) EnemyVision.TimerStopVision = 100f;
			}

			bool inAnyBed = PlayerStatus.InBed1 || PlayerStatus.InBed2 || PlayerStatus.InBed3 || PlayerStatus.InBed4 || PlayerStatus.InBed5;
			if (!playerSpotted && !IsAngry) TimerBedCaught = 0f;
			else if (Stationary && DistanceFromPlayer <= 2.5f && inAnyBed)
			{
				TimerBedCaught += Time.fixedDeltaTime;
				if (TimerBedCaught >= MaxBedCaughtTimer && (Ally == null || !Ally.CaughtPlayer))
				{
					IsChasing = false;
					TimerBedCaught = 0f;
					Agent.baseOffset = 0f;
					if (BC != null) BC.enabled = false;
					if (MusicBG != null) MusicBG.GrannyHunting = false;
					if (ScreenEffects != null) ScreenEffects.NormalSee = false;
					PlayerStatus.GrannyCaughtYouBed();
					if (JumpscareBed != null) JumpscareBed.Play();
					if (Anim != null && UnderBed != null) Anim.Play(UnderBed.name);
					CaughtPlayer = true;
					if (Ally != null && Ally.gameObject.activeSelf) Ally.StopAI();
				}
			}

			Agent.speed = !IsOpeningDoor && !Throwing ? Run_Speed : 0f;
			MurderNoiseObjs();
			TimerNearNoise = 0f;
			AtDishes = false;
			AtPiano = false;
		}
		else if (IsIdle && !IsAngry && !CaughtPlayer)
		{
			TimerChoosing += Time.fixedDeltaTime;
			PlayClip(Idle);
			if (TimerChoosing < TimerMaxNewNav) return;
			TimerChoosing = 0f;
			ChooseWaypoint();
			AtDishes = false;
			AtPiano = false;
		}
		else if (IsSearching && !IsAngry && !CaughtPlayer)
		{
			Agent.speed = 0f;
			if (Stationary)
			{
				SearchTimer += Time.fixedDeltaTime;
				TimerNearNoise = 0f;
				PlayClip(Search);
				if (SearchTimer >= MaxSearch)
				{
					SearchTimer = 0f;
					IsSearching = false;
					if (TrapPregnant && CountTraps() < Mathf.RoundToInt(MaxTraps)) NeedsToBirthTrap = true;
					if (Furni != null) Furni.CleanUp();
					SpeakEnemy();
					ChooseWaypoint();
				}
			}
			AtPiano = false;
			AtDishes = false;
		}
		else if (IsFollowingSound && !IsAngry && !CaughtPlayer)
		{
			IsWalking = false;
			if (NoiseObj != null) CurrentTarget = NoiseObj.transform.position;
			MoveTo(CurrentTarget);
			Agent.speed = IsOpeningDoor ? 0f : Run_Speed;
			if (Vector3.Distance(transform.position, CurrentTarget) > DistanceFromNav) TimerNearNoise = 0f;
			else
			{
				TimerNearNoise += Time.fixedDeltaTime;
				if (TimerNearNoise >= TimerMaxNoise)
				{
					IsFollowingSound = false;
					IsSearching = true;
					if (NoiseObj != null) MurderNoiseObjs();
					TimerNearNoise = 0f;
				}
			}
			AtDishes = false;
			AtPiano = false;
		}
		else if (IsWalking)
		{
			if (IsFollowingSound || IsAngry) return;
			Agent.speed = !IsOpeningDoor && !PlacingTrap ? Walk_Speed : 0f;
			PlayClip(WalkAnim, Walk_Anim);
			MoveTo(CurrentTarget);
			if (Vector3.Distance(transform.position, CurrentTarget) > DistanceFromNav) return;

			string nav = (Waypoints != null && CurrentWaypoint >= 0 && CurrentWaypoint < Waypoints.Count && Waypoints[CurrentWaypoint] != null)
				? Waypoints[CurrentWaypoint].gameObject.name : string.Empty;

			if (nav == "Nav1" && SP_Dishes != null)
			{
				IsWalking = false;
				TimerWashingDishes = 0f;
				AtDishes = true;
				transform.position = SP_Dishes.position;
				transform.rotation = SP_Dishes.rotation;
			}
			else if (nav == "Nav7" && PlayerPrefs.GetInt(GameSettingsKeys.GrannyWeapon, 0) == 0 && SP_Piano != null)
			{
				IsWalking = false;
				TimerPianoSing = 0f;
				AtPiano = true;
				transform.position = SP_Piano.position;
				transform.rotation = SP_Piano.rotation;
			}
			else
			{
				IsWalking = false;
				IsIdle = true;
				AtDishes = false;
				AtPiano = false;
			}
		}
		else if (AtPiano && !IsChasing && !IsFollowingSound && !IsSearching)
		{
			Agent.speed = 0f;
			PlayClip(PianoKeyPressing);
			if (PianoDoor != null && PianoDoor.name == "PianoClosed")
			{
				var pa = PianoDoor.GetComponent<Animation>();
				if (pa != null) pa.Play("pianoOpen");
				var ps = PianoDoor.GetComponent<AudioSource>();
				if (ps != null) ps.Play();
				PianoDoor.name = "PianoOpened";
				var pc = PianoDoor.GetComponent<Collider>();
				if (pc != null) pc.enabled = false;
			}
			TimerPianoSing += Time.fixedDeltaTime;
			if (TimerPianoSing >= TimerMaxPiano) { TimerPianoSing = 0f; AtPiano = false; ChooseWaypoint(); }
		}
		else if (AtDishes && !IsChasing && !IsFollowingSound && !IsSearching)
		{
			Agent.speed = 0f;
			PlayClip(WashingDishes);
			TimerWashingDishes += Time.fixedDeltaTime;
			if (TimerWashingDishes >= TimerMaxDishes) { TimerWashingDishes = 0f; AtDishes = false; ChooseWaypoint(); }
		}
	}

	private void UpdateStuckRecovery()
	{
		bool shouldMove = !IsOpeningDoor && !Throwing && !PlacingTrap && (IsChasing || IsFollowingSound || IsWalking);
		if (!shouldMove)
		{
			_stuckTimer = 0f;
			_hasProgressPosition = false;
			return;
		}
		if (!_hasProgressPosition)
		{
			_lastProgressPosition = transform.position;
			_hasProgressPosition = true;
			_stuckTimer = 0f;
			return;
		}
		if ((transform.position - _lastProgressPosition).sqrMagnitude > StuckMinMoveSqr)
		{
			_lastProgressPosition = transform.position;
			_stuckTimer = 0f;
			return;
		}
		_stuckTimer += Time.fixedDeltaTime;
		if (_stuckTimer >= StuckThresholdSeconds)
		{
			_stuckTimer = 0f;
			_lastProgressPosition = transform.position;
			RecoverFromStuck();
		}
	}

	private void RecoverFromStuck()
	{
		if (IsChasing)
			TrySetNavDestination(HiddenPlayerTarget(), 4f);
		else if (IsFollowingSound)
		{
			if (NoiseObj != null && TrySetNavDestination(NoiseObj.transform.position, 3f)) return;
			IsFollowingSound = false;
			IsSearching = true;
		}
		else if (IsWalking)
			ChooseWaypoint();
	}

	private void UpdateAnimation()
	{
		if (Stationary)
		{
			if (CaughtPlayer || AtDishes || AtPiano) return;
			if (!IsChasing)
			{
				if (!IsIdle && !IsWalking && !IsOpeningDoor && !IsFollowingSound && IsSearching) PlayClip(Search);
				else PlayClip(Idle);
				return;
			}
			if (!Throwing) PlayClip(Idle);
			else LookAtThings(Player.gameObject, 15f);
			if (!IsOpeningDoor && !Throwing)
			{
				var t = BedTarget();
				if (t != null) LookAtThings(t.gameObject, 15f);
			}
			return;
		}
		if (IsWalking && !PlacingTrap) PlayClip(WalkAnim, Walk_Anim);
		else if (IsFollowingSound || IsSearching || (IsChasing && !Throwing)) PlayClip(WalkAnim, Run_Anim);
		else if (IsChasing) LookAtThings(Player.gameObject, 15f);
	}

	private void EnsureAgentOnNavMesh()
	{
		if (Agent == null || !Agent.enabled || Agent.isOnNavMesh) return;
		if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
			Agent.Warp(hit.position);
	}

	private void SetAgentStopped(bool stopped)
	{
		if (Agent != null && Agent.enabled && Agent.isOnNavMesh)
			Agent.isStopped = stopped;
	}

	private void MoveTo(Vector3 target)
	{
		if (Agent != null && Agent.enabled && Agent.isOnNavMesh)
			Agent.SetDestination(target);
	}

	private bool TrySetNavDestination(Vector3 target, float sampleRadius)
	{
		if (Agent == null || !Agent.enabled || !Agent.isOnNavMesh) return false;
		if (!NavMesh.SamplePosition(target, out NavMeshHit hit, sampleRadius, NavMesh.AllAreas)) return false;
		if (_reusablePath == null) _reusablePath = new NavMeshPath();
		if (!NavMesh.CalculatePath(Agent.transform.position, hit.position, NavMesh.AllAreas, _reusablePath)) return false;
		if (_reusablePath.status != NavMeshPathStatus.PathComplete) return false;
		CurrentTarget = hit.position;
		Agent.isStopped = false;
		Agent.SetDestination(hit.position);
		return true;
	}

	private void PlayClip(AnimationClip clip, float speed = 1f)
	{
		if (Anim == null || clip == null) return;
		var state = Anim[clip.name];
		if (state != null) state.speed = speed;
		if (!Anim.IsPlaying(clip.name)) Anim.CrossFade(clip.name, 0.15f);
	}

	private void PlayClipByName(string name, float speed = 1f)
	{
		if (Anim == null || string.IsNullOrEmpty(name)) return;
		var state = Anim[name];
		if (state != null) state.speed = speed;
		if (!Anim.IsPlaying(name)) Anim.CrossFade(name, 0.15f);
	}

	private GameObject FindNoiseObject()
	{
		if (string.IsNullOrEmpty(NoiseObjectTag)) return null;
		try { return GameObject.FindGameObjectWithTag(NoiseObjectTag); }
		catch { return null; }
	}

	private void RefreshTraps()
	{
		try { traps = GameObject.FindGameObjectsWithTag("BearTrapActivated"); }
		catch { traps = new GameObject[0]; }
	}

	private int CountTraps() => traps != null ? traps.Length : 0;

	private void SpawnBearTrap()
	{
		if (PointTrap == null) return;
		GameObject prefab = PlayerPrefs.GetInt(GameSettingsKeys.NightmareMode, 0) == 1 ? BearTrapNM : BearTrap;
		if (prefab != null) Instantiate(prefab, PointTrap.position, PointTrap.rotation);
	}

	public void ShootElectric()
	{
		MurderNoiseObjs();
		TimerNearNoise = 0f;
		if (BC != null) BC.enabled = false;
		if (MusicBG != null) MusicBG.GrannyHunting = false;
		IsChasing = false;
		IsSearching = false;
		if (ScreenEffects != null) ScreenEffects.NormalSee = false;
		CurrentTarget = transform.position;
		if (Agent != null) Agent.enabled = false;
		Throwing = false;
		IsDying = true;
		PlayClip(Stunned);
		StartCoroutine(StunProcess());
		AtDishes = false;
		AtPiano = false;
	}

	private IEnumerator StunProcess()
	{
		yield return new WaitForSeconds(2.5f);
		if (EC != null) EC.GrannyDeath();
	}

	private void Halt()
	{
		MurderNoiseObjs();
		TimerNearNoise = 0f;
		if (BC != null) BC.enabled = false;
		if (MusicBG != null) MusicBG.GrannyHunting = false;
		IsChasing = false;
		IsSearching = false;
		IsFollowingSound = false;
		IsWalking = false;
		IsIdle = false;
		Throwing = false;
		if (ScreenEffects != null) ScreenEffects.NormalSee = false;
		CurrentTarget = transform.position;
	}

	public void DeadDisable()
	{
		Halt();
		if (EnemyVision != null) { EnemyVision.IsChasing = false; EnemyVision.PlayerSpotted = false; }
		SetAgentStopped(true);
		if (Agent != null) Agent.enabled = false;
		AtDishes = false;
		AtPiano = false;
		IsDying = true;
	}

	public void StopAI()
	{
		Halt();
		SetAgentStopped(true);
		if (Agent != null) Agent.enabled = false;
		PlayClip(Idle);
		if (EnemyVision != null) EnemyVision.enabled = false;
		CaughtPlayer = true;
		IsDying = false;
		AtDishes = false;
		AtPiano = false;
	}

	public void ResetAIDecision()
	{
		StopAllCoroutines();
		MurderNoiseObjs();
		IsChasing = false;
		IsFollowingSound = false;
		IsSearching = false;
		IsWalking = false;
		IsIdle = false;
		IsOpeningDoor = false;
		PlacingTrap = false;
		NeedsToBirthTrap = false;
		Throwing = false;
		CaughtPlayer = false;
		IsDying = false;
		AtDishes = false;
		AtPiano = false;
		UnSeenPlayer = false;
		TimerNearNoise = 0f;
		TimerChoosing = 0f;
		SearchTimer = 0f;
		TimerBedCaught = 0f;
		TimerDoorOpening = 0f;
		LockedDoorAttempts = 0;
		_stuckTimer = 0f;
		_hasProgressPosition = false;
		if (Agent != null) Agent.enabled = true;
		ApplyDifficultySettings();
		EnsureAgentOnNavMesh();
		if (EnemyVision != null)
		{
			EnemyVision.enabled = true;
			EnemyVision.IsChasing = false;
			EnemyVision.PlayerSpotted = false;
			EnemyVision.TimerStopVision = 0f;
		}
		PlayClip(Idle);
		ChooseWaypoint();
	}

	private IEnumerator GrenadeThrowing()
	{
		string clip = Vector3.Distance(transform.position, Player.position) <= 5.2f ? "ThrowGrenadeSelf" : "ThrowGrenade";
		PlayClipByName(clip);
		float dur = (Anim != null && Anim[clip] != null && Anim[clip].speed > 0f) ? Anim[clip].length / Anim[clip].speed : 1.0f;
		yield return new WaitForSeconds(dur);
		Throwing = false;
	}

	public void ChaseAction()
	{
		IsFollowingSound = false;
		IsWalking = false;
		IsIdle = false;
		IsSearching = false;
		AtDishes = false;
		AtPiano = false;
		IsChasing = true;
		UnSeenPlayer = false;
		TimerChoosing = 0f;
		SearchTimer = 0f;
		TimerBedCaught = 0f;
		SetAgentStopped(false);
	}

	public void StopChase()
	{
		MurderNoiseObjs();
		if (EnemyVision != null) { EnemyVision.IsChasing = false; EnemyVision.PlayerSpotted = false; }
		TimerNearNoise = 0f;
		if (BC != null) BC.enabled = false;
		if (MusicBG != null) MusicBG.GrannyHunting = false;
		IsFollowingSound = false;
		IsWalking = false;
		IsChasing = false;
		UnSeenPlayer = true;
		IsSearching = true;
		SearchTimer = 0f;
		bool allyChasing = Ally != null && Ally.gameObject.activeSelf && Ally.EnemyVision != null && Ally.EnemyVision.IsChasing;
		if (!allyChasing && ScreenEffects != null) ScreenEffects.NormalSee = false;
		CurrentTarget = transform.position;
	}

	public void LookAtThings(GameObject ThatThing, float RotateSpeed)
	{
		if (ThatThing == null) return;
		Vector3 to = ThatThing.transform.position - transform.position;
		to.y = 0f;
		if (to.sqrMagnitude < 0.0001f) return;
		transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Time.deltaTime * RotateSpeed);
	}

	public void SpeakEnemy()
	{
		if (GrannyVoiceSource == null || GrannyVoiceSource.isPlaying || VoiceLinesEnemy == null || VoiceLinesEnemy.Length == 0) return;
		var clip = VoiceLinesEnemy[UnityEngine.Random.Range(0, VoiceLinesEnemy.Length)];
		if (clip != null) GrannyVoiceSource.PlayOneShot(clip);
	}

	public void MurderNoiseObjs()
	{
		if (string.IsNullOrEmpty(NoiseObjectTag)) return;
		try
		{
			foreach (var noise in GameObject.FindGameObjectsWithTag(NoiseObjectTag))
				if (noise != null && noise != gameObject) Destroy(noise);
		}
		catch { }
	}

	public void ResetCertainTimer() { TimerChoosing = 0f; TimerBedCaught = 0f; }

	public void ChooseWaypoint()
	{
		if (Waypoints == null || Waypoints.Count == 0)
		{
			IsWalking = false;
			IsIdle = true;
			return;
		}
		int startIdx = UnityEngine.Random.Range(0, Waypoints.Count);
		for (int attempt = 0; attempt < Waypoints.Count; attempt++)
		{
			int idx = (startIdx + attempt) % Waypoints.Count;
			if (Waypoints.Count > 1 && idx == CurrentWaypoint) continue;
			Transform point = Waypoints[idx];
			if (point == null) continue;
			if (TrySetNavDestination(point.position, 2f))
			{
				WaypointNumb = idx;
				CurrentWaypoint = idx;
				IsSearching = false;
				IsWalking = true;
				IsIdle = false;
				return;
			}
		}
		if (Agent != null && Agent.enabled && Agent.isOnNavMesh) Agent.ResetPath();
		IsWalking = false;
		IsIdle = true;
	}

	private IEnumerator SmackTimer()
	{
		yield return new WaitForSeconds(.72f);
		if (HitSound != null) HitSound.Play();
		if (PlayerStatus != null) PlayerStatus.KnockDeath();
		yield return new WaitForSeconds(.3f);
	}

	private void OnTriggerStay(Collider other) { if (other != null && other.CompareTag("Player")) PlayerClose = true; }
	private void OnTriggerExit(Collider other) { if (other != null && other.CompareTag("Player")) { PlayerClose = false; TimerBedCaught = 0f; } }
}
