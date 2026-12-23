using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/TankHandler.c (Granny 2 Enhanced, IL2CPP x64).
public partial class TankHandler
{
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
