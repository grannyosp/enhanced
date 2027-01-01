using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NOS_Process : MonoBehaviour
{
	public Transform Nos;
	public GameObject NosP;
	public GameObject BatKey;
	public Transform BatKSP;
	public Renderer render;
	public float alphaColor;
	public Color colorToFade;
	public float speedFading;
	public bool fadingProcessOn;
	public bool partialFading;
	public GameObject OrangeEffect;

		// The Nos' dissolving body after it is beaten: tint, then fade out and drop the bat key effect.
		private void Start()
		{
			StartCoroutine(StartCountdown());
		}
		private void Update()
		{
			if (fadingProcessOn)
			{
				render.material.mainTexture = null;
				render.material.color = new Color(colorToFade.r, colorToFade.g, colorToFade.b, alphaColor);
				alphaColor -= Time.deltaTime * speedFading;
				if (alphaColor <= 0f) Destroy(gameObject);
			}
			if (!partialFading) return;
			render.material.color = Color.Lerp(render.material.color, colorToFade, Time.deltaTime * .4f);
		}
		private IEnumerator StartCountdown()
		{
			yield return new WaitForSeconds(1.6f);
			partialFading = true;
			yield return new WaitForSeconds(2.3f);
			OrangeEffect.SetActive(true);
			partialFading = false;
			URPRenderHelpers.MakeMaterialTransparent(render.material);
			fadingProcessOn = true;
		}
}
