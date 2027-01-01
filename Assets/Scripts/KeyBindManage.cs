using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using System;
using Granny2Enhanced.Input;

public class KeyBindManage : MonoBehaviour
{
	[Header("KeyCodes Interactions")]
	public GameObject PrimaryB;
	public GameObject SecondaryB;
	public GameObject DropB;
	public GameObject CrouchB;
	public GameObject ShootB;
	[Header("Key Codes")]
	public KeyCode PrimaryInteraction;
	public KeyCode SecondaryInteraction;
	public KeyCode Dropping;
	public KeyCode Crouching;
	public KeyCode Shooting;
	[Header("Variables")]
	public float CurrentKeyBindTab;
	public List<KeyCode> allowedKeys;
	public bool WaitingForKey;
	public KeyCode NewKey;
	[Header("Others")]
	public GameObject KeyBindMenu;
	public Button RebindPrimaryB;
	public Button RebindSecondaryB;
	public Button RebindDropB;
	public Button RebindCrouchB;
	public Button RebindShootB;
	public GameObject PressEnterText;
	public Button[] BackButton;
	[Header("Scripts")]
	public PickRay PickRay;
	public DoorRay DoorRay;
	public CrouchHolder CrouchHolder;
	public RayRemoveTraps BearRay;
	[Header("TextsKeys")]
	public TMP_Text PrimaryText;
	public TMP_Text SecondaryText;
	public TMP_Text DropText;
	public TMP_Text CrouchText;
	public TMP_Text ShootText;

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
			PickRay.MainInteract = GameSettingsKeys.GetKeyCode(BindingKeys[0], KeyCode.R);
			PickRay.DropKey = GameSettingsKeys.GetKeyCode(BindingKeys[2], KeyCode.Space);
			PickRay.ShootKey = GameSettingsKeys.GetKeyCode(BindingKeys[4], KeyCode.Mouse0);
		}
		if (DoorRay != null) DoorRay.InteractKey = GameSettingsKeys.GetKeyCode(BindingKeys[0], KeyCode.R);
		if (BearRay != null) BearRay.KeyInteract = GameSettingsKeys.GetKeyCode(BindingKeys[1], KeyCode.F);
		if (CrouchHolder != null) CrouchHolder.CrouchKey = GameSettingsKeys.GetKeyCode(BindingKeys[3], KeyCode.C);
	}

	private static string DefaultDisplayForSlot(int slot)
	{
		return slot switch
		{
			0 => "R",
			1 => "F",
			2 => "Space",
			3 => "C",
			4 => "LMB",
			_ => "R"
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
