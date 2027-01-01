using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SpecificAnimInitiate : MonoBehaviour
{
	public Animation Anim;

		private void Start()
		{
			if (Anim == null) Anim = GetComponent<Animation>();
		}
		public void PlayAnimation(string name) { Anim.Play(name); }
}
