using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BumpDetectionWallCart : MonoBehaviour
{
	public Rigidbody[] FirstPieces;
	public Rigidbody[] LastPieces;
	public AudioSource BumpAudio;
	public CartManager Cart;
	public AudioClip finalSmashSound;
	public ParticleSystem dustBump;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.name != "BoxingGloveOn") return;
			if (Cart.CartAnim.IsPlaying("CartBumpIntoWall")) return;
			if (Cart.WallHealth == 2f)
			{
				Cart.WallHealth = 1f;
				BumpAudio.Play();
				Cart.CartAnim.Play("CartBumpIntoWall");
				Cart.CartMovingAudio.SetActive(false);
				Cart.StartCoroutine(Cart.TimerReturnToIdle());
				foreach (Rigidbody rb in FirstPieces) rb.isKinematic = false;
			}
			else
			{
				if (Cart.WallHealth != 1f) return;
				Cart.WallHealth = 0f;
				BumpAudio.clip = finalSmashSound;
				BumpAudio.Play();
				foreach (Rigidbody rb in LastPieces) rb.isKinematic = false;
				Destroy(GetComponent<BoxCollider>());
			}
			dustBump.Play();
		}
}
