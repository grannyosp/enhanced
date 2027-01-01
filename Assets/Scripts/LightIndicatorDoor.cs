using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LightIndicatorDoor : MonoBehaviour
{
	public GameObject Electricity;
	public Renderer Light;

		private void Update()
		{
			if (Electricity.activeSelf) return;
			Light.material.color = new Color(0f, 1f, 0f, 1f);
			Destroy(GetComponent<LightIndicatorDoor>());
		}
}
