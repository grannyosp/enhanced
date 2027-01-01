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

public class FlashLightManager : MonoBehaviour
{
	[Header("Main Settings")]
	public bool FlashLightIsActive;
	public GameObject[] AllFlashLights;
	public GameObject TableFlashlight;
	public GameObject InHandFlashLight;
	[Header("Realtime Management")]
	public bool OverrideAmbient;
	public Color AmbColor;
	public float AmbIntensity;
	public bool DisReflectProbes;
	public GameObject FlashlightPrefab;
	public Transform DropPoint;
	public Renderer Carpet;
	public Material FlashCarpetTV;

		public FlashLightManager() { OverrideAmbient = true; AmbColor = new Color(0.5f, 0.5f, 0.5f, 1f); AmbIntensity = 1f; }
		private void Start()
		{
			if (PlayerPrefs.GetInt("FlashLightIsOn") != 1) return;
			// Flashlight mode: no baked lightmaps, flat ambient, optional reflection probes off.
			LightmapSettings.lightmaps = new LightmapData[0];
			DynamicGI.UpdateEnvironment();
			if (OverrideAmbient)
			{
				RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
				RenderSettings.ambientLight = AmbColor;
				RenderSettings.ambientIntensity = AmbIntensity;
			}
			if (DisReflectProbes)
				foreach (ReflectionProbe probe in UnityEngine.Object.FindObjectsByType<ReflectionProbe>(FindObjectsSortMode.None)) probe.enabled = false;
			FlashLightIsActive = true;
			TableFlashlight.SetActive(true);
			InHandFlashLight.SetActive(false);
			foreach (GameObject light in AllFlashLights) light.SetActive(true);
			Carpet.sharedMaterial = FlashCarpetTV;
		}
		public void DisableFlashlightStatus()
		{
			InHandFlashLight.SetActive(false);
			GameObject light = Instantiate(FlashlightPrefab, DropPoint.position, DropPoint.rotation);
			Rigidbody body = light.GetComponent<Rigidbody>();
			body.AddForce(light.transform.forward * 6f, ForceMode.Impulse);
			StartCoroutine(WaitingFlashBackOnTable());
		}
		private IEnumerator WaitingFlashBackOnTable()
		{
			yield return new WaitForSeconds(5.5f);
			TableFlashlight.SetActive(true);
		}
		public void SetUpFlashLightMode()
		{
			FlashLightIsActive = true;
			TableFlashlight.SetActive(true);
			InHandFlashLight.SetActive(false);
			foreach (GameObject light in AllFlashLights)
			{
				if (light == null) break;
				light.SetActive(true);
			}
		}
}
