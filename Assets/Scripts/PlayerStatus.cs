using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class PlayerStatus : MonoBehaviour
{
	public GameObject Player;
	public PickRay PickRay;
	public Days Days;
	public GameObject TimerUI;
	public float TimerCurrentRun;
	public TMP_Text TimerText;
	public GameObject BedAwakenBody;
	public GameObject UIMain;
	public GameObject TextUI;
	public Image BlackScreen;
	public GameObject RagdollPlayer;
	public Transform SpawnRagdollPos;
	public Transform SpawnRagdollPos2;
	public GameObject BloodSpatterHit;
	public bool CanBloodSpatter;
	public ScreenEffects ScreenEffects;
	public FlashLightManager FLM;
	public bool IsJumpscared;
	public bool Killed;
	public AudioClip SoundHurt;
	public bool LookAtGranny;
	public bool LookAtGrandpa;
	public bool LookAtNos;
	public float LookSpeed;
	public GameObject PauseSet;
	public GameObject GrannyPLook;
	public GameObject GrandpaPLook;
	public GameObject NosPLook;
	public GameObject Camera;
	public GameObject CameraPivot;
	public Vector3 FinalLookDirection;
	public float MaxFOV;
	public float SpeedFOVFade;
	public Camera PlayerCam;
	[Header("HidingSpots")]
	public bool HidingFromMom;
	public bool HidingUnderThings;
	public bool HidingInClosets;
	public bool HidingFromHouseEnemy;
	public GameObject TeddyHand;
	public bool HasTeddy;
	public bool InBed1;
	public bool InBed2;
	public bool InBed3;
	public bool InBed4;
	public bool InBed5;
	public BedHide BedHide1;
	public BedHide BedHide2;
	public BedHide BedHide3;
	public BedHide BedHide4;
	public BedHide BedHide5;
	public Transform BedCam1;
	public Transform BedCam2;
	public Transform BedCam3;
	public Transform BedCam4;
	public Transform BedCam5;
	public GameObject Granny;
	public GameObject Grandpa;
	public TeddyHunt TH;
	public EnemyController EC;
	public GameObject E1;
	public GameObject E2;
	public Escapes Escapedo;
	public ClosetUnhid CUnh1;
	public ClosetUnhid CUnh2;
	public ClosetUnhid CUnh3;
	public bool TimerStopped;
	public Animation ShakeAnim;
	public Eyes_Granny EyesGranny;
	public Eyes_Grandpa EyesGrandpa;
	public Ladder_Trigger LT;

		private Coroutine _deathRoutine;
		private Coroutine _jumpscareFallbackRoutine;
		private bool _deathFinalized;
		private Animation[] _sceneAnimsCache;

		public PlayerStatus() { LookSpeed = 15f; MaxFOV = 50f; SpeedFOVFade = 4f; }
		private void LookToward(GameObject target, bool setFinal)
		{
			if (PlayerCam != null && PlayerCam.fieldOfView > MaxFOV) PlayerCam.fieldOfView -= Time.deltaTime * SpeedFOVFade;
			if (CameraPivot == null || target == null) return;
			Vector3 direction = target.transform.position - CameraPivot.transform.position;
			if (direction.sqrMagnitude > 0.0001f)
				CameraPivot.transform.rotation = Quaternion.Slerp(CameraPivot.transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 20f);
			if (setFinal) FinalLookDirection = direction.normalized;
		}
		private void Update()
		{
			// Caught: the camera is pulled toward the enemy's face (and zooms in a little).
			if (LookAtGrandpa && GrandpaPLook != null) LookToward(GrandpaPLook, false);
			if (LookAtGranny && GrannyPLook != null) LookToward(GrannyPLook, true);
			if (LookAtNos && NosPLook != null) LookToward(NosPLook, true);
			// The run timer counts while the player is up (not in the wake-up bed).
			if (BedAwakenBody != null && !BedAwakenBody.activeSelf && !TimerStopped)
			{
				TimerCurrentRun += Time.deltaTime;
				if (TimerText != null)
				{
					int minutes = Mathf.FloorToInt(TimerCurrentRun / 60f);
					int seconds = Mathf.FloorToInt(TimerCurrentRun % 60f);
					int milliseconds = Mathf.FloorToInt(TimerCurrentRun * 1000f % 1000f);
					TimerText.text = string.Format("{0:00}:{1:00}.{2:000}", minutes, seconds, milliseconds);
				}
			}
			else if (TimerStopped && TimerText != null) TimerText.color = Color.red;
			// Timer visibility (optional legacy object).
			if (TimerUI != null)
			{
				int showTimer = PlayerPrefs.GetInt("GameTimer");
				if (showTimer == 0 && TimerUI.activeSelf) TimerUI.SetActive(false);
				if (!TimerUI.activeSelf && showTimer == 1) TimerUI.SetActive(true);
			}
		}
		public void PlayerGettingStopped()
		{
			IsJumpscared = true;
			if (Player != null)
			{
				MobileFPS fps = Player.GetComponent<MobileFPS>();
				if (fps != null) { fps.isAllowedToMove = false; fps.AbleToMove = false; }
				CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
				if (crouch != null)
				{
					if (crouch.IsCrouched) crouch.CrouchStopJumpscare();
					if (crouch.isCrouching) crouch.CrouchStopJumpscare();
					crouch.Disabled = true;
				}
			}
			PickRay?.DeathAction();
		}
		public void DamageFeet()
		{
			if (SoundHurt != null && Player != null)
				AudioSource.PlayClipAtPoint(SoundHurt, Player.transform.position);
			if (ScreenEffects != null)
			{
				ScreenEffects.HurtPlayer();
				if (ScreenEffects.BloodScreenHit != null) ScreenEffects.BloodScreenHit.gameObject.SetActive(true);
			}
			Granny2Enhanced.UI.GameHUDController.Instance?.SetPlayerHitVisible(true);
		}
		public void DamageSpider()
		{
			if (ScreenEffects != null)
			{
				ScreenEffects.HurtPlayer();
				if (ScreenEffects.BloodBitenScreen != null) ScreenEffects.BloodBitenScreen.gameObject.SetActive(true);
			}
			Granny2Enhanced.UI.GameHUDController.Instance?.SetBitenVisible(true);
		}
		private void CalmEnemies()
		{
			if (TH != null) { TH.AlwaysAngry1 = false; TH.AlwaysAngry2 = false; TH.AlwaysAngryNos = false; }
			if (EC != null)
			{
				EC.GrannyKilled = false;
				EC.GrandpaKilled = false;
				if (EC.GrandpaBed != null) EC.GrandpaBed.SetActive(false);
			}
		}
		private void ClearBeds(bool nearOnly)
		{
			foreach (BedHide bed in new[] { BedHide1, BedHide2, BedHide3, BedHide4, BedHide5 })
			{
				if (bed == null) continue;
				if (!nearOnly) bed.InBed = false;
				bed.NearBed = false;
			}
			InBed1 = false;
			InBed2 = false;
			InBed3 = false;
			InBed4 = false;
			InBed5 = false;
		}
		private void ResetHiding()
		{
			if (CUnh1 != null) CUnh1.Hid = false;
			if (CUnh2 != null) CUnh2.Hid = false;
			if (CUnh3 != null) CUnh3.Hid = false;
			if (EyesGranny != null) EyesGranny.PlayerSpotted = false;
			if (EyesGrandpa != null) EyesGrandpa.PlayerSpotted = false;
		}
		private void StopEnemies()
		{
			if (PlayerPrefs.GetInt("Granny") == 1 && Granny != null) Granny.GetComponent<AI_Granny>()?.StopAI();
			if ((PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2) && Grandpa != null) Grandpa.GetComponent<AI_Grandpa>()?.StopAI();
		}
		public AnimationClip FindPlayerClip(string clipName)
		{
			if (string.IsNullOrEmpty(clipName)) return null;
			if (ShakeAnim != null)
			{
				var c = ShakeAnim.GetClip(clipName);
				if (c != null) return c;
			}
			if (Player != null)
			{
				var childAnims = Player.GetComponentsInChildren<Animation>(true);
				for (int i = 0; i < childAnims.Length; i++)
				{
					var c = childAnims[i] != null ? childAnims[i].GetClip(clipName) : null;
					if (c != null) return c;
				}
				var parentAnims = Player.GetComponentsInParent<Animation>(true);
				for (int i = 0; i < parentAnims.Length; i++)
				{
					var c = parentAnims[i] != null ? parentAnims[i].GetClip(clipName) : null;
					if (c != null) return c;
				}
			}
			// Fallback: scan all scene Animation components (including inactive) so clips on sibling/root camera rigs are always found.
			if (_sceneAnimsCache == null || _sceneAnimsCache.Length == 0)
				_sceneAnimsCache = FindObjectsByType<Animation>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			for (int i = 0; i < _sceneAnimsCache.Length; i++)
			{
				var anim = _sceneAnimsCache[i];
				if (anim == null) continue;
				var c = anim.GetClip(clipName);
				if (c != null) return c;
			}
			return null;
		}
		private AnimationClip PickDeathClip(bool electric, bool squid = false)
		{
			if (electric)
				return FindPlayerClip("playerElectric") ?? FindPlayerClip("playerElectric_0");
			if (squid)
				return FindPlayerClip("PlayerEaten") ?? FindPlayerClip("playerEaten_0");
			if (LookAtGranny)
				return FindPlayerClip("PlayerDie") ?? FindPlayerClip("PlayerDie2");
			if (LookAtGrandpa)
				return FindPlayerClip("PlayerDie2") ?? FindPlayerClip("PlayerDie");
			if (LookAtNos)
				return UnityEngine.Random.value < 0.5f
					? (FindPlayerClip("PlayerDie") ?? FindPlayerClip("PlayerDie2"))
					: (FindPlayerClip("PlayerDie2") ?? FindPlayerClip("PlayerDie"));
			return UnityEngine.Random.value < 0.5f
				? (FindPlayerClip("PlayerDie") ?? FindPlayerClip("PlayerDie2"))
				: (FindPlayerClip("PlayerDie2") ?? FindPlayerClip("PlayerDie"));
		}
		private bool IsActorCollider(Collider col)
		{
			if (col == null) return true;
			if (col is CharacterController) return true;
			Transform t = col.transform;
			if (Player != null && t.IsChildOf(Player.transform)) return true;
			if (Granny != null && t.IsChildOf(Granny.transform)) return true;
			if (Grandpa != null && t.IsChildOf(Grandpa.transform)) return true;
			if (EC != null)
			{
				if (EC.Granny != null && t.IsChildOf(EC.Granny.transform)) return true;
				if (EC.Grandpa != null && t.IsChildOf(EC.Grandpa.transform)) return true;
			}
			if (t.GetComponentInParent<RagdollPL>() != null) return true;
			if (t.GetComponentInParent<AI_Granny>() != null) return true;
			if (t.GetComponentInParent<AI_Grandpa>() != null) return true;
			if (t.GetComponentInParent<AI_Nos>() != null) return true;
			if (t.GetComponentInParent<AI_Slendrina>() != null) return true;
			return false;
		}
		private float FindTrueFloorY(Vector3 eyePos)
		{
			// RaycastAll ignoring triggers, Player's own CharacterController, and enemy colliders so floorY never locks onto chest height.
			RaycastHit[] hits = Physics.RaycastAll(eyePos + Vector3.up * 0.1f, Vector3.down, 8f, ~0, QueryTriggerInteraction.Ignore);
			float bestY = float.NegativeInfinity;
			for (int i = 0; i < hits.Length; i++)
			{
				var h = hits[i];
				if (IsActorCollider(h.collider)) continue;
				if (h.normal.y < 0.55f) continue;
				if (h.point.y > eyePos.y - 0.5f) continue;
				if (h.point.y > bestY) bestY = h.point.y;
			}
			if (!float.IsNegativeInfinity(bestY))
				return bestY;
			if (Player != null)
			{
				var cc = Player.GetComponent<CharacterController>();
				if (cc != null)
				{
					float sy = Mathf.Abs(Player.transform.lossyScale.y);
					return Player.transform.position.y + (cc.center.y - cc.height * 0.5f) * sy;
				}
				return Player.transform.position.y;
			}
			return eyePos.y - 1.65f;
		}
		private void CaptureEyeTransform(out Vector3 eyePos, out Quaternion eyeYaw, out float floorY)
		{
			Transform eyeRef = PlayerCam != null ? PlayerCam.transform : (CameraPivot != null ? CameraPivot.transform : (Player != null ? Player.transform : transform));
			eyePos = eyeRef.position;
			float yaw = eyeRef.eulerAngles.y;
			eyeYaw = Quaternion.Euler(0f, yaw, 0f);
			floorY = FindTrueFloorY(eyePos);
		}
		private void SpawnDeathRagdoll(bool electric, bool squid, Vector3 spawnPos, Quaternion spawnRot, Vector3 eyePos, Quaternion eyeYaw, float floorY)
		{
			if (RagdollPlayer == null) return;
			AnimationClip preselectedClip = PickDeathClip(electric, squid);
			GameObject ragdoll = Instantiate(RagdollPlayer, spawnPos, spawnRot);
			if (electric)
			{
				var dr = ragdoll.GetComponent<DeathRagdoll>();
				if (dr != null) dr.ElectricDeath = true;
			}
			var rpl = ragdoll.GetComponentInChildren<RagdollPL>(true);
			if (rpl != null)
			{
				rpl.ManagerPL = gameObject;
				if (preselectedClip != null)
					rpl.PlayDeathAnimation(preselectedClip, lockPhysics: !electric, eyeWorldPos: eyePos, eyeWorldYaw: eyeYaw, floorY: floorY);
			}
		}
		private void ShowBloodOverlay(bool squid)
		{
			if (ScreenEffects != null)
			{
				ScreenEffects.Blood = 1f;
				ScreenEffects.Hurt = true;
				if (ScreenEffects.BloodScreenHit != null)
					ScreenEffects.BloodScreenHit.gameObject.SetActive(true);
			}
			var hud = Granny2Enhanced.UI.GameHUDController.Instance;
			if (hud != null)
			{
				hud.SetBloodScreenAlpha(1f);
				hud.SetPlayerHitVisible(true);
				if (squid) hud.SetBitenVisible(true);
			}
		}
		private void StartMeleeJumpscareFallback()
		{
			if (_jumpscareFallbackRoutine != null) StopCoroutine(_jumpscareFallbackRoutine);
			_jumpscareFallbackRoutine = StartCoroutine(MeleeJumpscareFallbackRoutine());
		}
		private IEnumerator MeleeJumpscareFallbackRoutine()
		{
			// Mirror Evolved: guard against AI disable/reset interrupting SmackTimer before KnockDeath runs.
			yield return new WaitForSeconds(1.5f);
			_jumpscareFallbackRoutine = null;
			if (!_deathFinalized && IsJumpscared)
				KnockDeath();
		}
		private void FinalizeDeath(bool electric, bool inBed, bool squid, bool useAltSpawn, bool spawnSpatter)
		{
			if (_deathFinalized) return;
			_deathFinalized = true;

			if (_jumpscareFallbackRoutine != null)
			{
				StopCoroutine(_jumpscareFallbackRoutine);
				_jumpscareFallbackRoutine = null;
			}

			if (E1 != null) E1.SetActive(false);
			if (E2 != null) E2.SetActive(false);
			if (UIMain != null) UIMain.SetActive(false);
			if (TextUI != null) TextUI.SetActive(false);
			if (LT != null) LT.ForcedStopClimbing();
			if (Escapedo != null) Escapedo.DiedOnce = true;
			if (PlayerPrefs.GetInt("FlashLightIsOn") == 1 && FLM != null) FLM.DisableFlashlightStatus();

			CaptureEyeTransform(out Vector3 eyePos, out Quaternion eyeYaw, out float floorY);
			Transform sp = useAltSpawn ? (SpawnRagdollPos2 != null ? SpawnRagdollPos2 : SpawnRagdollPos) : (SpawnRagdollPos != null ? SpawnRagdollPos : SpawnRagdollPos2);
			Vector3 spawnPos = sp != null ? sp.position : (Player != null ? Player.transform.position : transform.position);
			Quaternion spawnRot = sp != null ? sp.rotation : (Player != null ? Player.transform.rotation : Quaternion.identity);

			// Always drop held items safely first (PickRay.DeathAction is now null-safe).
			PickRay?.DeathAction();

			if (!squid && !inBed)
			{
				if (Player != null) Player.SetActive(false);
				SpawnDeathRagdoll(electric, false, spawnPos, spawnRot, eyePos, eyeYaw, floorY);
			}
			else if (squid && Player != null)
			{
				MobileFPS fps = Player.GetComponent<MobileFPS>();
				if (fps != null) { fps.CanFade = true; fps.SpeedFade = 20f; }
			}

			ShowBloodOverlay(squid);

			if (spawnSpatter && CanBloodSpatter && BloodSpatterHit != null && CameraPivot != null)
				Instantiate(BloodSpatterHit, CameraPivot.transform.position, BloodSpatterHit.transform.rotation);

			if (ScreenEffects != null) ScreenEffects.NormalSee = squid;
			ClearBeds(false);
			HidingFromMom = false;
			CalmEnemies();
			if (!squid) StopEnemies();

			if (_deathRoutine != null) StopCoroutine(_deathRoutine);
			_deathRoutine = StartCoroutine(DeathSequence(inBed, squid));
		}
		private IEnumerator DeathSequence(bool inBed, bool squid)
		{
			// Hold death camera + bloodsplash long enough to clearly see the fall/roll and hit overlay.
			float holdTime = squid ? 3.6f : (inBed ? 2.2f : 4.5f);
			yield return new WaitForSeconds(holdTime);

			// Smoothly fade black screen in (pure UI Toolkit + Days sync).
			float fadeDuration = squid ? 0.4f : 1.4f;
			float elapsed = 0f;
			while (elapsed < fadeDuration)
			{
				elapsed += Time.deltaTime;
				float a = Mathf.Clamp01(elapsed / fadeDuration);
				Granny2Enhanced.UI.GameHUDController.Instance?.SetBlackStartAlpha(a);
				if (Days != null) Days.SetBlackScreenTarget(a, 0.05f);
				yield return null;
			}
			Granny2Enhanced.UI.GameHUDController.Instance?.SetBlackStartAlpha(1f);
			if (Days != null) Days.SetBlackScreenTarget(1f, 0.01f);

			yield return new WaitForSeconds(inBed ? 1.5f : 0.6f);

			if (squid && Player != null)
			{
				var fps = Player.GetComponent<MobileFPS>();
				if (fps != null) fps.CanFade = false;
				Player.SetActive(false);
			}
			if (inBed)
			{
				foreach (BedHide bed in new[] { BedHide1, BedHide2, BedHide3, BedHide4, BedHide5 })
					if (bed != null) bed.DisableDeath();
				ClearBeds(false);
			}
			else
			{
				ClearBeds(true);
			}

			ClearDeathVisuals();
			_deathRoutine = null;
			AfterDeath();
		}
		public void ClearDeathVisuals()
		{
			ScreenEffects?.ClearBloodImmediate();
			var hud = Granny2Enhanced.UI.GameHUDController.Instance;
			if (hud != null)
			{
				hud.SetPlayerHitVisible(false);
				hud.SetBitenVisible(false);
				hud.SetBloodScreenAlpha(0f);
			}
		}
		public void ResetDeathState()
		{
			if (_deathRoutine != null) { StopCoroutine(_deathRoutine); _deathRoutine = null; }
			if (_jumpscareFallbackRoutine != null) { StopCoroutine(_jumpscareFallbackRoutine); _jumpscareFallbackRoutine = null; }
			Killed = false;
			IsJumpscared = false;
			LookAtGranny = false;
			LookAtGrandpa = false;
			LookAtNos = false;
			HidingFromMom = false;
			HidingFromHouseEnemy = false;
			_deathFinalized = false;
			ClearDeathVisuals();
		}
		// Dragged under by the squid: the screen fades and the day restarts.
		public void SquidDeath()
		{
			if (Killed || _deathFinalized) return;
			Killed = true;
			PlayerGettingStopped();
			FinalizeDeath(electric: false, inBed: false, squid: true, useAltSpawn: false, spawnSpatter: false);
		}
		public void GrannyCaughtYou()
		{
			if (Killed || IsJumpscared) return;
			CalmEnemies();
			PlayerGettingStopped();
			LookAtGranny = true;
			LookAtGrandpa = false;
			LookAtNos = false;
			IsJumpscared = true;
			if (Escapedo != null) Escapedo.DiedOnce = true;
			if (LT != null) LT.ForcedStopClimbing();
			StartMeleeJumpscareFallback();
		}
		public void GrannyCaughtYouBed()
		{
			if (Killed || _deathFinalized) return;
			Killed = true;
			CalmEnemies();
			LookAtGranny = true;
			IsJumpscared = true;
			if (Escapedo != null) Escapedo.DiedOnce = true;
			FinalizeDeath(electric: false, inBed: true, squid: false, useAltSpawn: false, spawnSpatter: true);
		}
		public void GrandpaCaughtYou()
		{
			if (Killed || IsJumpscared) return;
			CalmEnemies();
			PlayerGettingStopped();
			LookAtGranny = false;
			LookAtGrandpa = true;
			LookAtNos = false;
			IsJumpscared = true;
			if (Escapedo != null) Escapedo.DiedOnce = true;
			if (LT != null) LT.ForcedStopClimbing();
			StartMeleeJumpscareFallback();
		}
		public void GrandpaCaughtYouBed()
		{
			if (Killed || _deathFinalized) return;
			Killed = true;
			CalmEnemies();
			LookAtGrandpa = true;
			IsJumpscared = true;
			if (Escapedo != null) Escapedo.DiedOnce = true;
			FinalizeDeath(electric: false, inBed: true, squid: false, useAltSpawn: false, spawnSpatter: true);
		}
		public void NosCaughtYou()
		{
			if (Killed || IsJumpscared) return;
			CalmEnemies();
			PlayerGettingStopped();
			LookAtGranny = false;
			LookAtGrandpa = false;
			LookAtNos = true;
			IsJumpscared = true;
			if (Escapedo != null) Escapedo.DiedOnce = true;
			StartMeleeJumpscareFallback();
		}
		// Knocked out (by Granny, Grandpa, or Nos): plays enemy-specific death camera clip, shows bloodscreen overlay, and starts next day.
		public void KnockDeath()
		{
			if (_deathFinalized) return;
			if (!Killed)
			{
				Killed = true;
				IsJumpscared = true;
				PlayerGettingStopped();
			}
			FinalizeDeath(electric: false, inBed: false, squid: false, useAltSpawn: true, spawnSpatter: true);
		}
		// Killed (shot, fell, electrocuted...): plays death camera clip, shows bloodscreen overlay, and starts next day.
		public void NormalDeath(bool electric)
		{
			FallingHolder falling = Player != null ? Player.GetComponent<FallingHolder>() : null;
			if ((falling != null && (falling.isFalling || falling.isLanding)) || Killed || _deathFinalized) return;
			Killed = true;
			IsJumpscared = true;
			PlayerGettingStopped();
			FinalizeDeath(electric: electric, inBed: false, squid: false, useAltSpawn: false, spawnSpatter: true);
		}
		public void SpawnRagdoll()
		{
			if (RagdollPlayer == null) return;
			Vector3 forward = CameraPivot != null ? CameraPivot.transform.forward : transform.forward;
			forward.y = 0;
			if (forward.sqrMagnitude < .0001f && Player != null) { forward = Player.transform.forward; forward.y = 0; }
			Transform sp = SpawnRagdollPos2 != null ? SpawnRagdollPos2 : (SpawnRagdollPos != null ? SpawnRagdollPos : transform);
			Instantiate(RagdollPlayer, sp.position, forward.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(forward) : sp.rotation);
		}
		private void AfterDeath()
		{
			LookAtGranny = false;
			LookAtGrandpa = false;
			LookAtNos = false;
			HidingFromMom = false;
			HidingFromHouseEnemy = false;
			IsJumpscared = false;
			Killed = false;
			_deathFinalized = false;
			if (ScreenEffects != null) ScreenEffects.NormalSee = false;
			ResetHiding();
			if (Days == null) Days = FindFirstObjectByType<Days>(FindObjectsInactive.Include);
			Days?.StartNew();
		}
}
