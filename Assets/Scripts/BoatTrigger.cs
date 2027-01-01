using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BoatTrigger : MonoBehaviour
{
	public GameObject StartB;
	public bool PlayerClose;
	public PickRay Ray;
	public AudioClip AttemptBoat;
	public Escapes Es;
	public EscapeRouteChecks ERC;
	public GameObject BoatKeyHand;
	public MobileFPS FPS;
	public PlayerStatus PS;
	public RayRemoveTraps RayBears;

		public bool IsStartVisible { get; private set; }
		private bool startRequested;
		public void RequestStart() { startRequested = true; }
		private void Start()
		{
		}
		private bool ConsumeStartRequest()
		{
			if (startRequested) { startRequested = false; return true; }
			if (Granny2Enhanced.Input.InputAssetManager.Instance.PrimaryInteractPressed) return true;
			return false;
		}
		private void Update()
		{
			if ((PS != null && PS.Killed) || (FPS != null && !FPS.isAllowedToMove)) PlayerClose = false;
			IsStartVisible = PlayerClose;
			if (!PlayerClose) { if (StartB != null) StartB.SetActive(false); return; }
			if (StartB != null) StartB.SetActive(true);
			if (!ConsumeStartRequest()) return;
			if (BoatKeyHand == null || !BoatKeyHand.activeSelf) { Ray?.TimedTextInitiate("I need a boat key"); return; }
			if (ERC == null || !ERC.BoatAvailable)
			{
				if (Ray != null)
				{
					var src = Ray.GetComponent<AudioSource>();
					if (src != null && AttemptBoat != null) src.PlayOneShot(AttemptBoat);
					Ray.TimedTextInitiate("I can not start the boat yet");
				}
				return;
			}
			Es?.EscapeBoat();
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
