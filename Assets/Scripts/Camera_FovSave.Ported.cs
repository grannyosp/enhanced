using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/Camera_FovSave.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny Legacy port).
public partial class Camera_FovSave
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
