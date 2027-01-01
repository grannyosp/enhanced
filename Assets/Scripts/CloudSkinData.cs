using System;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class CloudSkinData
{
	public List<string> skinKeys;

	public CloudSkinData()
	{
		skinKeys = new List<string>();
	}
}
