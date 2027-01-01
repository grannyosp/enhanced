using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NoisyNosSurface : MonoBehaviour
{
	public GameObject noisyObjNos;
	public GameObject nosHimself;
	public BGManager BG;

		private void OnCollisionEnter(Collision c)
		{
			if (c.gameObject.layer != LayerMask.NameToLayer("Item")) return;
			if (c.gameObject.tag == "concrete") return;
			if (c.gameObject.tag != "shotgun" && c.gameObject.tag != "ammo") c.gameObject.tag = "concrete";
			if (!nosHimself.activeSelf || !BG.InCavern) return;
			if (nosHimself.GetComponent<AI_Nos>().IsSleeping) return;
			Instantiate(noisyObjNos, c.transform.position, Quaternion.identity);
		}
}
