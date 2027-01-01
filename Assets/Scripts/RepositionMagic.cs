using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RepositionMagic : MonoBehaviour
{
	public Vector3 newPosition;
	public bool isLocal;

		public void ChangePositionAction()
		{
			if (!isLocal) transform.position = newPosition;
			else transform.localPosition = newPosition;
		}
}
