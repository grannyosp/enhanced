using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class DoorEnd : MonoBehaviour
{
	public Image Black;
	public GameObject Shotgun;
	public GameObject Cane;
	public GameObject Bat;
	public GameObject Grenade;
	public Animation Cam;
	public GameObject Granny;
	public GameObject Grandpa;
	public Animation GrannyAnim;
	public Animation GrandpaAnim;
	public GameObject End;
	public GameObject Car;
	public Transform GrannySpawnHome;
	public Transform GrannySpawnCar;
	public Transform GrannySpawnAlone;
	public Transform GrandpaSpawnHome;
	public Transform GrandpaSpawnCar;
	public Transform GrandpaSpawnAlone;
	public VolumeProfile P;
	public ChromaticAberration CA;

		private void Place(GameObject who, Animation anim, string clip, Transform spot)
		{
			who.SetActive(true);
			anim.Play(clip);
			who.transform.position = spot.position;
			who.transform.rotation = spot.rotation;
		}
		// The front-door escape ending: who waits at home depends on which enemies were on (both, one, or neither, in
		// which case they are just arriving by car), each holding their chosen weapon.
		private void Start()
		{
			if (P)
			{
				URPRenderHelpers.PrepareProfile(P);
				URPRenderHelpers.ApplyImageEffects(P, resetChaseIntensity: true);
				if (P.TryGet(out CA))
				{
					CA.intensity.overrideState = true;
					CA.intensity.value = 0;
				}
			}
			Black.CrossFadeAlpha(0f, 1f, false);
			bool grandpa = PlayerPrefs.GetInt("Grandpa") == 1, granny = PlayerPrefs.GetInt("Granny") == 1;
			if (grandpa && granny)
			{
				Place(Grandpa, GrandpaAnim, "Grandpa_Suspicious", GrandpaSpawnHome);
				Place(Granny, GrannyAnim, "Granny_Suspicious", GrannySpawnHome);
				Cam.Play("BothHome");
			}
			else if (grandpa)
			{
				Place(Grandpa, GrandpaAnim, "Grandpa_Suspicious", GrandpaSpawnAlone);
				Cam.Play("GrannyOrGranpaHome");
				if (PlayerPrefs.GetInt("Granny") == 0) Car.SetActive(false);
			}
			else if (granny)
			{
				Place(Granny, GrannyAnim, "Granny_Suspicious", GrannySpawnAlone);
				Cam.Play("GrannyOrGranpaHome");
			}
			else if (PlayerPrefs.GetInt("Grandpa") == 0 && PlayerPrefs.GetInt("Granny") == 0)
			{
				Place(Grandpa, GrandpaAnim, "Grandpa_Suspicious", GrandpaSpawnCar);
				Place(Granny, GrannyAnim, "GrannyInCar", GrannySpawnCar);
				Cam.Play("NoHome");
			}
			bool grenades = PlayerPrefs.GetInt("GrannyWP") == 1;
			Grenade.SetActive(grenades);
			Bat.SetActive(!grenades);
			bool shotgun = PlayerPrefs.GetInt("GrandpaWP") == 1;
			Shotgun.SetActive(shotgun);
			Cane.SetActive(!shotgun);
			StartCoroutine(TimerCam1());
		}
		private IEnumerator TimerCam1()
		{
			yield return new WaitForSeconds(10f);
			Black.CrossFadeAlpha(1f, .5f, false);
			yield return new WaitForSeconds(1.5f);
			End.SetActive(true);
			yield return new WaitForSeconds(3.5f);
			End.SetActive(false);
			yield return new WaitForSeconds(1.5f);
			SceneManager.LoadScene("Menu");
		}
}
