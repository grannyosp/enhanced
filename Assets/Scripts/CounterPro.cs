using TMPro;
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CounterPro : MonoBehaviour
{
	public TMP_Text ListNumb;
	public float CurrentList;
	public GameObject NextB;
	public GameObject BackB;
	public GameObject L1;
	public GameObject L2;

		public CounterPro() { CurrentList = 1f; }
		private void Update()
		{
			if (CurrentList == 1f)
			{
				if (ListNumb != null) ListNumb.text = "1 / 2";
				if (BackB != null) BackB.SetActive(false);
				if (NextB != null) NextB.SetActive(true);
				if (L1 != null) L1.SetActive(true);
				if (L2 != null) L2.SetActive(false);
			}
			else if (CurrentList == 2f)
			{
				if (ListNumb != null) ListNumb.text = "2 / 2";
				if (BackB != null) BackB.SetActive(true);
				if (NextB != null) NextB.SetActive(false);
				if (L1 != null) L1.SetActive(false);
				if (L2 != null) L2.SetActive(true);
			}
		}
		public void Back() { CurrentList -= 1f; }
		public void Next() { CurrentList += 1f; }
}
