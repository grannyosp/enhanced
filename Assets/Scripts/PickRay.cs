using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class PickRay : MonoBehaviour
{
	[Header("General")]
	public GameObject Button;
	public GameObject Ring;
	public GameObject Drop1;
	public GameObject Player;
	[Header("Raycasting & Drop")]
	public float RaycastDis;
	public float RaycastCheckItemDis;
	public bool CanDropDis;
	public float DropForceItem;
	public Transform DropP;
	[Header("Systems")]
	public PlayerStatus PlayerStatus;
	public WindowJumping WJ;
	public Escapes Escapes;
	[Header("Taser")]
	public GameObject ShootT;
	public Transform PosShootTaser;
	public GameObject TaserLoadH;
	public GameObject TaserShot;
	public AudioClip ShootSoundTaser;
	public float ShootSpeed;
	public bool IsCharged;
	[Header("Grenade")]
	public GameObject ThrowG;
	public GameObject LethalGrenade;
	public Transform PosThrowGrenade;
	public float SpeedForceThrowGrenade;
	[Header("Shotgun/s")]
	public GameObject ShootB2;
	public float ImpactS2;
	public GameObject MuzzleFront;
	public float Gun2RayDistance;
	public Transform RayShoot2;
	public float AmmoAmount;
	public Transform ShotgunHandMain;
	public Transform ShotgunHandPipes;
	public Vector3 ShotgunHandMain_ZeroPos;
	public Vector3 ShotgunHandMain_ZeroRot;
	public AudioClip EmptyGun;
	public Animation ShootHead;
	public GameObject BloodEffect;
	public GameObject ExplosionGas;
	public bool IsPOWER;
	public GameObject MoreAmmo;
	[Header("Fuel")]
	public GameObject FuelTankButton_Boat;
	public GameObject FuelTankButton_Heli;
	[Header("UI Others")]
	public TMP_Text Space;
	public TMP_Text Shoot1;
	public TMP_Text Shoot2;
	public TMP_Text Throw;
	public Image Crosshair;
	public Image EButton_Door;
	public Image EButton_Pick;
	public GameObject AmmoCounterUI;
	public GameObject AmmoUI1;
	public GameObject AmmoUI2;
	[Header("Objects Prefabs & Others")]
	public GameObject ShotgunPickHand;
	public GameObject H_DSH;
	public GameObject H_GAS;
	public GameObject H_TASER;
	public GameObject H_GRE;
	public GameObject H_PP1;
	public GameObject H_PP2;
	public GameObject H_PP3;
	public GameObject H_SEC;
	public GameObject H_DOORLOCK;
	public GameObject ShotgunDrop;
	public GameObject TaserDrop;
	public GameObject TaserDropFull;
	public GameObject ImpactLord;
	[Header("Text Items")]
	public GameObject T_HighlightItem;
	public GameObject T_NeedShit;
	[Header("Sound effects")]
	public AudioClip PickUp;
	public AudioClip Screwy;
	public AudioClip OpenedKey;
	public AudioClip UnlockDoor;
	public AudioClip DoorUnlockSecurity;
	public AudioClip ShootTaser;
	public AudioClip ImpactSound;
	[Header("Other Important Components")]
	public bool buttonClicked;
	public bool buttonClicked2;
	public EnemyController EnemyControl;
	public Ladder_Trigger LadderStuff;
	public EscapeRouteChecks ERC;
	public Picture_Checking PC;
	public Inventory Inventory;
	public LayerMask GunLayers;
	public LayerMask DropDistanceCheckLayers;
	public GameObject Noisy1;
	public GameObject Noisy2;
	public LayerMask LayersIncluded;
	public GameObject ManualUI;
	public TankHandler BoatTank;
	public TankHandler HeliTank;
	[Header("KeyCodes")]
	public KeyCode MainInteract;
	public KeyCode DropKey;
	public KeyCode ShootKey;

		public PickRay() { RaycastDis = 5f; RaycastCheckItemDis = 1f; CanDropDis = true; DropForceItem = 5f; ImpactS2 = 25f; Gun2RayDistance = 25f; AmmoAmount = 1f; }
		public bool IsHoveringItem { get; private set; }
		public bool IsDropVisible { get; private set; }
		public bool IsShotgunVisible { get; private set; }
		public bool IsTaserVisible { get; private set; }
		public bool IsGrenadeVisible { get; private set; }
		public bool IsManualVisible { get; private set; }
		public bool IsFuelBoatVisible { get; private set; }
		public bool IsFuelHeliVisible { get; private set; }
		public bool IsItemHighlightVisible { get; private set; }
		public string ItemHighlightText { get; private set; } = "";
		public bool IsNeedHintVisible { get; private set; }
		public string NeedHintText { get; private set; } = "";
		private Coroutine _needHintRoutine;
		private bool shootRequested;
		private bool refuelHeld;
		public void RequestInteract() { buttonClicked = true; }
		public void RequestDrop() { buttonClicked2 = true; }
		public void RequestWeapon() { shootRequested = true; }
		public void SetRefuelHeld(bool held) { refuelHeld = held; }
		private static void SafeSetActive(GameObject go, bool active)
		{
			if (go != null) go.SetActive(active);
		}
		private void SetHighlight(bool visible, string text = null)
		{
			IsItemHighlightVisible = visible;
			if (text != null) ItemHighlightText = text;
			if (T_HighlightItem != null)
			{
				if (!visible) T_HighlightItem.SetActive(false);
				else
				{
					T_HighlightItem.SetActive(false);
					T_HighlightItem.SetActive(true);
					var tmp = T_HighlightItem.GetComponent<TMP_Text>();
					if (tmp != null && text != null) tmp.text = text;
				}
			}
		}
		private void SetRing(bool visible)
		{
			IsHoveringItem = visible;
			SafeSetActive(Ring, visible);
		}
		private void SetDropVisible(bool visible)
		{
			IsDropVisible = visible;
			SafeSetActive(Drop1, visible);
		}
		private void ShowNeedHint(string text)
		{
			StopSetOfTexts();
			IsNeedHintVisible = true;
			NeedHintText = text ?? "";
			if (T_NeedShit != null)
			{
				T_NeedShit.SetActive(true);
				T_NeedShit.GetComponent<TextManager>()?.Add();
				var tmp = T_NeedShit.GetComponent<TMP_Text>();
				if (tmp != null) tmp.text = text;
			}
			_needHintRoutine = StartCoroutine(HideNeedHintAfterDelay(3.5f));
		}
		private IEnumerator HideNeedHintAfterDelay(float seconds)
		{
			yield return new WaitForSeconds(seconds);
			IsNeedHintVisible = false;
			_needHintRoutine = null;
		}
		private void Start()
		{
		}
		private bool ConsumeShootRequest()
		{
			if (shootRequested) { shootRequested = false; return true; }
			return Granny2Enhanced.Input.InputAssetManager.Instance.WeaponPressed;
		}
		private bool Blocked(FallingHolder falling)
		{
			bool fall = falling != null && (falling.isFalling || falling.isLanding);
			bool climb = LadderStuff != null && LadderStuff.Climbing;
			bool jump = WJ != null && WJ.IsJumping;
			return fall || climb || jump;
		}
		private void Update()
		{
			FallingHolder falling = Player != null ? Player.GetComponent<FallingHolder>() : null;
			// Shells in the shotgun.
			SafeSetActive(AmmoUI1, AmmoAmount >= 1);
			SafeSetActive(AmmoUI2, AmmoAmount >= 2);
			UpdateTaser(falling);
			UpdateGrenade(falling);
			UpdateShotgun(falling);
			if (Paused.IsPaused) { shootRequested = false; return; }
			var input = Granny2Enhanced.Input.InputAssetManager.Instance;
			bool jumpscared = PlayerStatus != null && PlayerStatus.IsJumpscared;
			if (input.PrimaryInteractPressed && !Blocked(falling) && !jumpscared)
				buttonClicked = true;
			bool notFalling = falling == null || (!falling.isLanding && !falling.isFalling);
			bool notClimbing = LadderStuff == null || !LadderStuff.Climbing;
			bool notJumping = WJ == null || !WJ.IsJumping;
			if (input.DropPressed && notFalling && notClimbing && notJumping && !jumpscared && CanDropDis)
				buttonClicked2 = true;
			// Key hints are hidden while landing.
			bool hints = falling == null || !falling.isLanding;
			if (Space != null) Space.enabled = hints;
			if (Shoot1 != null) Shoot1.enabled = hints;
			if (Shoot2 != null) Shoot2.enabled = hints;
			if (Throw != null) Throw.enabled = hints;
			if (AmmoUI1 != null) { var img = AmmoUI1.GetComponent<Image>(); if (img != null) img.enabled = hints; }
			if (AmmoUI2 != null) { var img = AmmoUI2.GetComponent<Image>(); if (img != null) img.enabled = hints; }
			if (Crosshair != null)
			{
				bool eDoor = EButton_Door != null && EButton_Door.gameObject.activeSelf;
				bool ePick = EButton_Pick != null && EButton_Pick.gameObject.activeSelf;
				Crosshair.enabled = !eDoor && !ePick;
			}
			if (buttonClicked2 && !jumpscared && notClimbing) CheckItemDropping();
			// Too close to a wall to drop or throw anything.
			Vector3 forward = transform.TransformDirection(Vector3.forward);
			UnityEngine.Debug.DrawRay(transform.position, forward * RaycastCheckItemDis, Color.green);
			CanDropDis = !Physics.Raycast(transform.position, forward, RaycastCheckItemDis, GunLayers);
			UnityEngine.Debug.DrawRay(transform.position, forward * RaycastDis, Color.red);
			RaycastHit hit;
			if (!Physics.Raycast(transform.position, forward, out hit, RaycastDis, LayersIncluded) || Blocked(falling) || jumpscared)
			{
				NothingInSight();
				return;
			}
			Interact(hit);
		}
		private void NothingInSight()
		{
			SetHighlight(false);
			buttonClicked = false;
			SetRing(false);
			IsFuelBoatVisible = false;
			IsFuelHeliVisible = false;
			SafeSetActive(FuelTankButton_Boat, false);
			SafeSetActive(FuelTankButton_Heli, false);
			if (BoatTank != null) BoatTank.FillingTank = false;
			if (HeliTank != null) HeliTank.FillingTank = false;
		}
		private void Launch(GameObject prefab, Transform from, float force)
		{
			GameObject shot = Instantiate(prefab, from.position, from.rotation);
			shot.GetComponent<Rigidbody>().AddForce(shot.transform.forward * force, ForceMode.Impulse);
		}
		// The stun gun fires one dart per cartridge.
		private void UpdateTaser(FallingHolder falling)
		{
			if (H_TASER == null || !H_TASER.activeSelf || Paused.IsPaused || !IsCharged)
			{
				IsTaserVisible = false;
				SafeSetActive(ShootT, false);
				return;
			}
			if (ConsumeShootRequest() && !Blocked(falling) && CanDropDis)
			{
				IsCharged = false;
				SafeSetActive(TaserLoadH, false);
				var src = GetComponent<AudioSource>();
				if (src != null && ShootTaser != null) src.PlayOneShot(ShootTaser);
				Launch(TaserShot, PosShootTaser, ShootSpeed);
			}
			IsTaserVisible = true;
			SafeSetActive(ShootT, true);
		}
		private void UpdateGrenade(FallingHolder falling)
		{
			if (H_GRE == null || !H_GRE.activeSelf || Paused.IsPaused)
			{
				IsGrenadeVisible = false;
				SafeSetActive(ThrowG, false);
				return;
			}
			if (ConsumeShootRequest() && !Blocked(falling) && CanDropDis)
			{
				H_GRE.SetActive(false);
				buttonClicked2 = false;
				SetDropVisible(false);
				Launch(LethalGrenade, PosThrowGrenade, SpeedForceThrowGrenade);
			}
			IsGrenadeVisible = true;
			SafeSetActive(ThrowG, true);
		}
		private void UpdateShotgun(FallingHolder falling)
		{
			if (ShotgunPickHand == null || !ShotgunPickHand.activeSelf || Paused.IsPaused)
			{
				IsShotgunVisible = false;
				SafeSetActive(AmmoCounterUI, false);
				SafeSetActive(ShootB2, false);
				return;
			}
			SafeSetActive(AmmoCounterUI, true);
			if (AmmoAmount <= 0)
			{
				IsShotgunVisible = false;
				SafeSetActive(ShootB2, false);
				if (ConsumeShootRequest())
				{
					var src = GetComponent<AudioSource>();
					if (src != null && EmptyGun != null) src.PlayOneShot(EmptyGun);
				}
				return;
			}
			if (ConsumeShootRequest() && !Blocked(falling))
			{
				Animation gun = H_DSH != null ? H_DSH.GetComponent<Animation>() : null;
				if ((AmmoAmount == 1 || AmmoAmount == 2) && gun != null && !gun.isPlaying)
				{
					string clip = AmmoAmount == 1 ? "ShootShootyEmpty" : "ShootShooty";
					AmmoAmount -= 1f;
					gun.Stop();
					gun.Play(clip);
					ShootGun2();
				}
			}
			IsShotgunVisible = true;
			SafeSetActive(ShootB2, true);
		}
		private void Highlight(string text)
		{
			SetHighlight(true, text);
			SetRing(true);
		}
		private bool Clicked()
		{
			if (!buttonClicked) return false;
			buttonClicked = false;
			return true;
		}
		private void Say(string text)
		{
			ShowNeedHint(text);
		}
		private void PickedUp(GameObject held)
		{
			SafeSetActive(held, true);
			SetDropVisible(true);
			SetRing(false);
			var src = GetComponent<AudioSource>();
			if (src != null && PickUp != null) src.PlayOneShot(PickUp);
		}
		private void Interact(RaycastHit hit)
		{
			GameObject target = hit.collider.gameObject;
			string name = target.name;
			RegPuzzle puzzle = hit.collider.GetComponent<RegPuzzle>();
			if (puzzle && puzzle.enabled)
			{
				AudioSource sound = hit.collider.GetComponent<AudioSource>();
				if (sound == null || !sound.isPlaying)
				{
					SetHighlight(false);
					SetRing(true);
					if (Clicked()) puzzle.Interacted();
					return;
				}
			}
			ItemSeedData seed = hit.collider.GetComponent<ItemSeedData>();
			if (seed && seed.itemName == "HeliManual")
			{
				Highlight("Helicopter manual");
				if (!Clicked()) return;
				SetHighlight(false);
				Destroy(target);
				IsManualVisible = true;
				SafeSetActive(ManualUI, true);
				ERC.TookManual = true;
				Say("You can now control a helicopter");
				return;
			}
			if (seed && seed.itemName == "TaserArrow")
			{
				Highlight("Stun gun cartridge");
				if (!Clicked()) return;
				if (!H_TASER.activeSelf) { Say("I need a stun gun"); return; }
				if (IsCharged) { Say("It's already loaded"); return; }
				SafeSetActive(TaserLoadH, true);
				GetComponent<AudioSource>().PlayOneShot(PickUp);
				IsCharged = true;
				Destroy(target);
				return;
			}
			if (seed && seed.itemName == "Taser")
			{
				Highlight("Stun gun");
				if (!Clicked()) return;
				CheckItemDropping();
				Destroy(target);
				SetHighlight(false);
				PickedUp(H_TASER);
				return;
			}
			// Regular items come from the inventory definitions.
			if (seed)
			{
				SetHighlight(false);
				ItemDefs def = Inventory.GetItemDefByName(seed.itemName);
				if (def == null) return;
				SetHighlight(true, def.textHighlighted);
				SetRing(true);
				if (!Clicked()) return;
				CheckItemDropping();
				Inventory.PickupItem(seed.itemName);
				Destroy(target);
				SetHighlight(false);
				SetDropVisible(true);
				SetRing(false);
				return;
			}
			if (name == "ShotgunParentG" || target.tag == "shotgun")
			{
				Highlight("Double barrel shotgun");
				if (!Clicked()) return;
				PickShooty();
				CheckItemDropping();
				// Taking it from Grandpa (or his bedside) leaves him unarmed.
				if (name == "ShotgunParentG" || name == "ShotgunBed") target.SetActive(false);
				else Destroy(target);
				EnemyControl.ShotgunGrandpa.SetActive(false);
				SetHighlight(false);
				ShotgunPickHand.SetActive(true);
				SetDropVisible(true);
				SetRing(false);
				return;
			}
			if (target.tag == "ammo")
			{
				Highlight("Shotgun ammo");
				if (!Clicked()) return;
				if (!ShotgunPickHand.activeSelf) { Say("I need a shotgun"); return; }
				Animation gun = H_DSH.GetComponent<Animation>();
				if (AmmoAmount == 0 && !gun.isPlaying) { Load(gun, "Load_0", target); return; }
				if (AmmoAmount == 1 && !gun.isPlaying) { Load(gun, "Reload", target); return; }
				if (AmmoAmount == 2) Say("It's already loaded");
				return;
			}
			// Refuelling: hold the interact key with the gas can at the boat or helicopter tank.
			if (name == "BoatTanklockParent" && !BoatTank.FilledUp)
			{
				SetHighlight(false);
				if (!BoatTank.OpenedTank)
				{
					BoatTank.TankLockAnimated.Play("tanklockOpen");
					BoatTank.OpenedTank = true;
				}
				Refuel(BoatTank);
				return;
			}
			if (name == "FuelCollider-Helicopter" && !HeliTank.FilledUp)
			{
				SetHighlight(false);
				Refuel(HeliTank);
				return;
			}
			if (name == "DoorHouseSecurity")
			{
				DoorLogic door = hit.collider.GetComponent<DoorLogic>();
				if (!hit.collider.GetComponent<Animation>().isPlaying && door.Locked && door.Closed)
				{
					SetHighlight(false);
					SetRing(true);
					if (!Clicked()) return;
					if (!H_SEC.activeSelf) { Say("I need a security key"); door.OpeningClosingAttempts(); return; }
					StopSetOfTexts();
					SetRing(false);
					door.Locked = false;
					hit.collider.GetComponent<AudioSource>().PlayOneShot(DoorUnlockSecurity);
					door.OpeningClosingAttempts();
					target.name = "DoorHouse";
					return;
				}
			}
			if (name == "PicturePlacingLogic")
			{
				SetHighlight(false);
				SetRing(true);
				if (!Clicked()) return;
				// The painting pieces go back one at a time.
				GameObject piece = H_PP1.activeSelf ? PC.P1 : H_PP2.activeSelf ? PC.P2 : H_PP3.activeSelf ? PC.P3 : null;
				if (piece == null) { Say("There are missing painting pieces"); return; }
				(H_PP1.activeSelf ? H_PP1 : H_PP2.activeSelf ? H_PP2 : H_PP3).SetActive(false);
				SetDropVisible(false);
				piece.SetActive(true);
				StopSetOfTexts();
				return;
			}
			if (name == "CollisionDoorHandleLeave")
			{
				AudioSource handle = hit.collider.GetComponent<AudioSource>();
				if (!handle.isPlaying)
				{
					SetHighlight(false);
					SetRing(true);
					if (!Clicked()) return;
					if (!ERC.DoorAvailable) { Say("I can't escape yet"); handle.Play(); return; }
					SetDropVisible(false);
					StopSetOfTexts();
					SetRing(false);
					GetComponent<AudioSource>().PlayOneShot(UnlockDoor);
					Escapes.EscapeDoor();
					return;
				}
			}
			// A door lock can be put on a closed, unlocked door.
			DoorLock_Obstacle obstacle = hit.collider.GetComponent<DoorLock_Obstacle>();
			if (!obstacle) obstacle = hit.collider.GetComponentInParent<DoorLock_Obstacle>();
			if (obstacle && obstacle.Door && !obstacle.Door.AnimatedObject.isPlaying && obstacle.Door.Closed && !obstacle.Door.Locked && H_DOORLOCK.activeSelf)
			{
				SetHighlight(false);
				SetRing(true);
				if (!Clicked()) return;
				SetDropVisible(false);
				H_DOORLOCK.SetActive(false);
				obstacle.PlaceLock();
				StopSetOfTexts();
				return;
			}
			if (name == "DoorLockInPlace(Clone)" && !hit.collider.GetComponent<AudioSource>().isPlaying)
			{
				SetHighlight(false);
				SetRing(true);
				if (!Clicked()) return;
				CheckItemDropping();
				Destroy(target);
				SetHighlight(false);
				PickedUp(H_DOORLOCK);
				return;
			}
			NothingInSight();
		}
		private void Refuel(TankHandler tank)
		{
			bool isBoat = tank == BoatTank;
			if (H_GAS != null && H_GAS.activeSelf)
			{
				if (isBoat) IsFuelBoatVisible = true;
				else IsFuelHeliVisible = true;
				if (tank != null)
				{
					SafeSetActive(tank.UIForTask, true);
					tank.FillingTank = refuelHeld || Granny2Enhanced.Input.InputAssetManager.Instance.PrimaryInteractHeld;
				}
				SetRing(false);
				return;
			}
			if (isBoat) IsFuelBoatVisible = false;
			else IsFuelHeliVisible = false;
			refuelHeld = false;
			if (Clicked()) Say("I need a gasoline can");
			SetRing(true);
			if (tank != null)
			{
				SafeSetActive(tank.UIForTask, false);
				tank.FillingTank = false;
			}
		}
		private void Load(Animation gun, string clip, GameObject shells)
		{
			AmmoAmount += 1f;
			SetHighlight(false);
			gun.Stop();
			gun.Play(clip);
			Destroy(shells);
			buttonClicked = false;
		}
		// Picking up the shotgun shows its load state.
		public void PickShooty()
		{
			MoreAmmo.SetActive(true);
			Animation gun = H_DSH.GetComponent<Animation>();
			if (AmmoAmount == 0) { gun.Stop(); gun.CrossFade("PickUpShootyEmpty"); }
			else if (AmmoAmount == 1 || AmmoAmount == 2) { gun.Stop(); gun.CrossFade("PickUpShooty"); }
		}
		private void Blood(RaycastHit hit)
		{
			Instantiate(ImpactLord, hit.point, hit.transform.rotation);
			Instantiate(BloodEffect, hit.point, hit.transform.rotation);
		}
		public void ShootGun2()
		{
			Vector3 forward = RayShoot2.TransformDirection(Vector3.forward);
			ShootHead.Play("shootGun");
			Instantiate(MuzzleFront, DropP.position, DropP.transform.rotation);
			// The blast is loud.
			Instantiate(Noisy1, Player.transform.position, Player.transform.rotation);
			Instantiate(Noisy2, Player.transform.position, Player.transform.rotation);
			RaycastHit hit;
			if (!Physics.Raycast(RayShoot2.position, forward, out hit, Gun2RayDistance, GunLayers)) return;
			if (IsPOWER) Instantiate(ExplosionGas, hit.point, hit.collider.transform.rotation);
			AudioSource.PlayClipAtPoint(ImpactSound, hit.point);
			GameObject target = hit.collider.gameObject;
			string name = target.name;
			// Candlesticks get knocked over.
			if (name == "CandleStick" || name == "CandleStick2" || name == "CandleStickCellar") hit.collider.GetComponent<Rigidbody>().isKinematic = false;
			if (target.tag == "BearTrapActivated") hit.collider.GetComponent<BearTrapLogic>().ShootGun();
			if (target.tag == "bloodshootable") Instantiate(BloodEffect, hit.point, hit.transform.rotation);
			if (name == "GrandpaHitBodySofa")
			{
				// Grandpa napping.
				if (!EnemyControl.GrandpaKilled && !EnemyControl.Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer) EnemyControl.GrandpaDeathSBed();
				Blood(hit);
			}
			if (target.tag == "granpa")
			{
				if (!EnemyControl.GrandpaKilled && !EnemyControl.Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer) EnemyControl.GrandpaDeathS();
				Blood(hit);
			}
			if (target.tag == "granny")
			{
				if (!EnemyControl.GrannyKilled && !EnemyControl.Granny.GetComponent<AI_Granny>().CaughtPlayer) EnemyControl.GrannyDeathS();
				Blood(hit);
			}
			// Gas cans go up.
			ItemSeedData seed = target.GetComponent<ItemSeedData>();
			if (seed && seed.itemName == "Gas")
			{
				Instantiate(ExplosionGas, hit.collider.transform.position, hit.collider.transform.rotation);
				Destroy(target);
			}
			if (name == "ShootButtonCollider") hit.collider.GetComponent<ButtonShootableAttic>().OpenGrid();
			if (name == "PlateHit") hit.collider.GetComponent<PlateEnemy>().PlateKill();
			BabyDetectors baby = hit.collider.GetComponent<BabyDetectors>();
			if (baby && !baby.BabyAI.Killed) baby.UnaliveGun();
			NosDetectors nos = hit.collider.GetComponent<NosDetectors>();
			if (nos)
			{
				nos.Injure();
				Instantiate(BloodEffect, hit.point, hit.transform.rotation);
			}
			PissedOffMonster monster = target.GetComponent<PissedOffMonster>();
			if (monster) monster.HurtMonster();
			if (hit.collider == null) return;
			Rigidbody body = hit.collider.GetComponent<Rigidbody>();
			if (body != null) body.AddForce(forward * ImpactS2, ForceMode.Impulse);
		}
		private void HandleButtonClick() { buttonClicked = true; }
		private void HandleButtonClick1() { buttonClicked2 = true; }
		public void DeathAction()
		{
			CheckItemDropping();
			StopSetOfTexts();
			SetHighlight(false);
			SetRing(false);
			IsTaserVisible = false;
			IsGrenadeVisible = false;
			IsShotgunVisible = false;
			IsFuelBoatVisible = false;
			IsFuelHeliVisible = false;
			SafeSetActive(ShootT, false);
			SafeSetActive(ThrowG, false);
			SafeSetActive(ShootB2, false);
			SafeSetActive(FuelTankButton_Boat, false);
			SafeSetActive(FuelTankButton_Heli, false);
			if (BoatTank != null) BoatTank.FillingTank = false;
			if (HeliTank != null) HeliTank.FillingTank = false;
		}
		// The stun gun and shotgun are their own drops; everything else goes through the inventory.
		public void CheckItemDropping()
		{
			if (H_TASER != null && H_TASER.activeSelf)
			{
				H_TASER.SetActive(false);
				GameObject taserPrefab = IsCharged ? TaserDropFull : TaserDrop;
				if (taserPrefab != null && DropP != null)
				{
					GameObject taser = Instantiate(taserPrefab, DropP.position, DropP.rotation);
					var rb = taser.GetComponent<Rigidbody>();
					if (rb != null) rb.AddForce(taser.transform.forward * DropForceItem, ForceMode.Impulse);
				}
				buttonClicked2 = false;
				SetDropVisible(false);
				return;
			}
			if (ShotgunPickHand == null || !ShotgunPickHand.activeSelf)
			{
				buttonClicked2 = false;
				SetDropVisible(false);
				if (Inventory != null) Inventory.DropLogic();
				return;
			}
			ShotgunPickHand.SetActive(false);
			buttonClicked2 = false;
			SetDropVisible(false);
			if (ShotgunDrop != null && DropP != null)
			{
				GameObject dropped = Instantiate(ShotgunDrop, DropP.position, DropP.rotation);
				if (ShotgunHandMain != null)
				{
					ShotgunHandMain.localPosition = ShotgunHandMain_ZeroPos;
					ShotgunHandMain.localEulerAngles = ShotgunHandMain_ZeroRot;
				}
				if (ShotgunHandPipes != null)
				{
					Vector3 pipes = ShotgunHandPipes.localEulerAngles;
					ShotgunHandPipes.localEulerAngles = new Vector3(9.6f, pipes.y, pipes.z);
				}
				Rigidbody body = dropped.GetComponent<Rigidbody>();
				if (body != null) body.AddForce(dropped.transform.forward * DropForceItem, ForceMode.Impulse);
			}
		}
		public void FellObjectCellar() { TimedTextInitiate("Item fell out of bounds. It has been teleported in the basement"); }
		public void FellObjectSewer() { TimedTextInitiate("Item fell in the water and it is now in the sewer"); }
		public void OffHoldingItemLogic() { buttonClicked2 = false; SetDropVisible(false); }
		public void TimedTextInitiate(string t)
		{
			ShowNeedHint(t);
		}
		public void StopSetOfTexts()
		{
			if (_needHintRoutine != null) { StopCoroutine(_needHintRoutine); _needHintRoutine = null; }
			IsNeedHintVisible = false;
			if (T_NeedShit != null)
			{
				TextManager text = T_NeedShit.GetComponent<TextManager>();
				if (text != null) text.Stop();
			}
		}
		public void TurnOffItemTexts() { SetHighlight(false); }
		public void ClearEscapePrompts()
		{
			StopSetOfTexts();
			SetHighlight(false);
			SafeSetActive(T_NeedShit, false);
			SetRing(false);
			SetDropVisible(false);
			buttonClicked = false;
			buttonClicked2 = false;
		}
}
