using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class SpawnArea
{
	public string areaName;
	public Transform[] freeSpots;
	public int maxItems;
	[NonSerialized]
	public int currentItems;
	[NonSerialized]
	public List<Transform> usedSpots;
	public List<string> allowedItemNames;
	public string mandatoryItemName;

	public SpawnArea()
	{
		maxItems = 1;
		usedSpots = new List<Transform>();
		allowedItemNames = new List<string>();
	}
}
