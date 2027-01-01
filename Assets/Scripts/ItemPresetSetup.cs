using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ItemPresetSetup : MonoBehaviour
{
	public HandleObjects OM;
	public Transform NewPosition;
	public bool WorldLocal;
	[Header("Preset 1 Manage")]
	public Transform PositionMain_P1;
	public Transform PositionExtra_P1;
	[Header("Preset 2 Manage")]
	public Transform PositionMain_P2;
	public Transform PositionExtra_P2;
	[Header("Preset 3 Manage")]
	public Transform PositionMain_P3;
	public Transform PositionExtra_P3;
	[Header("Preset 4 Manage")]
	public Transform PositionMain_P4;
	public Transform PositionExtra_P4;
	[Header("Preset 5 Manage")]
	public Transform PositionMain_P5;
	public Transform PositionExtra_P5;

		// Moves the item to its spot for the chosen item preset (Extras spot when Extras is on and one exists).
		private void Start()
		{
			if (PlayerPrefs.GetInt("FlashL") != 0) return;   // the seed system places items instead
			float preset = OM.PresetChoosenCurrent;
			Transform[] mains = { PositionMain_P1, PositionMain_P2, PositionMain_P3, PositionMain_P4, PositionMain_P5 };
			Transform[] extras = { PositionExtra_P1, PositionExtra_P2, PositionExtra_P3, PositionExtra_P4, PositionExtra_P5 };
			for (int i = 0; i < 5; i++)
			{
				if (preset != i) continue;
				NewPosition = PlayerPrefs.GetInt("Extras") == 1 && extras[i] != null ? extras[i] : mains[i];
			}
			if (!WorldLocal)
			{
				transform.position = NewPosition.position;
				transform.rotation = NewPosition.rotation;
			}
			else
			{
				transform.localPosition = NewPosition.localPosition;
				transform.localRotation = NewPosition.localRotation;
			}
		}
}
