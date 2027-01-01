using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BabyMeatFeeder : MonoBehaviour
{
	public AI_Baby Baby;
	public GameObject Meat;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "granny") return;
			if (!Meat.activeSelf) Meat.SetActive(true);
		}
}
