using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class TankHandler : MonoBehaviour
{
	public bool Boat;
	public bool Helicopter;
	public bool FilledUp;
	public float AmountIn;
	public float SpeedFill;
	public bool OpenedTank;
	public float GasFill;
	public bool FillingTank;
	[Header("Action")]
	public Animation TankLockAnimated;
	public AudioSource FillingGasSound;
	public GameObject UIForTask;
	public Image FillMeter;
	public EscapeRouteChecks ERC;

		public TankHandler() { SpeedFill = 0.1f; GasFill = 0.03f; }
		private void Update()
		{
			if (FilledUp)
			{
				FillingTank = false;
				if (OpenedTank) { OpenedTank = false; if (TankLockAnimated != null) TankLockAnimated.Play("tanklockClose"); }
			}
			if (FillMeter != null) FillMeter.fillAmount = AmountIn;
			if (!FillingTank) { if (FillingGasSound != null) FillingGasSound.gameObject.SetActive(false); return; }
			if (FillingGasSound != null)
			{
				FillingGasSound.gameObject.SetActive(true);
				FillingGasSound.pitch += GasFill * Time.deltaTime;
			}
			AmountIn += Time.deltaTime * SpeedFill;
			if (AmountIn < 1f) return;
			if (Boat && ERC != null) ERC.TankBoatFilled = true;
			if (Helicopter && ERC != null) ERC.TankHeliFilled = true;
			FilledUp = true;
		}
}
