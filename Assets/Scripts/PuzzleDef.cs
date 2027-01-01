using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class PuzzleDef
{
	public string puzzleName;
	public Transform spawnPoint;
	public List<string> allowedItemNames;
	public List<string> excludeItemNames;
	public int Priority;
	public List<string> requiredItemNames;
	public List<PuzzleForbiddenCombo> forbiddenCombos;
	public List<string> containedItems;

	public PuzzleDef()
	{
		allowedItemNames = new List<string>();
		excludeItemNames = new List<string>();
		Priority = 16;
		requiredItemNames = new List<string>();
		forbiddenCombos = new List<PuzzleForbiddenCombo>();
		containedItems = new List<string>();
	}
}
