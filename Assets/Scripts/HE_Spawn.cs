using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HE_Spawn : MonoBehaviour
{
	public bool Floor1;
	public bool Floor2;

	public void EnterF1()
	{
		Floor1 = true;
		Floor2 = false;
	}

	public void EnterF2()
	{
		Floor1 = false;
		Floor2 = true;
	}
}
