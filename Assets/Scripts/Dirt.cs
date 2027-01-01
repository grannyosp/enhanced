using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Dirt : MonoBehaviour
{
	public bool Digging;
	public float SpeedDig;
	public GameObject SoundPerformDig;
	public float ScaleYDirt;

		public Dirt() { SpeedDig = 0.3f; }
		private void Start()
		{
			ScaleYDirt = transform.localScale.y;
		}
		private void Update()
		{
			if (!Digging) return;
			Vector3 scale = transform.localScale;
			float previous = ScaleYDirt;
			ScaleYDirt = previous - Time.deltaTime * SpeedDig;
			transform.localScale = new Vector3(scale.x, previous, scale.z);
			Vector3 pos = transform.position;
			transform.position = new Vector3(pos.x, pos.y - Time.deltaTime * 0.3f, pos.z);
			if (ScaleYDirt < 0f) Destroy(gameObject);
		}
		public void StartDig()
		{
			Digging = true;
			SoundPerformDig.SetActive(true);
		}
}
