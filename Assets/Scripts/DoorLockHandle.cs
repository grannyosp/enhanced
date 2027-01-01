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

public class DoorLockHandle : MonoBehaviour
{
	public Animation hanLockAnim;
	public GameObject carveObstacleObject;
	public Animated doorBedroomAnim;
	public bool opened;

		public void ChangeLockStatus()
		{
			if (!opened)
			{
				carveObstacleObject.SetActive(false);
				GetComponent<AudioSource>().Play();
				hanLockAnim.Play("litenBomOpen");
				GetComponent<BoxCollider>().enabled = false;
				doorBedroomAnim.UnlockAnimated();
				StartCoroutine(LockStatusTimer());
				opened = true;
			}
			else
			{
				carveObstacleObject.SetActive(true);
				GetComponent<AudioSource>().Play();
				hanLockAnim.Play("litenBomClose");
				GetComponent<BoxCollider>().enabled = false;
				doorBedroomAnim.Locked = true;
				StartCoroutine(LockStatusTimer());
				opened = false;
			}
		}
		private IEnumerator LockStatusTimer()
		{
			yield return new WaitForSeconds(0.2f);
			GetComponent<BoxCollider>().enabled = true;
		}
}
