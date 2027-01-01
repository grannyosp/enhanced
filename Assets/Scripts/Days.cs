using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Days : MonoBehaviour
{
	public GameObject ShakeCam;
	public GameObject GroundC;
	public GameObject Player;
	public GameObject CamN;
	public Transform PositionPlayerBack;
	public float CurrentDay;
	public bool ExtraDay;
	public float FadeSpeedText;
	public Image BlackScreen;
	public AudioSource AudioHold;
	public AudioClip DayTextPopup;
	public Animation PlayerBedAnim;
	public GameObject BedNoise;
	public GameObject UIElements;
	public Image Text_Day1;
	public Image Text_Day2;
	public Image Text_Day3;
	public Image Text_Day4;
	public Image Text_Day5Final;
	public bool BeganDay;
	public GameObject Day4Blood;
	public GameObject BedBlood;
	public GameObject PauseManager;
	public GameObject ExtremeLock;
	public GameObject HardLock;
	public GameObject NormalFeature;
	public GameObject ExtremeFeature;
	public GameObject ImpossibleFeature;
	public TriggerFall[] FallingObjectsImpossibleDisable;
	public GameObject[] ElectricCableSecond;
	public GameObject Texts;
	public BGManager BGManager;
	public ScreenEffects ScreenEffects;
	public PickRay RayPick;
	public AudioSource IGSource;
	public AudioSource OutSource;
	public AudioSource HuntSource;
	public Material Normal;
	public Material NM;
	public AudioClip HuntDefaultNM;
	public AudioClip BGNM;
	public MeshRenderer WaterSewer;
	public MeshRenderer WaterBY;
	public Material WaterSewerNM;
	public Material WaterBYNM;
	public EnemyController EC;
	public Furniture Furni;
	public RayRemoveTraps RemoveRay;
	public float ValueFade;
	public GameObject[] BCams;
	public ParticleSystem[] ElectricStuffDoor;
	public Light[] ElectricStuffDoorLights;
	public Gameovers GOvers;
	public GameObject NMStuff2;
	public GameObject NMLeaks;
	public GameObject NMSpiders;
	public GameObject SecurityKey;
	public GameObject SpecialKey;
	public GameObject RegCreaks;
	public GameObject ExCreaks;
	public GameObject ImCreaks;
	public GameObject ShotgunThere;
	public GameObject[] AmmoDisableImpossible;
	public ClosetUnhid CUnh1;
	public ClosetUnhid CUnh2;
	public ClosetUnhid CUnh3;
	public GameObject[] DeactivatedOnStart;
	public GameObject LadderUIDisable;
	public RayRemoveTraps RRay;
	[Header("Openables")]
	public Animated[] AnimatedOnes;
	public DoorLogic[] Doors;

		private Vector3 _initialGroundCLocalPos;
		private Vector3 _initialShakeCamLocalPos;
		private Vector3 _initialCamNLocalPos;
		private bool _capturedRigDefaults;

		private void Awake()
		{
			CaptureCameraRigDefaults();
		}

		private void CaptureCameraRigDefaults()
		{
			if (_capturedRigDefaults) return;
			_capturedRigDefaults = true;
			if (GroundC != null) _initialGroundCLocalPos = GroundC.transform.localPosition;
			if (ShakeCam != null) _initialShakeCamLocalPos = ShakeCam.transform.localPosition;
			if (CamN != null) _initialCamNLocalPos = CamN.transform.localPosition;
		}

		// Difficulty features and locks, fog, nightmare textures and the skybox, then the first day starts.
		private void Start()
		{
			CaptureCameraRigDefaults();
			StartCoroutine(StartDays());
			foreach (GameObject go in DeactivatedOnStart) go.SetActive(false);
			int diff = PlayerPrefs.GetInt("Diff");
			bool extraLocks = PlayerPrefs.GetInt("EL") == 1;
			if (extraLocks)
			{
				ExtremeLock.SetActive(true);
				HardLock.SetActive(true);
				SpecialKey.SetActive(true);
			}
			else
			{
				ExtremeFeature.SetActive(false);
				ImpossibleFeature.SetActive(false);
				ExtremeLock.SetActive(false);
				HardLock.SetActive(false);
			}
			switch (diff)
			{
				case 0:
					NormalFeature.SetActive(false);
					ExtremeFeature.SetActive(false);
					ImpossibleFeature.SetActive(false);
					break;
				case 1:
					if (!extraLocks) NormalFeature.SetActive(true);
					ExtremeFeature.SetActive(false);
					ImpossibleFeature.SetActive(false);
					break;
				case 2:
					HardLock.SetActive(true);
					if (!extraLocks) NormalFeature.SetActive(true);
					ExtremeFeature.SetActive(false);
					ImpossibleFeature.SetActive(false);
					break;
				case 3:
					NormalFeature.SetActive(false);
					ExtremeFeature.SetActive(true);
					ImpossibleFeature.SetActive(false);
					ExtremeLock.SetActive(true);
					HardLock.SetActive(true);
					SpecialKey.SetActive(true);
					RenderSettings.fog = true;
					RenderSettings.fogEndDistance = 13.5f;
					break;
				case 4:
					NormalFeature.SetActive(false);
					ExtremeFeature.SetActive(false);
					ImpossibleFeature.SetActive(true);
					ExtremeLock.SetActive(true);
					HardLock.SetActive(true);
					SpecialKey.SetActive(true);
					// Impossible: no falling-object traps, the second electric cable, thick fog, less ammo.
					foreach (TriggerFall fall in FallingObjectsImpossibleDisable) Destroy(fall);
					foreach (GameObject cable in ElectricCableSecond) cable.SetActive(true);
					RenderSettings.fog = true;
					RenderSettings.fogEndDistance = 7.4f;
					foreach (GameObject ammo in AmmoDisableImpossible) ammo.SetActive(false);
					break;
			}
			if (diff != 3 && diff != 4)
			{
				if (PlayerPrefs.GetInt("Dark") == 1)
				{
					RenderSettings.fog = true;
					RenderSettings.fogEndDistance = 13.5f;
					RenderSettings.skybox = null;
				}
				else RenderSettings.fog = false;
			}
			bool nightmare = PlayerPrefs.GetInt("Textures") == 1;
			Material skybox = null;
			if (nightmare)
			{
				IGSource.clip = BGNM;
				HuntSource.clip = HuntDefaultNM;
				WaterSewer.sharedMaterial = WaterSewerNM;
				WaterBY.sharedMaterial = WaterBYNM;
				NMLeaks.SetActive(true);
				NMSpiders.SetActive(true);
				foreach (ParticleSystem p in ElectricStuffDoor) { if (p == null) continue; var main = p.main; main.startColor = new Color(1f, 0f, 0f, 1f); }
				foreach (Light l in ElectricStuffDoorLights) l.color = new Color(1f, 0f, 0f, 1f);
				if (diff != 3 && diff != 4 && diff != 5 && PlayerPrefs.GetInt("Dark") != 1 && PlayerPrefs.GetInt("FlashLightIsOn") != 1) skybox = NM;
			}
			else if (diff != 3 && diff != 4 && diff != 5 && PlayerPrefs.GetInt("Dark") != 1 && PlayerPrefs.GetInt("FlashLightIsOn") != 1) skybox = Normal;
			RenderSettings.skybox = skybox;
			if (PlayerPrefs.GetInt("Grandpa", 1) == 0 && SecurityKey != null) SecurityKey.SetActive(true);
		}
		private int _activeDayBanner;
		private float _blackFadeAlpha = 1f;
		private float _blackFadeTarget = 1f;
		private float _blackFadeSpeed;
		public int ActiveDayBanner => _activeDayBanner;
		public float ActiveBlackAlpha => _blackFadeAlpha;

		public void SetBlackScreenTarget(float targetAlpha, float duration)
		{
			_blackFadeTarget = Mathf.Clamp01(targetAlpha);
			_blackFadeSpeed = duration > 0.001f ? 1f / duration : 100f;
			if (duration <= 0.05f) _blackFadeAlpha = _blackFadeTarget;
			if (BlackScreen != null) BlackScreen.CrossFadeAlpha(_blackFadeTarget, duration, false);
		}

		// The day title fades in while BeganDay; B fast-forwards the wake-up while the player is still in bed.
		private void Update()
		{
			ValueFade = Mathf.Clamp01(ValueFade + (BeganDay ? 2f : -2f) * Time.deltaTime);
			if (!Mathf.Approximately(_blackFadeAlpha, _blackFadeTarget))
				_blackFadeAlpha = Mathf.MoveTowards(_blackFadeAlpha, _blackFadeTarget, _blackFadeSpeed * Time.deltaTime);
			foreach (Image text in new[] { Text_Day1, Text_Day2, Text_Day3, Text_Day4, Text_Day5Final })
			{
				if (text == null) continue;
				Color c = text.color;
				text.color = new Color(c.r, c.g, c.b, ValueFade);
			}
			// Drive UI Toolkit HUD directly so Day 1-5 never depends on legacy uGUI.
			if (Granny2Enhanced.UI.GameHUDController.Instance != null)
			{
				if (_activeDayBanner > 0 && ValueFade > 0.005f)
					Granny2Enhanced.UI.GameHUDController.Instance.ShowDayBanner(_activeDayBanner, ValueFade);
				else if (ValueFade <= 0.005f && !BeganDay)
					Granny2Enhanced.UI.GameHUDController.Instance.ShowDayBanner(0, 0f);
			}
			// Keyboard B disabled for Touch Controls; SleepSkipButton calls SkipBedWait().
		}
		public void SkipBedWait()
		{
			if (PlayerBedAnim != null && PlayerBedAnim.transform.parent.gameObject.activeSelf && !Paused.IsPaused)
				Time.timeScale = 15f;
		}
		// After a game over: the next day, or the final game over after day 5 (6 with the extra day).
		public void StartNew()
		{
			Time.timeScale = 1f;
			Paused.IsPaused = false;
			if (Player != null)
			{
				var fps = Player.GetComponent<MobileFPS>();
				if (fps != null) fps.SpeedFade = 1.5f;
			}
			if (CurrentDay < 1f) CurrentDay = 1f;
			if (CurrentDay != (ExtraDay ? 6f : 5f))
			{
				CurrentDay += 1f;
				StartCoroutine(StartDays());
			}
			else if (GOvers != null) GOvers.GameOverCall();
			if (LadderUIDisable != null) LadderUIDisable.SetActive(false);
			if (RRay != null) RRay.LadderHit = false;
		}
		// Each new day the house is reset and the player wakes up in bed again.
		private void ResetForNewDay()
		{
			_activeDayBanner = 0;
			BeganDay = false;
			ValueFade = 0f;
			_blackFadeAlpha = 1f;
			_blackFadeTarget = 1f;
			_blackFadeSpeed = 0f;
			if (BCams != null) foreach (GameObject cam in BCams) if (cam != null) cam.SetActive(false);
			if (UIElements != null) UIElements.SetActive(false);
			if (EC != null && EC.SpawnCheck != null)
			{
				EC.SpawnCheck.Floor2 = false;
				EC.SpawnCheck.Floor1 = true;
			}
			if (EC != null) EC.GrannyKilled = false;
			KillRagdolls();
			if (EC != null && EC.GrannyGoneText != null) EC.GrannyGoneText.gameObject.SetActive(false);
			if (EC != null && EC.GrandpaGoneText != null) EC.GrandpaGoneText.gameObject.SetActive(false);
			DoorsClose();
			if (Furni != null) Furni.CleanUp();
			NoiseObjectsKilled();
			if (RemoveRay != null) RemoveRay.Trapped = false;
			CamFOVReset();
			if (ScreenEffects != null) { ScreenEffects.Hurt = false; ScreenEffects.Blood = 0; }
			if (EC != null) EC.EnemyRearrange();
			if (BGManager != null)
			{
				BGManager.InHouse = true;
				BGManager.InOutside = false;
				BGManager.InAttic = false;
				BGManager.InCavern = false;
				BGManager.InCellar = false;
				if (BGManager.HouseMusic != null) BGManager.HouseMusic.gameObject.SetActive(true);
			}
			CaptureCameraRigDefaults();
			if (GroundC != null) GroundC.transform.localPosition = _initialGroundCLocalPos;
			if (ShakeCam != null)
			{
				ShakeCam.transform.localPosition = _initialShakeCamLocalPos;
				var sr = ShakeCam.GetComponent<ShakeReset>();
				if (sr != null) sr.ResetLogic();
			}
			if (CamN != null)
			{
				CamN.transform.localPosition = _initialCamNLocalPos;
				CamN.transform.localRotation = Quaternion.identity;
			}
			if (Player != null)
			{
				CharacterController controller = Player.GetComponent<CharacterController>();
				CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
				bool wasControllerEnabled = controller != null && controller.enabled;
				if (controller != null) controller.enabled = false;
				Player.transform.position = PositionPlayerBack.position;
				Player.transform.eulerAngles = PositionPlayerBack.eulerAngles;
				if (controller != null)
				{
					Vector3 standCenter = (crouch != null && crouch.originalHeight > 0.5f)
						? crouch.originalCenter
						: new Vector3(0f, 0.63f, 0f);
					float standHeight = (crouch != null && crouch.originalHeight > 0.5f)
						? crouch.originalHeight
						: 2.45f;
					controller.center = standCenter;
					controller.height = standHeight;
					controller.enabled = wasControllerEnabled;
				}
				var pm = Player.GetComponent<PlayerMovement>();
				if (pm != null) pm.ResetVelocity();
				if (crouch != null)
				{
					crouch.IsCrouched = false;
					crouch.Disabled = false;
					crouch.isCrouching = false;
					crouch.Starter = true;
				}
				MobileFPS fps = Player.GetComponent<MobileFPS>();
				if (fps != null)
				{
					fps.InWeb = false;
					fps.ResetRotation();
					fps.isAllowedToMove = true;
					fps.IsCrouched = false;
					fps.AbleToMove = true;
					fps.CamK = true;
				}
			}
			if (ScreenEffects != null && ScreenEffects.BloodScreenHit != null)
				ScreenEffects.BloodScreenHit.gameObject.SetActive(false);
			FindFirstObjectByType<PlayerStatus>(FindObjectsInactive.Include)?.ClearDeathVisuals();
			Granny2Enhanced.UI.GameHUDController.Instance?.SetMainHudVisible(false);
			Granny2Enhanced.UI.GameHUDController.Instance?.SetBlackStartAlpha(1f);
			Granny2Enhanced.UI.GameHUDController.Instance?.SetPlayerHitVisible(false);
			Granny2Enhanced.UI.GameHUDController.Instance?.SetBitenVisible(false);
			if (PlayerBedAnim != null && PlayerBedAnim.transform.parent != null)
				PlayerBedAnim.transform.parent.gameObject.SetActive(true);
		}
		// Wake-up: the day title, the bed animation and fade-in, then control and the enemies.
		private void WakeUp(Image dayText)
		{
			_activeDayBanner = 0;
			BeganDay = false;
			_blackFadeAlpha = 0f;
			_blackFadeTarget = 0f;
			if (Granny2Enhanced.UI.GameHUDController.Instance != null)
			{
				Granny2Enhanced.UI.GameHUDController.Instance.ShowDayBanner(0, 0f);
				Granny2Enhanced.UI.GameHUDController.Instance.SetBlackStartAlpha(0f);
				Granny2Enhanced.UI.GameHUDController.Instance.SetMainHudVisible(true);
			}
			if (OutSource != null) OutSource.gameObject.SetActive(true);
			if (dayText != null) dayText.gameObject.SetActive(false);
			if (PlayerBedAnim != null && PlayerBedAnim.transform.parent != null)
				PlayerBedAnim.transform.parent.gameObject.SetActive(false);
			if (BedNoise != null) BedNoise.SetActive(false);
			if (Player != null)
			{
				Player.SetActive(true);
				CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
				if (crouch != null) crouch.ResetToStanding();
			}
			FindFirstObjectByType<PlayerStatus>(FindObjectsInactive.Include)?.ResetDeathState();
			if (UIElements != null) UIElements.SetActive(true);
			if (PauseManager != null) PauseManager.SetActive(true);
		}
		private void SpawnEnemies()
		{
			DisableCaught();
			if (PlayerPrefs.GetInt("Granny", 1) == 1) EC.SpawnGranny();
			if (PlayerPrefs.GetInt("Grandpa", 1) == 1) EC.SpawnGrandpa();
			if (PlayerPrefs.GetInt("GrandpaWP") == 1) EC.ShotgunGrandpa.SetActive(true);
			Time.timeScale = 1f;
			EC.SlendrinaSpawn();
		}
		private IEnumerator InBed(Image dayText, string bedAnim, float wakeAfter)
		{
			int dayIndex = Mathf.Clamp(Mathf.RoundToInt(CurrentDay), 1, 5);
			_activeDayBanner = dayIndex;
			_blackFadeAlpha = 1f;
			_blackFadeTarget = 1f;
			if (AudioHold != null && DayTextPopup != null) AudioHold.PlayOneShot(DayTextPopup);
			if (dayText != null) dayText.gameObject.SetActive(true);
			BeganDay = true;
			yield return new WaitForSeconds(2f);
			BeganDay = false;
			if (BedNoise != null) BedNoise.SetActive(true);
			if (IGSource != null) IGSource.gameObject.SetActive(true);
			if (PlayerBedAnim != null) PlayerBedAnim.GetComponent<Animation>().CrossFade(bedAnim);
			SetBlackScreenTarget(0f, 2.5f);
			yield return new WaitForSeconds(wakeAfter);
		}
		public IEnumerator StartDays()
		{
			yield return new WaitForSeconds(2f);
#if !UNITY_ANDROID
			Cursor.visible = false;
#endif
			if (CurrentDay == 0f) CurrentDay = 1f;
			if (CurrentDay == 1f)
			{
				yield return new WaitForSeconds(3f);
				if (NMStuff2 != null) NMStuff2.SetActive(false);
				yield return InBed(Text_Day1, "PlayerInBed", 11.2f);
				WakeUp(Text_Day1);
				DisableCaught();
				// Extreme and Impossible always have both Granny and Grandpa.
				int diff = PlayerPrefs.GetInt("Diff");
				if (diff == 3 || diff == 4)
				{
					PlayerPrefs.SetInt("Granny", 1);
					PlayerPrefs.SetInt("Grandpa", 1);
					EC.SpawnGrandpa();
					EC.SpawnGranny();
				}
				else
				{
					if (PlayerPrefs.GetInt("Granny", 1) == 1) { EC.SpawnGranny(); PlayerPrefs.SetInt("Granny", 1); }
					if (PlayerPrefs.GetInt("Grandpa", 1) == 1) { EC.SpawnGrandpa(); PlayerPrefs.SetInt("Grandpa", 1); }
				}
				if (PlayerPrefs.GetInt("GrandpaWP") == 1) EC.ShotgunGrandpa.SetActive(true);
				Time.timeScale = 1f;
				EC.SlendrinaSpawn();
				yield break;
			}
			ResetForNewDay();
			yield return new WaitForSeconds(3f);
			if (CurrentDay == 2f)
			{
				yield return InBed(Text_Day2, "PlayerInBed2", 11.3f);
				WakeUp(Text_Day2);
				if (Texts != null) Texts.SetActive(true);
				// Day 2 reminds the player of the goal.
				if (RayPick != null)
					RayPick.TimedTextInitiate("I have to leave this house");
				SpawnEnemies();
			}
			else if (CurrentDay == 3f)
			{
				yield return InBed(Text_Day3, "PlayerInBed2", 11.3f);
				WakeUp(Text_Day3);
				if (Texts != null) Texts.SetActive(true);
				SpawnEnemies();
			}
			else if (CurrentDay == 4f)
			{
				if (BedBlood != null) BedBlood.SetActive(true);
				if (Day4Blood != null) Day4Blood.SetActive(true);
				Granny2Enhanced.UI.GameHUDController.Instance?.SetDay4BloodVisible(true);
				yield return InBed(Text_Day4, "PlayerInBed3", 11f);
				WakeUp(Text_Day4);
				if (Texts != null) Texts.SetActive(true);
				SpawnEnemies();
			}
			else if (CurrentDay == 5f || CurrentDay == 6f)
			{
				_activeDayBanner = ExtraDay ? 0 : 5;
				_blackFadeAlpha = 1f;
				_blackFadeTarget = 1f;
				if (AudioHold != null && DayTextPopup != null) AudioHold.PlayOneShot(DayTextPopup);
				if (!ExtraDay && Text_Day5Final != null) Text_Day5Final.gameObject.SetActive(true);
				BeganDay = true;
				yield return new WaitForSeconds(2f);
				BeganDay = false;
				if (BedNoise != null) BedNoise.SetActive(true);
				if (PlayerBedAnim != null) PlayerBedAnim.GetComponent<Animation>().CrossFade("PlayerInBed3");
				SetBlackScreenTarget(0f, 2.5f);
				yield return new WaitForSeconds(11f);
				WakeUp(Text_Day5Final);
				if (Texts != null) Texts.SetActive(true);
				SpawnEnemies();
			}
		}
		public void DoorsClose()
		{
			if (AnimatedOnes != null) foreach (Animated a in AnimatedOnes) if (a != null && !a.Closed && !a.Locked) a.CloseAction();
			if (Doors != null) foreach (DoorLogic d in Doors) if (d != null && !d.Closed && !d.Locked) d.CloseAction();
		}
		public void NoiseObjectsKilled()
		{
			foreach (string tag in new[] { "noiseobject", "noiseobject_grandpa", "BearTrapActivated" })
				foreach (GameObject go in GameObject.FindGameObjectsWithTag(tag)) Destroy(go);
		}
		public void KillRagdolls()
		{
			foreach (var r in FindObjectsByType<RagdollPL>(FindObjectsSortMode.None))
				if (r != null) Destroy(r.RagdollParent != null ? r.RagdollParent : r.gameObject);
			if (PlayerPrefs.GetInt("GrandpaWP") == 1)
				foreach (GameObject gun in GameObject.FindGameObjectsWithTag("shotgun")) Destroy(gun);
			GameObject granny = GameObject.Find("GrannyRagdoll(Clone)");
			if (granny != null) Destroy(granny);
			GameObject grandpa = GameObject.Find("GranpaRagdoll(Clone)");
			if (grandpa != null) Destroy(grandpa);
		}
		public void DisableCaught()
		{
			if (EC != null && EC.Granny != null)
			{
				var ag = EC.Granny.GetComponent<AI_Granny>();
				if (ag != null) ag.CaughtPlayer = false;
			}
			if (EC != null && EC.Grandpa != null)
			{
				var ap = EC.Grandpa.GetComponent<AI_Grandpa>();
				if (ap != null) ap.CaughtPlayer = false;
			}
		}
		private void CamFOVReset()
		{
			var cam = CamN != null ? CamN.GetComponent<Camera>() : null;
			if (cam != null) cam.fieldOfView = GameSettingsKeys.GetFovDegrees();
		}
}
