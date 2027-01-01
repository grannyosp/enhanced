using TMPro;
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CounterShop : MonoBehaviour
{
	public TMP_Text ListNumb;
	public float CurrentList;
	public GameObject NextB;
	public GameObject BackB;
	public GameObject L1;
	public GameObject L2;
	public GameObject L3;
	public GameObject Inventory;
	public GameObject[] DisableOnInventory;

		// Shop pages 1-3 (Enhanced has three shop lists).
		private void Update()
		{
			if (CurrentList == 1f) { ListNumb.text = "1 / 3"; BackB.SetActive(false); NextB.SetActive(true); L1.SetActive(true); L2.SetActive(false); L3.SetActive(false); }
			else if (CurrentList == 2f) { ListNumb.text = "2 / 3"; BackB.SetActive(true); NextB.SetActive(true); L1.SetActive(false); L2.SetActive(true); L3.SetActive(false); }
			else if (CurrentList == 3f) { ListNumb.text = "3 / 3"; BackB.SetActive(true); NextB.SetActive(false); L1.SetActive(false); L2.SetActive(false); L3.SetActive(true); }
			bool inventoryOpen = Inventory.activeSelf;
			foreach (GameObject go in DisableOnInventory) go.SetActive(!inventoryOpen);
		}
		public void Back()
		{
			CurrentList -= 1f;
		}
		public void Next()
		{
			CurrentList += 1f;
		}
}
