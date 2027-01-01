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

public class ScreenEffects : MonoBehaviour
{
	public Image BloodScreen1;
	public Image BloodBitenScreen;
	public Image BloodScreenHit;
	public Image BloodScreenGameover;
	public Image BloodScreenDay4;
	public bool Hurt;
	public float Blood;
	public float SpeedFadeUp;
	public float SpeedFadeDown;
	public VolumeProfile Profile;
	public ChromaticAberration CA;
	public Vignette V;
	public bool NormalSee;
	public float SpeedGo;
	public float SpeedAppear;
	public float Scare1;
	public float Scare2;
	public float Max1;
	public float Max2;
	public Animation Camera;
	public GameObject Player;

		private Coroutine _hurtRoutine;
		private bool _chaseEffectEnabled;

		public ScreenEffects() { SpeedFadeUp = 1.5f; SpeedFadeDown = .5f; SpeedGo = .1f; SpeedAppear = 1.5f; Max1 = .8f; Max2 = .4f; }
		private void Start()
		{
			_chaseEffectEnabled = GameSettingsKeys.GetBool(GameSettingsKeys.EffectImageEffects, true)
				&& GameSettingsKeys.GetBool(GameSettingsKeys.EffectChase, false);
			if (!Profile) return;
			URPRenderHelpers.PrepareProfile(Profile);
			Profile.TryGet(out CA);
			Profile.TryGet(out V);
			URPRenderHelpers.ApplyImageEffects(Profile, resetChaseIntensity: false);
		}
		private void Update()
		{
			if (CA)
			{
				CA.active = _chaseEffectEnabled;
				CA.intensity.overrideState = true;
				CA.intensity.value = _chaseEffectEnabled ? Scare1 : 0f;
			}
			// Chromatic aberration while an enemy is seen (NormalSee).
			if (!_chaseEffectEnabled || !NormalSee) { if (Scare1 > 0f) Scare1 = Mathf.Max(0f, Scare1 - Time.deltaTime * SpeedGo); }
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
