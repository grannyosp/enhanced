using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResetFloorPlayer : MonoBehaviour
{
	public GameObject Player;
	public Transform PositionPlayerToBasement;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "Player" || Player == null)
		{
			return;
		}
		CharacterController controller = Player.GetComponent<CharacterController>();
		if (controller != null)
		{
			controller.enabled = false;
			Player.transform.position = PositionPlayerToBasement.position;
			controller.enabled = true;
		}
	}
}
