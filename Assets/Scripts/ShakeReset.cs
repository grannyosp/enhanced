using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ShakeReset : MonoBehaviour
{
	public void ResetLogic()
	{
		transform.localEulerAngles = Vector3.zero;
	}
}
