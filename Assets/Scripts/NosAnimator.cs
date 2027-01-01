using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NosAnimator : MonoBehaviour
{
	public AudioClip[] flapClips;
	public AudioSource mainAudio;
	public ParticleSystem BeamScream;
	public AudioSource screamAudio;
	public AudioSource screamAngerAudio;
	public Animation Anim;
	public PlayerStatus PlayerStatus;
	public AI_Nos AI;
	public LayerMask Layers;
	public float timerToSlowPlayer;
	public float timerSlowMax;
	public float distanceBeamCurrent;
	public float shootSpeed;
	public float distanceMaxBeam;
	public bool shooting;
	public Transform beamRay;
	public Transform playerHead;
	public FallingHolder FH;
	public MobileFPS FPS;
	public ParticleSystem effect;
	public Color colorNormal;
	public Color colorOff;

		public NosAnimator() { timerSlowMax = 2f; distanceMaxBeam = 10f; }
		// The Nos' scream beam: while screaming it grows toward the player's head; a long-range hit slows the player
		// (as if caught in a web) and after timerSlowMax knocks them down.
		private void Update()
		{
			if (!Anim.IsPlaying("Nos_Scream") || AI.PlayerCaught)
			{
				screamAudio.Stop();
				BeamScream.Stop();
				shooting = false;
			}
			var collision = effect.collision;
			if (!shooting)
			{
				distanceBeamCurrent = 0;
				FPS.InWeb = false;
				collision.enabled = true;
				if (distanceBeamCurrent > distanceMaxBeam)
				{
					var effectMain = effect.main;
					effectMain.startColor = colorOff;
				}
			}
			else
			{
				if (distanceBeamCurrent < distanceMaxBeam) distanceBeamCurrent += Time.deltaTime * shootSpeed;
				beamRay.LookAt(playerHead);
				Debug.DrawRay(beamRay.position, beamRay.forward * distanceBeamCurrent, new Color(0f, 1f, 0f, 1f));
				RaycastHit hit;
				bool hitPlayer = Physics.Raycast(beamRay.position, beamRay.forward, out hit, distanceBeamCurrent, Layers)
					&& hit.collider.gameObject.tag == "Player" && !FH.isLanding && AI.LongRangeAttacking && effect.isPlaying && !AI.PS.HidingFromMom;
				if (!hitPlayer)
				{
					FPS.InWeb = false;
					collision.enabled = true;
				}
				else
				{
					timerToSlowPlayer += Time.deltaTime;
					FPS.InWeb = true;
					if (timerSlowMax <= timerToSlowPlayer)
					{
						timerToSlowPlayer = 0;
						FH.HandleLanding(true);
					}
					collision.enabled = false;
				}
			}
			mainAudio.volume = AI.BG.InCavern ? 1f : 0f;
		}
		public void SetCollision(bool e)
		{
			var collision = effect.collision;
			collision.enabled = e;
		}
		public void InitiateScream()
		{
			screamAudio.Play();
			BeamScream.Play();
			shooting = true;
		}
		public void FlapWing()
		{
			mainAudio.PlayOneShot(flapClips[UnityEngine.Random.Range(0, flapClips.Length)]);
		}
		public void ScreamAnger()
		{
			screamAngerAudio.Play();
		}
}
