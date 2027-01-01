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

public class ItemSetAsChild : MonoBehaviour
{
	public bool PlacedItemIn;
	public bool AnimationLater;
	public Animation Anim;
	public AnimationClip CloseDoor;

		private void Start()
		{
			StartCoroutine(SetItOff());
		}
		private IEnumerator SetItOff()
		{
			yield return new WaitForSeconds(6.2f);
			PlacedItemIn = true;
			if (AnimationLater) Anim.Play(CloseDoor.name);
		}
		private void OnTriggerEnter(Collider other)
		{
			if (PlacedItemIn) return;
			if (other.gameObject.layer == LayerMask.NameToLayer("Item"))
				other.transform.SetParent(transform);
		}
}
