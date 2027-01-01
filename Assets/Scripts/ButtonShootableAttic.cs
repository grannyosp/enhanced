using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonShootableAttic : MonoBehaviour
{
	public Animation Grid;
	public bool DidIt;

		private void OnCollisionEnter(Collision other)
		{
			if (other.gameObject.name != "ShootTaser(Clone)") return;
			OpenGrid();
		}
		public void OpenGrid()
		{
			if (DidIt) return;
			DidIt = true;
			Grid.Play("GallerVindOpen");
		}
}
