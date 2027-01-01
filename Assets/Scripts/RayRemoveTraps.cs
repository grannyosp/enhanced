using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class RayRemoveTraps : MonoBehaviour
{
	public float RaycastDis;
	public GameObject TrapRemoval;
	public AudioClip KillTrap;
	public AudioClip KillTrapNM;
	public bool Trapped;
	public float ValueClock;
	public float SpeedRev;
	public Image FillBar;
	public ScreenEffects ScreenEffects;
	public GameObject Player;
	public PlayerStatus PlayerStatus;
	public LayerMask LS;
	public KeyCode KeyInteract;
	public bool LadderHit;
	public float ValueShovel;
	public float SpeedShovelDig;
	public Image FillBarShovel;
	public GameObject ShovelH;
	public PickRay RayP;
	public GameObject InteractShovelDigOver;

		public RayRemoveTraps() { RaycastDis = 5; SpeedRev = .2f; SpeedShovelDig = .2f; }
		private bool holdTrapRemoval;
		private bool holdShovelDig;
		public bool IsTrapRemovalVisible { get; private set; }
		public bool IsShovelDigVisible { get; private set; }
		public void SetTrapRemovalHeld(bool held) { holdTrapRemoval = held; }
		public void SetShovelDigHeld(bool held) { holdShovelDig = held; }
		private void Start()
		{
		}
		// Holding the interact button frees the player from a bear trap or digs away dirt with the shovel;
		// LadderHit tells the ladder that the player is looking at it.
		private void Update()
		{
			IsTrapRemovalVisible = false;
			IsShovelDigVisible = false;
			if (FillBar != null) FillBar.fillAmount = ValueClock;
			if (FillBarShovel != null) FillBarShovel.fillAmount = ValueShovel;
			bool secondaryHeld = holdTrapRemoval || Granny2Enhanced.Input.InputAssetManager.Instance.SecondaryInteractHeld;
			bool digHeld = holdShovelDig || Granny2Enhanced.Input.InputAssetManager.Instance.SecondaryInteractHeld;
			RaycastHit hit;
			FallingHolder falling = Player.GetComponent<FallingHolder>();
			if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, RaycastDis, LS) && !Paused.IsPaused
				&& !falling.isFalling && !PlayerStatus.IsJumpscared)
			{
				GameObject target = hit.collider.gameObject;
				if (target.tag == "BearTrapActivated")
				{
					BearTrapLogic trap = hit.collider.GetComponent<BearTrapLogic>();
					if (trap.TrappedPlayer && !trap.ItemCaughtIt && Trapped)
					{
						IsTrapRemovalVisible = true;
						if (TrapRemoval != null) TrapRemoval.SetActive(true);
						LadderHit = false;
						if (!secondaryHeld) { ValueClock = 0; return; }
						ValueClock += Time.deltaTime * SpeedRev;
						if (ValueClock < 1) return;
						AudioSource.PlayClipAtPoint(PlayerPrefs.GetInt("Textures") == 1 ? KillTrapNM : KillTrap, hit.collider.transform.position);
						Trapped = false;
						Destroy(hit.collider.gameObject);
						ScreenEffects.Hurt = false;
						Player.GetComponent<MobileFPS>().AbleToMove = true;
						return;
					}
				}
				if (target.name == "DirtRemovable")
				{
					IsShovelDigVisible = true;
					if (InteractShovelDigOver != null) InteractShovelDigOver.SetActive(true);
					LadderHit = false;
					if (!digHeld) { ValueShovel = 0; return; }
					if (!ShovelH.activeSelf)
					{
						ValueShovel = 0;
						RayP.StopSetOfTexts();
						RayP.TimedTextInitiate("I need a shovel");
						return;
					}
					ValueShovel += Time.deltaTime * SpeedShovelDig;
					if (ValueShovel < 1) return;
					target.name = "DirtRemovableUsed";
					hit.collider.GetComponent<Dirt>().StartDig();
					return;
				}
				if (target.name == "LadderObject") { LadderHit = true; return; }
			}
			ValueClock = 0;
			holdTrapRemoval = false;
			if (TrapRemoval != null) TrapRemoval.SetActive(false);
			LadderHit = false;
			ValueShovel = 0;
			holdShovelDig = false;
			if (InteractShovelDigOver != null) InteractShovelDigOver.SetActive(false);
		}
}
