using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CoffinHold : MonoBehaviour
{
	public bool OpenedIt;
	public bool ChainPartOneCut;
	public bool ChainPartTwoCut;
	public GameObject PushColl;
	public GameObject Box;
	public GameObject Nosferatu;

		private void Update()
		{
			if (ChainPartOneCut && ChainPartTwoCut && !OpenedIt)
			{
				OpenedIt = true;
				Nosferatu.SetActive(true);
				Box.GetComponent<Rigidbody>().isKinematic = false;
			}
		}
		public void CutAChain(string h)
		{
			if (h == "one") StartCoroutine(TimerOnChain("one"));
			if (h == "two") StartCoroutine(TimerOnChain("two"));
		}
		private IEnumerator TimerOnChain(string h)
		{
			yield return new WaitForSeconds(0.25f);
			if (h == "one") ChainPartOneCut = true;
			if (h == "two") ChainPartTwoCut = true;
		}
}
