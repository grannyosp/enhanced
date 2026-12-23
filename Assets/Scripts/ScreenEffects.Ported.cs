using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Ported from Annotated-Pseudocode/ScreenEffects.c (Granny 2 Enhanced, IL2CPP x64).
// Updated to drive UI Toolkit GameHUDController directly (matching Granny 3 Evolved) with no hard uGUI dependencies.
public partial class ScreenEffects
{
		private Coroutine _hurtRoutine;

		public ScreenEffects() { SpeedFadeUp = 1.5f; SpeedFadeDown = .5f; SpeedGo = .1f; SpeedAppear = 1.5f; Max1 = .8f; Max2 = .4f; }
		private void Start()
		{
			if (!Profile) return;
			Profile.TryGet(out CA);
			Profile.TryGet(out V);
		}
		private void Update()
		{
			if (CA)
			{
				CA.intensity.overrideState = true;
				CA.intensity.value = Scare1;
			}
			// Chromatic aberration while an enemy is seen (NormalSee).
			if (!NormalSee) { if (Scare1 > 0f) Scare1 = Mathf.Max(0f, Scare1 - Time.deltaTime * SpeedGo); }
			else if (Scare1 < Max1) Scare1 = Mathf.Min(Max1, Scare1 + Time.deltaTime * SpeedAppear);

			// Blood overlay while hurt (clamped 0..1; drives UI Toolkit directly, legacy Image optional).
			if (Hurt)
				Blood = Mathf.MoveTowards(Blood, 1f, Time.deltaTime * Mathf.Max(0.5f, SpeedFadeUp));
			else
				Blood = Mathf.MoveTowards(Blood, 0f, Time.deltaTime * Mathf.Max(0.25f, SpeedFadeDown));

			if (BloodScreen1 != null)
				BloodScreen1.color = new Color(1f, 0f, 0f, Blood);
			Granny2Enhanced.UI.GameHUDController.Instance?.SetBloodScreenAlpha(Blood);
		}
		public void ClearBloodImmediate()
		{
			if (_hurtRoutine != null)
			{
				StopCoroutine(_hurtRoutine);
				_hurtRoutine = null;
			}
			Hurt = false;
			Blood = 0f;
			if (BloodScreen1 != null)
				BloodScreen1.color = new Color(1f, 0f, 0f, 0f);
			if (BloodScreenHit != null)
				BloodScreenHit.gameObject.SetActive(false);
			if (BloodBitenScreen != null)
				BloodBitenScreen.gameObject.SetActive(false);
			Granny2Enhanced.UI.GameHUDController.Instance?.SetBloodScreenAlpha(0f);
		}
		public void HurtPlayer()
		{
			if (_hurtRoutine != null)
				StopCoroutine(_hurtRoutine);
			_hurtRoutine = StartCoroutine(HurtPlayerS());
			Hurt = true;
			if (Camera != null && Camera.GetClip("playerHurt") != null)
				Camera.Play("playerHurt");
		}
		private IEnumerator HurtPlayerS()
		{
			yield return new WaitForSeconds(4.5f);
			Hurt = false;
			_hurtRoutine = null;
		}
}
