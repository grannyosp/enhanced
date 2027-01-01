using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IronMaiden : MonoBehaviour
{
	public AudioSource Noisy;
	public Animation Door1;
	public Animation Door2;
	public GameObject GrandpaNoise;
	public GameObject GrannyNoise;
	public Transform SP;
	public Escapes E;
	public Renderer fuse;
	public Color availableFuse;
	public Color unavailableFuse;

		// The lever closes the iron maiden doors (noise for both enemies); the fuse light is red while it moves.
		public void SwitchIt()
		{
			Noisy.Play();
			GetComponent<Animation>().Play("Spak");
			Door1.Play("HDclose");
			Door2.Play("VDclose");
			Instantiate(GrandpaNoise, SP.position, Quaternion.identity);
			Instantiate(GrannyNoise, SP.position, Quaternion.identity);
			if (!E.usedMaiden) E.usedMaiden = true;
		}
		private void Update()
		{
			Color wanted = GetComponent<Animation>().isPlaying ? unavailableFuse : availableFuse;
			if (fuse.material.color != wanted) fuse.material.color = wanted;
		}
		private void OnCollisionEnter(Collision collision)
		{
			if (collision.gameObject.name == "ShootTaser(Clone)" && !Noisy.isPlaying) SwitchIt();
		}
}
