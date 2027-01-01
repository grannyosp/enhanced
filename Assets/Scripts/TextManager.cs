using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TextManager : MonoBehaviour
{
	public float TimeF;
	public float Max;
	public float ActualTextAmount;

	public TextManager()
	{
		TimeF = 5f;
		Max = 1.7f;
		ActualTextAmount = 4f;
	}

	private void Update()
	{
		TimeF -= Time.deltaTime * Max;
		if (TimeF < 0f)
		{
			gameObject.SetActive(false);
		}
	}

	public void Add()
	{
		TimeF = ActualTextAmount;
	}

	public void Stop()
	{
		TimeF = 0f;
		gameObject.SetActive(false);
	}
}
