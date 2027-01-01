using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;
using System.Linq;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AI_Baby : MonoBehaviour
{
	public Transform SpawnStart;
	[Header("Animation")]
	public Animation Anim;
	public AnimationClip Idle;
	public AnimationClip Walk;
	public AnimationClip Sleep;
	public AnimationClip Attack;
	public AnimationClip Eat;
	public AnimationClip DeadShot;
	public AnimationClip DeadElec;
	[Header("Sounds")]
	public AudioSource LoopBreath;
	public AudioSource Aggro;
	public AudioSource DieRoar;
	public AudioSource BitePlayer;
	public AudioSource Eating;
	public BGManager BGM;
	[Header("Patrol / Routines")]
	public NavMeshAgent Agent;
	public float DistanceStop;
	public float TimerIdle;
	public float TimerMaxIdle;
	public float WalkSpeed;
	public float RunSpeed;
	public int WaypointNumb;
	public int lPointWay;
	public Transform DistantP1;
	public Transform DistantP2;
	public Transform RingBell;
	public Transform OutsideHome;
	public GameObject MeatExistent;
	public Transform PlateRunPoint;
	public float MeatEatingTimer;
	public float FinishMealTimer;
	[Header("Chase / Attack / Death")]
	public bool Neutral;
	public bool Chasing;
	public bool Killed;
	public bool IsBiting;
	public bool Devouring;
	public float TimerChase;
	public float MaxTimerChase;
	public BabyArea BA;
	public GameObject Player;
	public GameObject Pl_Head;
	public PlayerStatus PS;
	public GameObject HeadSlendrina;
	public float FadingSpeed;
	public bool SlendrinaFades;
	public Renderer Head;
	public Renderer Hair;
	public Color StartSlendrinaBody;
	public Color StartSlendrinaHair;
	public AudioSource Screams;
	public AI_Slendrina Slendrina;
	public ClockNoise CS;
	public bool CalledGranny;
	public GameObject BYDoor;
	public GameObject BloodSplat;
	public TeddyHunt TH;
	public EnemyController EC;
	public FadingScreen FS;
	public RegPuzzle PuzzlePlate;
	public Collider[] CollidersBody;
	public GameObject meatHand;
	[Header("Achievement")]
	public float timesFed;
	public string achievementName;
	public Escapes E;

	private const float ZoneMargin = 0.5f;

	public AI_Baby() { lPointWay = -1; achievementName = "EX_Baby"; }

	private bool IsAgentReady => Agent != null && Agent.enabled && Agent.isOnNavMesh;

	private void Start()
	{
		transform.position = SpawnStart.position;
		transform.rotation = SpawnStart.rotation;
		if (Agent != null)
		{
			Agent.enabled = true;
			if (NavMesh.SamplePosition(SpawnStart.position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
				Agent.Warp(hit.position);
		}
		Neutral = true;
		ChooseWaypoint();
		StartCoroutine(SFXOnTrack());
		Head.material.color = StartSlendrinaBody;
		Hair.material.color = StartSlendrinaHair;
	}

	private void FaceFlat(Vector3 target)
	{
		Vector3 to = target - transform.position;
		to.y = 0;
		if (to.sqrMagnitude < 0.0001f) return;
		transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Time.deltaTime * 10f);
	}

	private bool SetZoneDestination(Vector3 target)
	{
		if (!IsAgentReady) return false;
		Vector3 safe = BA != null ? BA.ClampToZone(target, ZoneMargin) : target;
		if (NavMesh.SamplePosition(safe, out NavMeshHit hit, 2.5f, NavMesh.AllAreas))
		{
			if (BA == null || BA.ContainsXZ(hit.position, 0.05f))
				return Agent.SetDestination(hit.position);
		}
		if (SpawnStart != null)
		{
			Vector3 fallback = BA != null ? BA.ClampToZone(SpawnStart.position, ZoneMargin) : SpawnStart.position;
			return Agent.SetDestination(fallback);
		}
		return false;
	}

	private void EnforceZoneContainment()
	{
		if (BA == null || !IsAgentReady) return;
		if (!BA.ContainsXZ(transform.position, 0.1f))
		{
			Chasing = false;
			Neutral = true;
			TimerChase = 0f;
			Vector3 clamped = BA.ClampToZone(transform.position, ZoneMargin + 0.25f);
			if (NavMesh.SamplePosition(clamped, out NavMeshHit hit, 3f, NavMesh.AllAreas) && BA.ContainsXZ(hit.position, 0.1f))
				Agent.Warp(hit.position);
			else if (SpawnStart != null && NavMesh.SamplePosition(SpawnStart.position, out NavMeshHit spawnHit, 3f, NavMesh.AllAreas))
				Agent.Warp(spawnHit.position);
			ChooseWaypoint();
		}
	}

	// The baby in the backyard: wanders between its spots (and sometimes rings the bell, which calls Granny), chases
	// and bites the player inside its area, and runs to eat meat put on its plate (feeding it 20 times on Extreme
	// gives EX_Baby). Once killed, Slendrina's head appears over it.
	private void Update()
	{
		if (!Killed)
		{
			EnforceZoneContainment();

			if (IsAgentReady)
			{
				if (Agent.velocity == Vector3.zero)
				{
					if (!MeatExistent.activeSelf) { if (!IsBiting) Anim.CrossFade(Idle.name); }
					else
					{
						Anim.CrossFade(Eat.name);
						FaceFlat(MeatExistent.transform.position);
					}
					if (Chasing && !IsBiting)
					{
						Anim.CrossFade(Idle.name);
						FaceFlat(Player.transform.position);
					}
				}
				else if (!IsBiting) Anim.CrossFade(Walk.name);
			}

			FallingHolder falling = Player.GetComponent<FallingHolder>();
			MobileFPS fps = Player.GetComponent<MobileFPS>();
			bool playerInZone = BA != null && BA.PlayerPresent && BA.ContainsXZ(Player.transform.position);

			if (MeatExistent.activeSelf)
			{
				SetZoneDestination(PlateRunPoint.position);
				if (IsAgentReady)
				{
					Agent.speed = RunSpeed;
					Agent.isStopped = false;
					Neutral = false;
					Chasing = false;
					if (Vector3.Distance(transform.position, Agent.destination) <= DistanceStop && Agent.velocity == Vector3.zero && !Devouring)
					{
						Devouring = true;
						Eating.Play();
						StartCoroutine(EatingProcess());
						if (timesFed == 19f)
						{
							if (PlayerPrefs.GetInt("Diff") == 3)
							{
								PlayerPrefs.SetInt("EX_Baby", 1);
								PlayerPrefs.Save();
							}
							timesFed = 0;
						}
						else timesFed += 1f;
					}
				}
			}
			else if (Neutral)
			{
				if (IsAgentReady)
				{
					Agent.speed = WalkSpeed;
					Agent.isStopped = false;
					if (Vector3.Distance(transform.position, Agent.destination) > DistanceStop || Agent.velocity != Vector3.zero) TimerIdle = 0;
					else
					{
						TimerIdle += Time.deltaTime;
						if (WaypointNumb == 2 && Player.activeSelf && Vector3.Distance(transform.position, RingBell.position) <= 1.7f && !CalledGranny)
						{
							// The baby rings the bell: the clock noise calls Granny over.
							CalledGranny = true;
							CS.DisturbClock();
							TimerIdle = 0;
							if (!Killed)
							{
								SetZoneDestination(OutsideHome.position);
								WaypointNumb = 3;
								lPointWay = 3;
							}
							TimerMaxIdle = 15f;
							StartCoroutine(RegainHunger());
						}
						if (TimerMaxIdle <= TimerIdle) { TimerIdle = 0; ChooseWaypoint(); }
					}
				}
				if (playerInZone && !falling.isLanding && fps.isAllowedToMove && !PS.Killed && !Chasing)
				{
					Neutral = false;
					Chasing = true;
					Aggro.Play();
				}
			}
			else if (Chasing)
			{
				if (falling.isLanding && !fps.isAllowedToMove && PS.Killed)
				{
					Chasing = false;
					Neutral = true;
					ChooseWaypoint();
				}
				WaypointNumb = 3;
				TimerIdle = 0;
				if (IsAgentReady) Agent.speed = RunSpeed;
				if (!playerInZone)
				{
					// Player left the zone: hold inside the zone and return to patrol after chase timeout.
					if (IsAgentReady) SetZoneDestination(Player.transform.position);
					TimerChase += Time.deltaTime;
					if (MaxTimerChase <= TimerChase) { TimerChase = 0; Neutral = true; Chasing = false; ChooseWaypoint(); }
				}
				else
				{
					TimerChase = 0;
					SetZoneDestination(Player.transform.position);
				}
				float d = Vector3.Distance(transform.position, Player.transform.position);
				bool canReach = playerInZone && d <= 2.6f && !IsBiting && !falling.isLanding && fps.isAllowedToMove && !PS.Killed;
				if (canReach && !meatHand.activeSelf)
				{
					Chasing = false;
					IsBiting = true;
					if (IsAgentReady) Agent.isStopped = true;
					BitePlayer.Play();
					falling.HandleLanding(true);
					FS.TurnItOn();
					Anim.CrossFade(Attack.name, .3f);
					StartCoroutine(HurtPlayerProcess());
				}
				else if (canReach) { if (IsAgentReady) Agent.isStopped = true; }   // holding meat keeps it at bay
				else { if (IsAgentReady) Agent.isStopped = false; }
			}
		}
		else
		{
			Head.material.color = StartSlendrinaBody;
			Hair.material.color = StartSlendrinaHair;
			HeadSlendrina.transform.LookAt(Pl_Head.transform.position);
			if (!SlendrinaFades)
			{
				StartSlendrinaBody.a -= Time.deltaTime * FadingSpeed;
				StartSlendrinaHair.a -= Time.deltaTime * FadingSpeed;
			}
			else
			{
				if (StartSlendrinaBody.a <= .35f) StartSlendrinaBody.a += Time.deltaTime * FadingSpeed;
				if (StartSlendrinaHair.a <= .25f) StartSlendrinaHair.a += Time.deltaTime * FadingSpeed;
			}
			StartSlendrinaBody.a = Mathf.Clamp01(StartSlendrinaBody.a);
			StartSlendrinaHair.a = Mathf.Clamp01(StartSlendrinaHair.a);
		}
		if (!MeatExistent.activeSelf) { PuzzlePlate.enabled = true; PuzzlePlate.performedAction = false; }
		else PuzzlePlate.enabled = false;
		LoopBreath.volume = BGM.InCavern ? 0f : 1f;
	}

	public void UnaliveBaby(AnimationClip Clip)
	{
		Killed = true;
		Anim.CrossFade(Clip.name);
		if (Clip.name == DeadShot.name) BloodSplat.SetActive(true);
		// Killing the baby makes the other enemies permanently angry.
		if (EC.Granny.activeSelf && PlayerPrefs.GetInt("Granny") == 1) TH.AlwaysAngry1 = true;
		if (EC.Grandpa.activeSelf && PlayerPrefs.GetInt("Grandpa") == 1) TH.AlwaysAngry2 = true;
		if (IsAgentReady) Agent.isStopped = true;
		if (Agent != null) Agent.enabled = false;
		LoopBreath.Stop();
		Aggro.Stop();
		DieRoar.Play();
		Eating.Stop();
		BitePlayer.Stop();
		foreach (Collider c in CollidersBody) c.enabled = false;
		StartCoroutine(DeathTour());
		StartCoroutine(WipeOutSlendrina());
		if (EC.NosBat.activeSelf && EC.NosBat.GetComponent<AI_Nos>().enabled) TH.AlwaysAngryNos = true;
		E.UsedWPOnce = true;
	}

	private IEnumerator DeathTour()
	{
		yield return new WaitForSeconds(2f);
		HeadSlendrina.SetActive(true);
		SlendrinaFades = true;
		yield return new WaitForSeconds(20f);
		SlendrinaFades = false;
		yield return new WaitForSeconds(11f);
		HeadSlendrina.SetActive(false);
	}

	private IEnumerator EatingProcess()
	{
		yield return new WaitForSeconds(FinishMealTimer);
		if (Killed) yield break;
		MeatExistent.SetActive(false);
		Eating.Stop();
		Devouring = false;
		WaypointNumb = 0;
		Neutral = true;
		ChooseWaypoint();
	}

	private IEnumerator HurtPlayerProcess()
	{
		yield return new WaitForSeconds(1.5f);
		if (Killed) yield break;
		IsBiting = false;
		Neutral = true;
		if (IsAgentReady) Agent.isStopped = false;
		WaypointNumb = 0;
		ChooseWaypoint();
	}

	private IEnumerator RegainHunger()
	{
		yield return new WaitForSeconds(30f);
		CalledGranny = false;
	}

	private IEnumerator SFXOnTrack()
	{
		Aggro.Stop();
		DieRoar.Stop();
		BitePlayer.Stop();
		Eating.Stop();
		yield return new WaitForSeconds(.2f);
		Aggro.volume = 1f;
		DieRoar.volume = 1f;
		BitePlayer.volume = 1f;
		Eating.volume = 1f;
	}

	public void ChooseWaypointDirect()
	{
		if (Killed) return;
		SetZoneDestination(OutsideHome.position);
		WaypointNumb = 3;
		lPointWay = 3;
	}

	// Picks a different spot than last time: the two far spots, outside its home, or (if the bell may be rung) the bell.
	public void ChooseWaypoint()
	{
		if (Killed) return;
		int pick;
		do { pick = UnityEngine.Random.Range(0, 4); WaypointNumb = pick; } while (pick == lPointWay);
		if (pick == 1)
		{
			SetZoneDestination(DistantP2.position);
			WaypointNumb = 1; lPointWay = 1;
		}
		else if (pick == 3)
		{
			SetZoneDestination(OutsideHome.position);
			lPointWay = WaypointNumb;
		}
		else if (pick == 2 && (Player.activeSelf || !CalledGranny) && UnityEngine.Random.Range(0, 3) == 1)
		{
			SetZoneDestination(RingBell.position);
			WaypointNumb = 2; lPointWay = 2;
		}
		else
		{
			SetZoneDestination(DistantP1.position);
			WaypointNumb = 0; lPointWay = 0;
		}
		TimerMaxIdle = 7f;
	}

	// The player opens the closed backyard door near the baby.
	public void BackyardDoor()
	{
		if (Killed) return;
		Animated door = BYDoor.GetComponent<Animated>();
		if (!door.Closed || door.AnimatedObject.isPlaying) return;
		door.OpeningClosingAttempts();
	}

	private IEnumerator WipeOutSlendrina()
	{
		if (PlayerPrefs.GetInt("SlendrinaEnemy") == 1)
		{
			Slendrina.DisappearLogic();
			Slendrina.TimerTeleport = -50f;
		}
		yield return new WaitForSeconds(2f);
		Slendrina.gameObject.transform.parent.gameObject.SetActive(false);
	}
}
