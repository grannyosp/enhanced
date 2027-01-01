using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ColorVarietyItems : MonoBehaviour
{
	public Material Material;
	public Texture2D White;
	public Texture2D Brown;
	public Texture2D Grey;
	public Texture2D Blue;
	public Texture2D Green;
	public Texture2D Orange;
	public Texture2D Yellow;
	public Texture2D Red;
	public Texture2D Purple;
	public Texture2D Pink;
	public Texture2D NM;
	public string ItemColoredPref;

	// ItemColoredPref: 0 = default white (or the "Textures" alternative), 1-9 = shop colours.
	private void Update()
	{
	    int c = PlayerPrefs.GetInt(ItemColoredPref);
	    if (c == 0)
	    {
	        if (PlayerPrefs.GetInt("Textures") != 0) { Material.mainTexture = NM; return; }
	        Material.mainTexture = White;
	        Destroy(GetComponent<ColorVarietyItems>());
	        return;
	    }
	    var textures = new[] { Brown, Grey, Blue, Green, Orange, Yellow, Red, Purple, Pink };
	    if (c >= 1 && c <= 9) Material.mainTexture = textures[c - 1];
	}
}
