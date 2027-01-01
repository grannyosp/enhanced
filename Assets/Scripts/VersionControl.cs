using System.Collections.Generic;
using UnityEngine;
using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VersionControl : MonoBehaviour
{
	public GameObject wallsOnePointZero;
	public GameObject wallsZeroPointEight;
	public GameObject baby;
	public Renderer walls10;
	public EnemyController EC;
	public AI_Granny AI;
	public AI_Grandpa AI2;
	public List<Transform> newGrannyWaypoints;
	[Header("Object Management 0.8-1.0")]
	public GameObject[] DisableOneZeroObjects;
	public GameObject[] DisableZeroEightObjects;
	public ItemPresetSetup handwheel_Setup;
	public ItemPresetSetup safeKey_Setup;
	public ItemPresetSetup wrench_Setup;
	public ItemPresetSetup gas_Setup;
	public ItemPresetSetup padlockKey_Setup;
	public ItemPresetSetup wpKey_Setup;
	public ItemPresetSetup sparkPlug_Setup;
	public ItemPresetSetup taser_Setup;
	public ItemPresetSetup taserAmmo_Setup;
	public ItemPresetSetup extremeLock_Setup;
	public ItemPresetSetup crowbar_Setup;
	public ItemPresetSetup doorHandle_Setup;
	public ItemPresetSetup boatWheel_Setup;
	public Transform handwheelPreset1_Both;
	public Transform safeKeyPreset1_First;
	public Transform wrenchPreset1_First;
	public Transform gasPreset1_Both;
	public Transform padlockKeyPreset2_First;
	public Transform weaponKeyPreset2_Both;
	public Transform taserPreset2_First;
	public Transform taserAmmoPreset2_First;
	public Transform sparkPlugPreset2_Both;
	public Transform extremeLockPreset2_Both;
	public Transform crowbarPreset3_First;
	public Transform crowbarPreset3_Second;
	public Transform crowbarPreset4_First;
	public Transform doorHandlePreset4_Both;
	public Transform weaponKeyPreset4_First;
	public Transform taserPreset4_First;
	public Transform taserAmmoPreset4_First;
	public Transform boatWheelPreset5_First;
	public Transform boatWheelPreset5_Second;
	public HandleObjects HO;

		// "CURVERSION" picks the house layout: 0 = version 0.8, 1 = version 1.0, 2 = current. Older layouts swap the walls,
		// hide the objects added later and move items to their old preset spots.
		private void Start()
		{
			int version = PlayerPrefs.GetInt("CURVERSION");
			if (version == 0)
			{
				baby.SetActive(false);
				foreach (GameObject go in DisableOneZeroObjects) go.SetActive(false);
				foreach (GameObject go in DisableZeroEightObjects) go.SetActive(false);
				walls10.materials[2].mainTextureOffset = new Vector2(0f, -.065f);
				AI.Waypoints = newGrannyWaypoints;
				handwheel_Setup.PositionMain_P1 = handwheelPreset1_Both;
				safeKey_Setup.PositionMain_P1 = safeKeyPreset1_First;
				wrench_Setup.PositionMain_P1 = wrenchPreset1_First;
				gas_Setup.PositionMain_P1 = gasPreset1_Both;
				padlockKey_Setup.PositionMain_P2 = padlockKeyPreset2_First;
				wpKey_Setup.PositionMain_P2 = weaponKeyPreset2_Both;
				taser_Setup.PositionMain_P2 = taserPreset2_First;
				taserAmmo_Setup.PositionMain_P2 = taserAmmoPreset2_First;
				sparkPlug_Setup.PositionMain_P2 = sparkPlugPreset2_Both;
				extremeLock_Setup.PositionMain_P2 = extremeLockPreset2_Both;
				crowbar_Setup.PositionMain_P3 = crowbarPreset3_First;
				crowbar_Setup.PositionMain_P4 = crowbarPreset4_First;
				wpKey_Setup.PositionMain_P4 = weaponKeyPreset4_First;
				taser_Setup.PositionMain_P4 = taserPreset4_First;
				taserAmmo_Setup.PositionMain_P4 = taserAmmoPreset4_First;
				doorHandle_Setup.PositionMain_P4 = doorHandlePreset4_Both;
				boatWheel_Setup.PositionMain_P5 = boatWheelPreset5_First;
			}
			else if (version == 1)
			{
				wallsZeroPointEight.SetActive(false);
				foreach (GameObject go in DisableOneZeroObjects) go.SetActive(false);
				walls10.materials[2].mainTextureOffset = new Vector2(0f, -.065f);
				handwheel_Setup.PositionMain_P1 = handwheelPreset1_Both;
				gas_Setup.PositionMain_P1 = gasPreset1_Both;
				wpKey_Setup.PositionMain_P2 = weaponKeyPreset2_Both;
				sparkPlug_Setup.PositionMain_P2 = sparkPlugPreset2_Both;
				extremeLock_Setup.PositionMain_P2 = extremeLockPreset2_Both;
				crowbar_Setup.PositionMain_P3 = crowbarPreset3_Second;
				doorHandle_Setup.PositionMain_P4 = doorHandlePreset4_Both;
				boatWheel_Setup.PositionMain_P5 = boatWheelPreset5_Second;
			}
			else if (version == 2)
			{
				wallsOnePointZero.SetActive(false);
				wallsZeroPointEight.SetActive(false);
			}
		}
}
