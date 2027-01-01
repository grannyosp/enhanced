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

public class Escapes : MonoBehaviour
{
	public GameObject MobileFPS;
	public PickRay Ray;
	public Image Black;
	public GameObject SpaceT;
	public GameObject HandHold;
	public GameObject UIElem;
	public GameObject Texts;
	public BGManager BG;
	public Transform GameOverTurnOff;
	public GameObject GrannyS;
	public GameObject GrandpaS;
	public GameObject TheEndT;
	public ScreenEffects ScreenEffects;
	public EnemyController EC;
	public GameObject Granny;
	public GameObject Grandpa;
	public Paused PauseLogic;
	public GameObject BloodScreens;
	public GameObject ManualUI;
	public GameObject UINew;
	public GameObject TimerUISwitch;
	public PlayerStatus PS;
	public bool DiedOnce;
	public bool UsedWPOnce;
	public bool SeenOnce;
	public bool usedMaiden;
	public EscapeRouteChecks ERC;
	[Header("Boat Stuff")]
	public Transform PosGrannyEndBoat;
	public Transform PosGrandpaEndBoat;
	public GameObject BoatAnim;
	public GameObject PlayerInBoat;
	public GameObject CamEndBoat;
	public GameObject MusicBoat;
	public GameObject DrivingBoat;
	public Animation Squid;
	[Header("Heli Stuff")]
	public Transform PosGrannyEndHeli;
	public Transform PosGrandpaEndHeli;
	public GameObject MusicHelicopter;
	public Transform PlayerHeadHeli;
	[Header("Cart Stuff")]
	public Transform PosGrannyEndCart;
	public Transform PosGrannyEndCart2;
	public Transform PosGrandpaEndCart;
	public Transform PosNosEndCart;
	public GameObject MusicCart;
	public GameObject cameraGoTowardsRoom;
	public GameObject cameraBahindGranny;
	public GameObject Nos;
	public GameObject NosElement1;
	public GameObject NosElement2;
	public GameObject NosEyesClose;
	public GameObject LaughterGrannyCart;

		private static void SetActiveSafe(GameObject obj, bool active)
		{
			if (obj != null && obj.activeSelf != active)
				obj.SetActive(active);
		}
		private void FadeBlack(float alpha, float duration)
		{
			if (Black != null) Black.CrossFadeAlpha(alpha, duration, false);
			Granny2Enhanced.UI.GameHUDController.Instance?.FadeEndingBlackAlpha(alpha, duration);
		}
		private void SetTheEndVisible(bool visible)
		{
			SetActiveSafe(TheEndT, visible);
			Granny2Enhanced.UI.GameHUDController.Instance?.SetTheEndVisible(visible);
		}
		public void ElimBody()
		{
			Destroy(GameObject.Find("Shotgun(Clone)"));
			Destroy(GameObject.Find("GrannyRagdoll(Clone)"));
			Destroy(GameObject.Find("GranpaRagdoll(Clone)"));
		}
		// Common to every escape: stop the game, music and player control.
		private void BeginEscape(bool hidePlayer)
		{
			if (Granny2Enhanced.UI.GameHUDController.Instance != null) Granny2Enhanced.UI.GameHUDController.Instance.HideForEnding();
			if (PauseLogic != null) PauseLogic.enabled = false;
			SetActiveSafe(GrannyS, false);
			SetActiveSafe(GrandpaS, false);
			if (BG != null)
			{
				BG.GrannyHunting = false;
				if (BG.HouseMusic != null) SetActiveSafe(BG.HouseMusic.gameObject, false);
				if (BG.MusicG != null && GameOverTurnOff != null) BG.MusicG.transform.parent = GameOverTurnOff;
			}
			if (MobileFPS != null)
			{
				var crouch = MobileFPS.GetComponent<CrouchHolder>();
				if (crouch != null) crouch.enabled = false;
				var falling = MobileFPS.GetComponent<FallingHolder>();
				if (falling != null) falling.enabled = false;
				MobileFPS fps = MobileFPS.GetComponent<MobileFPS>();
				if (fps != null)
				{
					fps.AbleToMove = false;
					fps.isAllowedToMove = false;
				}
			}
			if (Ray != null)
			{
				Ray.enabled = false;
				Ray.ClearEscapePrompts();
			}
			SetActiveSafe(SpaceT, false);
			SetActiveSafe(HandHold, false);
			SetActiveSafe(UIElem, false);
			SetActiveSafe(Texts, false);
		}
		private void FinishEscape()
		{
			SetActiveSafe(BloodScreens, false);
			if (PauseLogic != null && UINew != null) PauseLogic.gameObject.transform.parent = UINew.transform;
			if (PS != null) PS.TimerStopped = true;
		}
		// Achievements shared by every escape plus the escape's own (EX_/IM_ + route).
		private void Achievements(string route)
		{
			int diff = PlayerPrefs.GetInt("Diff");
			bool granny = PlayerPrefs.GetInt("Granny") == 1, grandpa = PlayerPrefs.GetInt("Grandpa") == 1;
			bool allRoutes = ERC != null && ERC.AllRoutesOpen;
			if (diff == 2)
			{
				if (granny || grandpa) PlayerPrefs.SetInt("HARD_ESC", 1);
				if (granny && grandpa) PlayerPrefs.SetInt("HARD_Both", 1);
			}
			if (diff == 3) PlayerPrefs.SetInt("EX_ESC", 1);
			if (diff == 3 && route != null) PlayerPrefs.SetInt("EX_" + route, 1);
			if (diff == 4 && route != null) PlayerPrefs.SetInt("IM_" + route, 1);
			if (diff == 3 && !DiedOnce) PlayerPrefs.SetInt("EX_NoDying", 1);
			if (diff == 4 && !DiedOnce) PlayerPrefs.SetInt("IM_NoDying", 1);
			if (diff == 4) PlayerPrefs.SetInt("IM_ESC", 1);
			if (diff == 4 && allRoutes) PlayerPrefs.SetInt("IM_AllRoutes", 1);
			if (diff == 4 && PlayerPrefs.GetInt("FlashL") == 1) PlayerPrefs.SetInt("IM_Seeds", 1);
			if (allRoutes) PlayerPrefs.SetInt("AllRoutes", 1);
			if (PlayerPrefs.GetInt("GrannyWP") == 1 && diff == 3) PlayerPrefs.SetInt("EX_Grenades", 1);
			if (diff == 3 && !UsedWPOnce) PlayerPrefs.SetInt("EX_NoKilling", 1);
			if (diff == 3 && !usedMaiden) PlayerPrefs.SetInt("EX_NoMaiden", 1);
			PlayerPrefs.Save();
		}
		// Granny/Grandpa stand at the end spot, frozen in their idle pose, for the ending camera.
		private void PlaceEnemy(GameObject enemy, Transform spot, bool granny)
		{
			if (granny) { SetActiveSafe(GrannyS, true); if (EC != null) EC.GrannyKilled = false; }
			else { SetActiveSafe(GrandpaS, true); if (EC != null) EC.GrandpaKilled = false; }
			if (enemy == null) return;
			SetActiveSafe(enemy, true);
			var agent = enemy.GetComponent<NavMeshAgent>();
			if (agent != null) agent.enabled = false;
			if (granny)
			{
				AI_Granny ai = enemy.GetComponent<AI_Granny>();
				if (ai != null)
				{
					if (ai.EnemyVision != null) ai.EnemyVision.enabled = false;
					if (ai.BC != null) ai.BC.enabled = false;
					if (ai.Anim != null && ai.Idle != null) ai.Anim.CrossFade(ai.Idle.name);
					ai.enabled = false;
				}
			}
			else
			{
				AI_Grandpa ai = enemy.GetComponent<AI_Grandpa>();
				if (ai != null)
				{
					if (ai.EnemyVision != null) ai.EnemyVision.enabled = false;
					if (ai.BC != null) ai.BC.enabled = false;
					if (ai.Anim != null && ai.Idle != null) ai.Anim.CrossFade(ai.Idle.name);
					ai.enabled = false;
				}
			}
			if (spot != null)
			{
				enemy.transform.position = spot.position;
				enemy.transform.rotation = spot.rotation;
			}
		}
		// Coin rewards by difficulty and enemies (more with Slendrina on).
		public void EscapeCoinsEarn()
		{
			float coins = PlayerPrefs.GetFloat("Coins");
			bool granny = PlayerPrefs.GetInt("Granny") == 1, grandpa = PlayerPrefs.GetInt("Grandpa") == 1;
			bool slendrina = PlayerPrefs.GetInt("SlendrinaEnemy") == 1;
			float reward, bonus;
			switch (PlayerPrefs.GetInt("Diff"))
			{
				case 0: reward = granny || grandpa ? 2f : .2f; bonus = .5f; break;
				case 1: reward = granny || grandpa ? 3.5f : .4f; bonus = .75f; break;
				case 2: reward = granny && grandpa ? 5f : granny || grandpa ? 4.5f : .7f; bonus = 1f; break;
				case 3: reward = 7f; bonus = 1.5f; break;
				case 4: reward = 10f; bonus = 2f; break;
				default: return;
			}
			PlayerPrefs.SetFloat("Coins", coins + reward);
			if (slendrina) PlayerPrefs.SetFloat("Coins", coins + reward + bonus);
		}
		public void EscapeDoor()
		{
			BeginEscape(false);
			EscapeCoinsEarn();
			if (ScreenEffects != null) ScreenEffects.NormalSee = false;
			if (PauseLogic != null) SetActiveSafe(PauseLogic.gameObject, false);
			FadeBlack(1f, .1f);
			StartCoroutine(WaitDoor());
			ElimBody();
			FinishEscape();
			Achievements("DOOR");
		}
		public void EscapeBoat()
		{
			BeginEscape(true);
			EscapeCoinsEarn();
			SetActiveSafe(MobileFPS, false);
			SetActiveSafe(PlayerInBoat, true);
			SetActiveSafe(MusicBoat, true);
			if (ScreenEffects != null) ScreenEffects.NormalSee = false;
			if (PauseLogic != null) SetActiveSafe(PauseLogic.gameObject, false);
			StartCoroutine(WaitBoat());
			SetActiveSafe(ManualUI, false);
			ElimBody();
			FinishEscape();
			Achievements("BOAT");
		}
		public void EscapeCart()
		{
			BeginEscape(true);
			EscapeCoinsEarn();
			SetActiveSafe(MobileFPS, false);
			SetActiveSafe(cameraGoTowardsRoom, true);
			SetActiveSafe(MusicCart, true);
			if (ScreenEffects != null) ScreenEffects.NormalSee = false;
			if (PauseLogic != null) SetActiveSafe(PauseLogic.gameObject, false);
			FadeBlack(0f, 1.2f);
			StartCoroutine(WaitCart());
			PlaceEnemy(Granny, PosGrannyEndCart, true);
			if (Nos != null)
			{
				AI_Nos nos = Nos.GetComponent<AI_Nos>();
				SetActiveSafe(Nos, true);
				SetActiveSafe(NosElement1, false);
				SetActiveSafe(NosElement2, false);
				SetActiveSafe(NosEyesClose, true);
				if (nos != null)
				{
					nos.StopAllCoroutines();
					if (nos.Agent != null) nos.Agent.enabled = false;
					if (nos.BC != null) nos.BC.enabled = false;
					nos.enabled = false;
				}
				if (PosNosEndCart != null)
					Nos.transform.SetPositionAndRotation(PosNosEndCart.position, PosNosEndCart.rotation);
				if (nos != null && nos.Anim != null) nos.Anim.Play("Nos_Dead");
			}
			if (PlayerPrefs.GetInt("Grandpa") == 1) PlaceEnemy(Grandpa, PosGrandpaEndCart, false);
			ElimBody();
			FinishEscape();
			SetActiveSafe(ManualUI, false);
			Achievements("CART");
		}
		// The helicopter take-off: the player is already inside.
		public void InitiateHeli()
		{
			BeginEscape(true);
			SetActiveSafe(MobileFPS, false);
			if (ScreenEffects != null) ScreenEffects.NormalSee = false;
			if (PauseLogic != null)
			{
				SetActiveSafe(PauseLogic.gameObject, false);
				if (UINew != null) PauseLogic.gameObject.transform.parent = UINew.transform;
			}
			if (PS != null) PS.TimerStopped = true;
			SetActiveSafe(ManualUI, false);
		}
		public void EscapeHelicopter()
		{
			BeginEscape(true);
			EscapeCoinsEarn();
			SetActiveSafe(MobileFPS, false);
			if (ScreenEffects != null) ScreenEffects.NormalSee = false;
			if (PauseLogic != null) SetActiveSafe(PauseLogic.gameObject, false);
			SetActiveSafe(ManualUI, false);
			PlaceEnemy(Granny, PosGrannyEndHeli, true);
			PlaceEnemy(Grandpa, PosGrandpaEndHeli, false);
			StartCoroutine(WaitHeli());
			ElimBody();
			if (PauseLogic != null && UINew != null) PauseLogic.gameObject.transform.parent = UINew.transform;
			if (PS != null) PS.TimerStopped = true;
			Achievements("HELI");
		}
		private IEnumerator WaitHeli()
		{
			yield return new WaitForSeconds(10.5f);
			FadeBlack(1f, 1f);
			yield return new WaitForSeconds(1f);
			SetTheEndVisible(true);
			yield return new WaitForSeconds(5f);
			SetTheEndVisible(false);
			yield return new WaitForSeconds(2f);
			SceneManager.LoadScene("Menu");
		}
		private IEnumerator WaitBoat()
		{
			yield return new WaitForSeconds(1f);
			SetActiveSafe(DrivingBoat, true);
			var boatAnim = BoatAnim != null ? BoatAnim.GetComponent<Animation>() : null;
			if (boatAnim != null) boatAnim.Play("BoatGo");
			PlaceEnemy(Granny, PosGrannyEndBoat, true);
			yield return new WaitForSeconds(3.5f);
			PlaceEnemy(Grandpa, PosGrandpaEndBoat, false);
			SetActiveSafe(CamEndBoat, true);
			SetActiveSafe(PlayerInBoat, false);
			bool enemies = PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Granny") == 1;
			var camBoatAnim = CamEndBoat != null ? CamEndBoat.GetComponent<Animation>() : null;
			if (camBoatAnim != null) camBoatAnim.Play(enemies ? "EndCamera" : "EndCameraPractice");
			yield return new WaitForSeconds(2.5f);
			if (Squid != null) Squid.Play("EndSpin");
			yield return new WaitForSeconds(3f);
			FadeBlack(1f, 1f);
			yield return new WaitForSeconds(1.8f);
			SetTheEndVisible(true);
			yield return new WaitForSeconds(3f);
			SetTheEndVisible(false);
			yield return new WaitForSeconds(2f);
			SceneManager.LoadScene("Menu");
		}
		private IEnumerator WaitCart()
		{
			yield return new WaitForSeconds(8.5f);
			AI_Granny granny = Granny != null ? Granny.GetComponent<AI_Granny>() : null;
			if (granny != null && granny.Anim != null) granny.Anim.CrossFade("CartInitiate");
			yield return new WaitForSeconds(.7f);
			if (granny != null && granny.Anim != null) granny.Anim.Play("CartEnding");
			SetActiveSafe(cameraGoTowardsRoom, false);
			yield return new WaitForSeconds(3.5f);
			if (granny != null)
			{
				if (granny.Anim != null && granny.Idle != null) granny.Anim.CrossFade(granny.Idle.name);
				granny.enabled = false;
			}
			if (Granny != null && PosGrannyEndCart2 != null)
			{
				Granny.transform.position = PosGrannyEndCart2.position;
				Granny.transform.rotation = PosGrannyEndCart2.rotation;
			}
			SetActiveSafe(cameraBahindGranny, true);
			yield return new WaitForSeconds(6.5f);
			FadeBlack(1f, 1f);
			yield return new WaitForSeconds(1.4f);
			SetActiveSafe(LaughterGrannyCart, true);
			yield return new WaitForSeconds(.5f);
			SetTheEndVisible(true);
			yield return new WaitForSeconds(3f);
			SetTheEndVisible(false);
			yield return new WaitForSeconds(2f);
			SceneManager.LoadScene("Menu");
		}
		private IEnumerator WaitDoor()
		{
			yield return new WaitForSeconds(5f);
			SceneManager.LoadScene("EndScene");
		}
		public void BlackFade()
		{
			FadeBlack(1f, .5f);
		}
}
