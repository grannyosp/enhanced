using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DoorLogic : MonoBehaviour
{
	public float OpeningTimer;
	public float ClosingTimer;
	public AudioSource Audio;
	public AudioClip CloseSound;
	public AudioClip OpenSound;
	public AudioClip LockedSound;
	public Animation AnimatedObject;
	public AnimationClip OpenAnimation;
	public AnimationClip CloseAnimation;
	public AnimationClip LockedAnim;
	public bool Locked;
	public bool Closed;
	public bool CanBeLayer;
	public bool EnabledAnim;
	[Header("Door Lock Related")]
	public bool DoorLockPlaced;
	public float TimerLock;
	public float MaxTimerLock;
	public DoorLock_Obstacle DLO;
	public DoorLock_Obstacle DLO2;
	public GameObject CurrentDoorLock;
	public bool TimerEndedDrop;

	public bool EnemyPassingThrough { get; private set; }
	private Coroutine _enemyPassCoroutine;

	private void Start()
	{
		switch (PlayerPrefs.GetInt("Diff"))
		{
			case 0: case 1: MaxTimerLock = 45f; break;
			case 2: MaxTimerLock = 20f; break;
			case 3: MaxTimerLock = 8f; break;
			case 4: MaxTimerLock = 4f; break;
		}
	}

	private void Update()
	{
		if (CurrentDoorLock != null) DoorLockPlaced = true;
		else if (DoorLockPlaced)
		{
			DoorLockPlaced = false;
			Locked = false;
			if (DLO != null) DLO.Victim = false;
			if (DLO2 != null) DLO2.Victim = false;
		}
		if (DLO == null || DLO2 == null) return;
		if (!DLO.Victim && !DLO2.Victim) { if (TimerLock != 0f) TimerLock = 0; return; }
		TimerLock += Time.deltaTime;
		if (TimerLock < MaxTimerLock) return;
		TimerLock = 0;
		if (DLO.Victim) { Destroy(CurrentDoorLock); DLO.EliminateItself(); Locked = false; }
		if (DLO2.Victim) { Destroy(CurrentDoorLock); DLO2.EliminateItself(); Locked = false; }
	}

	public void OpenAction()
	{
		if (AnimatedObject != null && OpenAnimation != null) AnimatedObject.Play(OpenAnimation.name);
		if (CanBeLayer) gameObject.layer = LayerMask.NameToLayer("Door");
		if (Audio != null && OpenSound != null) Audio.PlayOneShot(OpenSound);
		Closed = false;
		StartCoroutine(OpeningAction());
	}

	public void CloseAction()
	{
		if (AnimatedObject != null && CloseAnimation != null) AnimatedObject.Play(CloseAnimation.name);
		if (CanBeLayer) gameObject.layer = LayerMask.NameToLayer("Door");
		if (Audio != null && CloseSound != null) Audio.PlayOneShot(CloseSound);
		Closed = true;
		StartCoroutine(ClosingAction());
	}

	public void OpeningClosingAttempts()
	{
		if (Locked)
		{
			if (AnimatedObject != null && LockedAnim != null) AnimatedObject.Play(LockedAnim.name);
			if (Audio != null && LockedSound != null) Audio.PlayOneShot(LockedSound);
			return;
		}
		if (!Closed) CloseAction();
		else OpenAction();
	}

	public void AttemptCloseNewDay()
	{
		if (!Closed && !Locked) CloseAction();
	}

	private IEnumerator OpeningAction()
	{
		yield return new WaitForSeconds(OpeningTimer);
		if (CanBeLayer) gameObject.layer = LayerMask.NameToLayer("Non-Ground");
	}

	private IEnumerator ClosingAction()
	{
		yield return new WaitForSeconds(ClosingTimer);
		if (CanBeLayer) gameObject.layer = LayerMask.NameToLayer("Non-Ground");
	}

	public void EnemyOpeningFromLockState()
	{
		if (EnemyPassingThrough) return;
		EnemyPassingThrough = true;
		Locked = false;
		if (Closed) OpenAction();
		if (_enemyPassCoroutine != null) StopCoroutine(_enemyPassCoroutine);
		_enemyPassCoroutine = StartCoroutine(EnemyOpeningFromLockStateTimed());
	}

	public IEnumerator EnemyOpeningFromLockStateTimed()
	{
		yield return new WaitForSeconds(4f);
		if (!Closed) CloseAction();
		Locked = true;
		EnemyPassingThrough = false;
		_enemyPassCoroutine = null;
	}
}
