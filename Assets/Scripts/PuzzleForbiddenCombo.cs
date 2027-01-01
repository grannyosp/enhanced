using System;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class PuzzleForbiddenCombo
{
	public string itemName;
	public string forbiddenItem;
	public List<string> forbiddenPuzzles;

	public PuzzleForbiddenCombo()
	{
		forbiddenPuzzles = new List<string>();
	}
}
