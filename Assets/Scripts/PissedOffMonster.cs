using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PissedOffMonster : MonoBehaviour
{
	public AudioSource Hurt;

		public void HurtMonster()
		{
			Hurt.Play();
		}
}
