using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BabyEndHold : MonoBehaviour
{
	public Animation BabyAnim;
	public GameObject BabyBody;
	public AudioSource AngryNoise;
	public AudioSource BiteAngry;

		private void Start()
		{
			BabyBody.transform.position = transform.position;
			BabyBody.transform.rotation = transform.rotation;
			BabyBody.transform.parent = transform;
		}
		public void RunTowards()
		{
			AngryNoise.Play();
			BabyAnim.CrossFade("walk_0", 0.3f);
		}
		public void Bite()
		{
			BiteAngry.Play();
			BabyAnim.CrossFade("eat", 0.6f);
		}
}
