using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class ColorToyCapsule : MonoBehaviour
{
	public struct Tier
	{
		public string name;

		public float chance;

		public string[] items;
	}

	public GameObject TextNotEnough;

	public Animation AnimatedToyCapsule;

	public GameObject InsertCoin;

	public GameObject BackB;

	public GameObject InvB;

	public GameObject Pliers;

	public GameObject Wrench;

	public GameObject WeaponKey;

	public GameObject StunGun;

	public Renderer StunArrow;

	public TMP_Text ItemText;

	public Texture2D StunEnergy_Red;

	public Texture2D StunEnergy_Pink;

	public Texture2D StunEnergy_Blue;

	public Texture2D StunEnergy_Green;

	public Texture2D StunEnergy_Rainbow;

	public Texture2D WPKey_Pink;

	public Texture2D WPKey_Purple;

	public Texture2D WPKey_Red;

	public Texture2D WPKey_Yellow;

	public Texture2D WPKey_Orange;

	public Texture2D WPKey_Green;

	public Texture2D WPKey_Blue;

	public Texture2D WPKey_Gray;

	public Texture2D WPKey_Brown;

	public Texture2D Pliers_Pink;

	public Texture2D Pliers_Purple;

	public Texture2D Pliers_Red;

	public Texture2D Pliers_Yellow;

	public Texture2D Pliers_Orange;

	public Texture2D Pliers_Green;

	public Texture2D Pliers_Blue;

	public Texture2D Pliers_Gray;

	public Texture2D Pliers_Brown;

	public Texture2D Wrench_Pink;

	public Texture2D Wrench_Purple;

	public Texture2D Wrench_Red;

	public Texture2D Wrench_Yellow;

	public Texture2D Wrench_Orange;

	public Texture2D Wrench_Green;

	public Texture2D Wrench_Blue;

	public Texture2D Wrench_Gray;

	public Texture2D Wrench_Brown;

	public bool GiveCoinBack;

	public TMP_Text ColorRarityText;

	public Tier[] tiers;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void UpdateRarityUI()
	{
	}

	public void AttemptInsertCoin()
	{
	}

	public bool IsTierFullyUnlocked(Tier tier)
	{
		return false;
	}

	public float AdjustedChance(Tier tier)
	{
		return 0f;
	}

	public float ActiveChance()
	{
		return 0f;
	}

	public void UnlockCertainSkin()
	{
	}

	public void ActivateItem(string itemName, string Color)
	{
	}

	public Texture GetTextureByColor(string color, string Type)
	{
		return null;
	}

	private IEnumerator TimerToyCapsule()
	{
		return null;
	}
}
