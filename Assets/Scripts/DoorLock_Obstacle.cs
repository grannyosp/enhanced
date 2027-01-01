using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DoorLock_Obstacle : MonoBehaviour
{
	[Header("Core")]
	public GameObject DropLock;
	public DoorLogic Door;
	public GameObject DoorLockH;
	[Header("Values")]
	public bool Victim;
	public GameObject PlacedLock;

		private void Update()
		{
			BoxCollider box = GetComponent<BoxCollider>();
			if (!DoorLockH.activeSelf) { if (box.enabled) box.enabled = false; }
			else if (!box.enabled) box.enabled = true;
		}
		public void PlaceLock()
		{
			GameObject placed = Instantiate(PlacedLock, transform.position, transform.rotation);
			Victim = true;
			Door.CurrentDoorLock = placed;
			Door.Locked = true;
			placed.transform.parent = transform;
		}
		public void EliminateItself()
		{
			Instantiate(DropLock, transform.position, transform.rotation);
			Victim = false;
		}
}
