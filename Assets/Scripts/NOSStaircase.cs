using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NOSStaircase : MonoBehaviour
{
	public AI_Nos AI;
	public GameObject player;
	public float startCatchDistance;
	public float catchDistanceNew;

		public NOSStaircase() { catchDistanceNew = 5f; }
		private void Start()
		{
			startCatchDistance = AI.distanceCatchPlayer;
		}
		private void Update()
		{
			if (!player.activeSelf) AI.distanceCatchPlayer = startCatchDistance;
		}
		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag == "Player") AI.distanceCatchPlayer = catchDistanceNew;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") AI.distanceCatchPlayer = startCatchDistance;
		}
}
