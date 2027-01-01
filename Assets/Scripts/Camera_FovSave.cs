using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Camera_FovSave : MonoBehaviour
{
	private void Start()
	{
		var cam = GetComponent<Camera>();
		if (cam != null)
		{
			cam.fieldOfView = GameSettingsKeys.GetFovDegrees();
			if (!GameSettingsKeys.GetBool(GameSettingsKeys.OcclusionCulling, false))
				cam.useOcclusionCulling = false;
		}
		UnityEngine.Object.Destroy(GetComponent<Camera_FovSave>());
	}
}
