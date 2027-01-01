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

public class CartManager : MonoBehaviour
{
	public float WallHealth;
	public GameObject CartMovingAudio;
	public Animation CartAnim;
	public Escapes EscapeManager;
	public EscapeRouteChecks ERC;
	public bool Behind;
	public bool CartMoving;
	public bool Forward;
	public CartHide CartHide;
	public PickRay RayP;
	public GameObject ReverseB;
	public GameObject ForwardB;
	public KeyCode ReverseKey;
	public KeyCode ForwardKey;
	public AudioSource cartBumpBack;
	public AudioSource cartLeverPull;

		private bool forwardRequested;
		private bool reverseRequested;
		public void RequestForward() { forwardRequested = true; }
		public void RequestReverse() { reverseRequested = true; }
		private void Start()
		{
		}
		private bool ConsumeForward()
		{
			if (forwardRequested) { forwardRequested = false; return true; }
			return Granny2Enhanced.Input.InputAssetManager.Instance.MoveForwardHeld;
		}
		private bool ConsumeReverse()
		{
			if (reverseRequested) { reverseRequested = false; return true; }
			return Granny2Enhanced.Input.InputAssetManager.Instance.MoveBackwardHeld;
		}
		public CartManager() { WallHealth = 2f; Forward = true; ReverseKey = KeyCode.S; ForwardKey = KeyCode.W; }
		// Mineshaft escape: from inside the cart W rams the wall (two hits break it, the last one escapes), S rolls back.
		public IEnumerator TimerReturnToIdle()
		{
			CartAnim.Play("CartBumpIntoWall");
			yield return new WaitForSeconds(CartAnim["CartBumpIntoWall"].length);
			CartMoving = false;
			CartMovingAudio.SetActive(false);
		}
		private IEnumerator TimerBackward()
		{
			CartAnim.Play("CartGoBack");
			yield return new WaitForSeconds(CartAnim["CartGoBack"].length);
			CartMoving = false;
			CartMovingAudio.SetActive(false);
		}
		public void HitWall()
		{
			if (WallHealth != 1f) CartMovingAudio.SetActive(false);
			WallHealth -= 1f;
		}
		public bool IsForwardVisible { get; private set; }
		public bool IsReverseVisible { get; private set; }
		private void Update()
		{
			if (CartHide != null && CartHide.InCart && ERC != null && ERC.CartAvailable && !CartMoving)
			{
				if (!Forward)
				{
					IsForwardVisible = true;
					IsReverseVisible = false;
					if (ForwardB != null) ForwardB.SetActive(true);
					if (ReverseB != null) ReverseB.SetActive(false);
					if (!ConsumeForward()) return;
					CartMoving = true;
					Forward = true;
					if (CartAnim != null) CartAnim.Play(WallHealth != 1f ? "CartGoForward_1" : "CartGoForwardEscape");
					if (CartMovingAudio != null) CartMovingAudio.SetActive(true);
				}
				else
				{
					IsForwardVisible = false;
					IsReverseVisible = true;
					if (ForwardB != null) ForwardB.SetActive(false);
					if (ReverseB != null) ReverseB.SetActive(true);
					if (!ConsumeReverse()) return;
					CartMoving = true;
					Forward = false;
					if (CartMovingAudio != null) CartMovingAudio.SetActive(true);
					StartCoroutine(TimerBackward());
				}
				return;
			}
			IsForwardVisible = false;
			IsReverseVisible = false;
			if (ReverseB != null) ReverseB.SetActive(false);
			if (ForwardB != null) ForwardB.SetActive(false);
		}
		public void CartLever()
		{
			cartLeverPull.Play();
		}
		public void CartImpactBack()
		{
			cartBumpBack.Play();
		}
		public void EscapeWithCart()
		{
			EscapeManager.EscapeCart();
			gameObject.SetActive(false);
		}
		public void DarkFade()
		{
			EscapeManager.BlackFade();
		}
}
