using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BallColored : MonoBehaviour
{
	public Color[] RandomColor;

	private void Start()
	{
		Color color = RandomColor[UnityEngine.Random.Range(0, RandomColor.Length)];
		Renderer renderer = GetComponent<Renderer>();
		if (renderer != null)
		{
			renderer.material.color = color;
		}
	}
}
