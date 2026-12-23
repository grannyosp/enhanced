using UnityEngine;
using Granny2Enhanced.Input;

// Ported from Annotated-Pseudocode/GameInputManager.c (Granny 2 Enhanced).
// Bootstraps the new Input System manager without Steamworks checks.
public partial class GameInputManager
{
	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		InputAssetManager.EnsureInstance();
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnApplicationQuit()
	{
	}
}
