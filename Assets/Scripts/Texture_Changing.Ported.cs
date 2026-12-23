using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/Texture_Changing.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny 3 Evolved port).
public partial class Texture_Changing
{
		private void Awake()
		{
			Apply();
		}

		private void OnEnable()
		{
			Apply();
		}

		private void Update()
		{
			Apply();
		}

		private void Apply()
		{
			if (Material == null) return;
			bool nightmare = PlayerPrefs.GetInt("Textures") == 1;
			Texture target = nightmare ? (DefaultNM != null ? DefaultNM : Default) : Default;
			if (target == null) return;

			if (Material.mainTexture != target)
				Material.mainTexture = target;
			if (Material.HasProperty("_BaseMap") && Material.GetTexture("_BaseMap") != target)
				Material.SetTexture("_BaseMap", target);
			if (Material.HasProperty("_MainTex") && Material.GetTexture("_MainTex") != target)
				Material.SetTexture("_MainTex", target);
		}
}
