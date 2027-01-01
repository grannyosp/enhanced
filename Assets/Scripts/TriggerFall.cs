using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TriggerFall : MonoBehaviour
{
	public bool Fell;
	public bool TriggerSound;
	public AudioClip Falls;
	public Rigidbody Rigidbody;
	public bool IsBumper;

	private void Start()
	{
		Rigidbody = GetComponent<Rigidbody>();
	}

	private void OnTriggerStay(Collider other)
	{
		GameObject obj = other.gameObject;
		if (obj.tag == "Player" || obj.layer == LayerMask.NameToLayer("Item") || obj.name == "ShootTaser(Clone)")
		{
			Fall();
		}
		if (other.gameObject.tag == "golv" && IsBumper && !Fell)
		{
			Fall();
		}
	}

	private void Fall()
	{
		if (Fell)
		{
			return;
		}
		if (TriggerSound)
		{
			GetComponent<AudioSource>().PlayOneShot(Falls);
		}
		Fell = true;
		Rigidbody.isKinematic = false;
		Debug.Log("Falling");
	}
}
