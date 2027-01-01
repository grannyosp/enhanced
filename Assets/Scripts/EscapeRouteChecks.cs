using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EscapeRouteChecks : MonoBehaviour
{
	public bool AllRoutesOpen;
	[Header("Door Escape")]
	public bool DoorHandlePlaced;
	public bool GridUp;
	public bool Plank1Down;
	public bool Plank2Down;
	public bool PadlockDoorDown;
	public bool ElectricityOff;
	public bool DoorAvailable;
	[Header("Boat Escape")]
	public bool TankBoatFilled;
	public bool SteeringWheelPlaced;
	public bool SparkPlugPlacd;
	public bool GateOpened;
	public bool BoatAvailable;
	[Header("Helicopter Escape")]
	public bool TankHeliFilled;
	public bool RepairedRotorBlade;
	public bool TookManual;
	public bool HelicopterAvailable;
	[Header("Mineshaft Escape")]
	public bool HandleCartPlaced;
	public bool BoxingGlovePlaced;
	public bool CartAvailable;

		public void SetDoorHandlePlaced()
		{
			DoorHandlePlaced = true;
		}
		public void SetGridUp()
		{
			GridUp = true;
		}
		public void SetPlank1Down()
		{
			Plank1Down = true;
		}
		public void SetPlank2Down()
		{
			Plank2Down = true;
		}
		public void SetPadlockDown()
		{
			PadlockDoorDown = true;
		}
		public void SetElectricityOff()
		{
			ElectricityOff = true;
		}
		public void SetTankBoatFilled()
		{
			TankBoatFilled = true;
		}
		public void SetSteeringWheelPlaced()
		{
			SteeringWheelPlaced = true;
		}
		public void SetSparkPlugPlaced()
		{
			SparkPlugPlacd = true;
		}
		public void SetGateOpened()
		{
			GateOpened = true;
		}
		public void SetTankHeliFilled()
		{
			TankHeliFilled = true;
		}
		public void SetRepairedRotorBlade()
		{
			RepairedRotorBlade = true;
		}
		public void SetTookManual()
		{
			TookManual = true;
		}
		public void SetHandleCartPlaced()
		{
			HandleCartPlaced = true;
		}
		public void SetBoxingGlovePlaced()
		{
			BoxingGlovePlaced = true;
		}
		private void Update()
		{
			if (TankBoatFilled && SteeringWheelPlaced && SparkPlugPlacd && GateOpened && !BoatAvailable) BoatAvailable = true;
			if (TankHeliFilled && RepairedRotorBlade && !HelicopterAvailable) HelicopterAvailable = true;
			if (DoorHandlePlaced && GridUp && Plank1Down && Plank2Down && PadlockDoorDown && ElectricityOff && !DoorAvailable) DoorAvailable = true;
			if (HandleCartPlaced && BoxingGlovePlaced) CartAvailable = true;
			// Every escape prepared (with Extras on, the mineshaft cart too); on Extreme this unlocks EX_AllRoutesExtras.
			bool extras = PlayerPrefs.GetInt("Extras") == 1;
			if (!TankBoatFilled) return;
			bool core = SteeringWheelPlaced && SparkPlugPlacd && GateOpened && TankHeliFilled && RepairedRotorBlade
				&& DoorHandlePlaced && GridUp && Plank1Down && Plank2Down && PadlockDoorDown && ElectricityOff && TookManual;
			if (extras)
			{
				if (core && CartAvailable)
				{
					AllRoutesOpen = true;
					if (PlayerPrefs.GetInt("Diff") == 3 && PlayerPrefs.GetInt("EX_AllRoutesExtras") != 1)
					{
						PlayerPrefs.SetInt("EX_AllRoutesExtras", 1);
						PlayerPrefs.Save();
					}
				}
			}
			else if (core) AllRoutesOpen = true;
		}
}
