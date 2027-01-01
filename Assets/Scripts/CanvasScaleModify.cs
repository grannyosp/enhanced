using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class CanvasScaleModify : MonoBehaviour
{
	public CanvasScaler CS;
	public float ultrawideAspect;

	public CanvasScaleModify()
	{
		ultrawideAspect = 2f;
	}

	private void Awake()
	{
		CS.matchWidthOrHeight = (float)Screen.width / (float)Screen.height < ultrawideAspect ? 0f : 1f;
	}
}
