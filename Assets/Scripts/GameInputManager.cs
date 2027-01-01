using UnityEngine;
using Granny2Enhanced.Input;

public class GameInputManager : MonoBehaviour
{
	public bool TouchedScreen;
	public static GameInputManager Instance;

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
