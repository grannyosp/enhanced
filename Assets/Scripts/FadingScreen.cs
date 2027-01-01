using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class FadingScreen : MonoBehaviour
{
	public float FadeSpeed;
	public float Value;
	public Image Screen;

		public void TurnItOn()
		{
			Value = 1f;
		}
		private void Update()
		{
			if (Value > 0f) Value -= Time.deltaTime * FadeSpeed;
			var c = Screen.color;
			Screen.color = new Color(c.r, c.g, c.b, Value);
		}
}
