using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ClosetUnhid : MonoBehaviour
{
	public PlayerStatus PlayerStatus;
	public AI_Granny Granny;
	public AI_Grandpa Grandpa;
	public bool Hid;

	private void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag != "Player" || !Hid)
		{
			return;
		}
		Hid = false;
		PlayerStatus.HidingInClosets = false;
		Granny.CanOpenClosets = false;
		Granny.UnSeenPlayer = false;
		Grandpa.CanOpenClosets = false;
		Grandpa.UnSeenPlayer = false;
	}
}
