using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TaserTeleporter : MonoBehaviour
{
	public Transform TeleportPS;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.name != "ShootTaser(Clone)") return;
			other.gameObject.transform.position = TeleportPS.position;
			other.gameObject.transform.rotation = TeleportPS.rotation;
		}
}
