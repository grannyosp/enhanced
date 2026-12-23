using System;
using TMPro;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using Granny2Enhanced.Input;

// Ported & upgraded to Unity New Input System + InputAssetManager (from Granny 3 Evolved).
public partial class KeyBindManage
{
	private static readonly string[] BindingKeys = { "PrimaryInt_KEY", "SecondaryInt_KEY", "Dropping_KEY", "Crouch_KEY", "WP_KEY" };
	private static readonly string[] DefaultControlPaths =
	{
		"<Keyboard>/e",
		"<Keyboard>/f",
		"<Keyboard>/space",
		"<Keyboard>/c",
		"<Mouse>/leftButton"
	};

	private string _pendingControlPath;
	private string _pendingDisplayName;

	private void Start() { LoadBindings(); }

	private void LoadBindings()
	{
		var input = InputAssetManager.Instance;
		TMP_Text[] labels = Labels();
		for (int i = 0; i < 5; i++)
		{
			string display = input != null ? input.GetSlotDisplayName(i) : DefaultDisplayForSlot(i);
			if (labels[i] != null) labels[i].text = display;
		}
		if (PickRay != null)
		{
			PickRay.MainInteract = GameSettingsKeys.GetKeyCode(BindingKeys[0], KeyCode.E);
			PickRay.DropKey = GameSettingsKeys.GetKeyCode(BindingKeys[2], KeyCode.Space);
			PickRay.ShootKey = GameSettingsKeys.GetKeyCode(BindingKeys[4], KeyCode.Mouse0);
		}
		if (DoorRay != null) DoorRay.InteractKey = GameSettingsKeys.GetKeyCode(BindingKeys[0], KeyCode.E);
		if (BearRay != null) BearRay.KeyInteract = GameSettingsKeys.GetKeyCode(BindingKeys[1], KeyCode.F);
		if (CrouchHolder != null) CrouchHolder.CrouchKey = GameSettingsKeys.GetKeyCode(BindingKeys[3], KeyCode.C);
	}

	private static string DefaultDisplayForSlot(int slot)
	{
		return slot switch
		{
			0 => "E",
			1 => "F",
			2 => "Space",
			3 => "C",
			4 => "LMB",
			_ => "E"
		};
	}

	private void Update()
	{
		GameObject[] tabs = { PrimaryB, SecondaryB, DropB, CrouchB, ShootB };
		int current = Mathf.Clamp(Mathf.RoundToInt(CurrentKeyBindTab), 0, 4);
		for (int i = 0; i < tabs.Length; i++)
			if (tabs[i] != null && tabs[i].activeSelf != (i == current))
				tabs[i].SetActive(i == current);

		if (WaitingForKey)
			DetectKeyPress();
	}

	public void StartRebind(int i)
	{
		if (WaitingForKey) return;
		CurrentKeyBindTab = Mathf.Clamp(i, 0, 4);
		WaitingForKey = true;
		NewKey = KeyCode.None;
		_pendingControlPath = string.Empty;
		_pendingDisplayName = string.Empty;
		SetBackButtons(false);
		var label = Labels()[Mathf.Clamp(Mathf.RoundToInt(CurrentKeyBindTab), 0, 4)];
		if (label != null) label.text = "Press a key...";
	}

	public void DetectKeyPress()
	{
#if ENABLE_INPUT_SYSTEM
		var kb = Keyboard.current;
		if (kb != null)
		{
			if (kb.escapeKey.wasPressedThisFrame)
			{
				CancelRebind();
				return;
			}
			if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
			{
				ConfirmNewKey();
				return;
			}
		}

		if (InputAssetManager.TryGetPressedBindableControl(out string path, out string display))
		{
			_pendingControlPath = path;
			_pendingDisplayName = display;
			if (PressEnterText != null) PressEnterText.SetActive(true);
			var label = Labels()[Mathf.Clamp(Mathf.RoundToInt(CurrentKeyBindTab), 0, 4)];
			if (label != null) label.text = display;
		}
#endif
	}

	public void CancelRebind()
	{
		WaitingForKey = false;
		_pendingControlPath = string.Empty;
		_pendingDisplayName = string.Empty;
		if (PressEnterText != null) PressEnterText.SetActive(false);
		LoadBindings();
		SetBackButtons(true);
	}

	public void ConfirmNewKey()
	{
		WaitingForKey = false;
		int current = Mathf.Clamp(Mathf.RoundToInt(CurrentKeyBindTab), 0, 4);
		if (!string.IsNullOrEmpty(_pendingControlPath))
		{
			InputAssetManager.Instance.SetSlotBinding(current, _pendingControlPath);
			PlayerPrefs.SetString(BindingKeys[current], _pendingDisplayName);
			PlayerPrefs.Save();
		}
		else if (current < DefaultControlPaths.Length)
		{
			InputAssetManager.Instance.SetSlotBinding(current, DefaultControlPaths[current]);
		}
		_pendingControlPath = string.Empty;
		_pendingDisplayName = string.Empty;
		LoadBindings();
		SetBackButtons(true);
		if (PressEnterText != null) PressEnterText.SetActive(false);
	}

	public void BackOrNextTab(int i)
	{
		CurrentKeyBindTab += i == 0 ? -1f : 1f;
		if (CurrentKeyBindTab > 4f) CurrentKeyBindTab = 0f;
		else if (CurrentKeyBindTab < 0f) CurrentKeyBindTab = 4f;
	}

	private TMP_Text[] Labels() { return new[] { PrimaryText, SecondaryText, DropText, CrouchText, ShootText }; }
	private void SetBackButtons(bool enabled) { if (BackButton != null) foreach (var button in BackButton) if (button != null) button.interactable = enabled; }
}
