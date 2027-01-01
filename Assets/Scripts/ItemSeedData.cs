using System.Collections.Generic;
using UnityEngine;
using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ItemSeedData : MonoBehaviour
{
	public string itemName;
	public bool assignedToSpot;
	[Tooltip("1=escape-only, 2=escape+puzzle, 3=puzzle-only, 4=free")]
	[Range(1f, 4f)]
	public int category;
	public List<string> containedItems;

		public ItemSeedData() { category = 3; containedItems = new List<string>(); }
}
