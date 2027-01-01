using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
	public Toggle ExtraLocks;
	public Toggle Vsync;
	public Toggle NM;
	public Toggle Music;
	public Toggle Dark;
	public Toggle Granny;
	public Toggle ImageEff;
	public Toggle ExTraps;
	public Toggle Smooth;
	public Toggle Slendrina;
	public Toggle Limping;
	public Toggle FlashLight;
	public Toggle Grandpa;
	public Toggle GrandpaWP;
	public Toggle GrannyWP;
	public Toggle Seed;
	public Toggle Extras;
	public Toggle MotionBlur;
	public Toggle DepthOfField;
	public Toggle ChaseEffect;
	public Toggle AmbientOcclusion;
	public Toggle Bloom;
	public Toggle Occlus;
	public Toggle ColorGrading;
	public Slider Quality;
	public Slider VersionControl;
	public Slider Difficulty;
	public Slider Volume;
	public Slider FOV;
	public Slider PresetS;
	public Slider Outlines;
	public TMP_Text Outine_Text;
	public TMP_Text Ver_Text;
	public TMP_Text Diff_Text;
	public TMP_Text Quality_Text;
	public TMP_Text Preset_Text;
	public TMP_Text FOV_Text;
	public GameObject MusicG;
	public AudioSource Sounds;
	public AudioClip SwitchToggle;
	public GameObject CamHallway;
	public GameObject CamBasement;
	public GameObject FirstP;
	public GameObject SecondP;
	public GameObject TipMenu;
	public bool SettingsSet;
	public VolumeProfile Profile;
	public VolumeProfile Profile2;
	public VolumeProfile Profile3;
	public MotionBlur MB;
	public ChromaticAberration CA;
	public DepthOfField DOF;
	public ColorAdjustments CG;
	public ColorAdjustments CG2;
	public ColorAdjustments CG3;
	public Vignette V;
	public Bloom B;
	public GameObject Box_Diff1;
	public GameObject Box_Diff2;
	public GameObject Box_Diff3;
	public GameObject Box_Diff4;
	public GameObject Box_Diff5;
	public GameObject GrannyP;
	public GameObject GrandpaP;
	public GameObject Came;
	public GameObject Shooty;
	public GameObject Bat;
	public GameObject Grenade;
	public GameObject SlendrinaMenu;
	public Material NormalSky;
	public Material NMSky;
	public GameObject NMFeatures;
	public AudioSource BuySound;
	public TMP_Text CoinAmount;
	public GameObject TextNotEnough;
	public GameObject Cam;
	public string PlayerPrefsTest;
	public Image BlackFade;
	public GameInputManager GINPUT;
	public Sprite[] OutlineExampleCount;
	public Image OutlineImageUI;
	public GameObject[] AllOptions;
	public GameObject TextDidntUnlockAnything;
	public bool AbleToTest;
	public GameObject MenuMusic;
	public GameObject MenuMusicNM;
	public GameObject SliderPreset;
	public GameObject SeedButton;
	public GameObject FlashLightObject;
	public ToggleOn_CertainColor TOCC;
	public float normalCGSaturation;
	public float normalCGContrast;
	public float grittyCGSaturation;
	public float grittyCGContrast;
	public GameObject textNoticeVERControl;

		public MainMenu() { normalCGSaturation = 15f; normalCGContrast = -15f; grittyCGSaturation = -35f; grittyCGContrast = -30f; }
		private bool preferencesDirty;
		private bool loading;
		private int appliedQuality = -1;
		private (Toggle control, string key)[] savedToggles;
		private (Slider control, string key)[] savedSliders;
		private void Start()
		{
			// The game quits if the input manager was stripped from the menu.
			LoadGame();
			if (BlackFade)
			{
				BlackFade.canvasRenderer.SetAlpha(1f);
				BlackFade.CrossFadeAlpha(0f, .4f, false);
			}
#if !UNITY_ANDROID
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
#endif
			SetObject(Cam, true);
			URPRenderHelpers.PrepareProfile(Profile);
			URPRenderHelpers.PrepareProfile(Profile2);
			URPRenderHelpers.PrepareProfile(Profile3);
			if (Profile)
			{
				Profile.TryGet(out MB); Profile.TryGet(out CA);
				Profile.TryGet(out V); Profile.TryGet(out B); Profile.TryGet(out DOF);
				Profile.TryGet(out CG);
			}
			if (Profile2) Profile2.TryGet(out CG2);
			if (Profile3) Profile3.TryGet(out CG3);
			if (V) { V.intensity.overrideState = true; V.intensity.value = 0; }
			if (CA) { CA.intensity.overrideState = true; CA.intensity.value = 0; }
			if (string.IsNullOrEmpty(PlayerPrefsTest)) PlayerPrefsTest = "Volume";
			float volume = PlayerPrefs.GetFloat(PlayerPrefsTest, 1f);
			if (Volume) { Volume.SetValueWithoutNotify(volume); Volume.onValueChanged.AddListener(SetVolume); }
			SetVolume(volume);
			UpdateDifficultyLimit();
			// First launch defaults.
			if (PlayerPrefs.GetInt("NewPlayerJoin") == 0)
			{
				foreach (string key in new[] { "NewPlayerJoin", "Diff", "Granny", "Grandpa", "Music", "FOV", "Limping", "RandomSeed", GameSettingsKeys.EffectImageEffects, GameSettingsKeys.EffectRealtimeLights }) Store(key, 1);
				Store("FlashL", 0); Store("Quality", 3); Store("SlendrinaEnemy", 0); Store("Extras", 0);
				PlayerPrefs.SetString("PrimaryInt_KEY", "R"); PlayerPrefs.SetString("SecondaryInt_KEY", "F");
				PlayerPrefs.SetString("Dropping_KEY", "Space"); PlayerPrefs.SetString("Crouch_KEY", "C"); PlayerPrefs.SetString("WP_KEY", "Mouse0");
			}
			if (PlayerPrefs.GetInt("NewPlayerJoinVC") == 0) { Store("NewPlayerJoinVC", 1); Store("CURVERSION", 2); }
			// Slendrina can only be picked once she has been unlocked.
			if (Slendrina && PlayerPrefs.GetInt("SlendrinaUnlock") == 1) Slendrina.gameObject.SetActive(true);
			savedToggles = new (Toggle, string)[] {
				(NM, "Textures"), (Smooth, "SmoothM"), (Limping, "Limping"), (Slendrina, "SlendrinaEnemy"),
				(Vsync, "V"), (Music, "Music"), (ExTraps, "MoreTraps"), (Extras, "Extras"), (MotionBlur, "EFFECT_MB"),
				(DepthOfField, "EFFECT_DOF"), (ChaseEffect, "EFFECT_CC"), (AmbientOcclusion, "EFFECT_AMB"),
				(Bloom, GameSettingsKeys.EffectBloom), (ImageEff, GameSettingsKeys.EffectImageEffects),
				(FlashLight, "FlashLightIsOn"), (Occlus, "OcclusionCullingOP"), (ColorGrading, "ColorGrade"),
				(Seed, "FlashL"), (GrannyWP, "GrannyWP"), (GrandpaWP, "GrandpaWP"),
				(Granny, "Granny"), (Grandpa, "Grandpa"), (Dark, "Dark"), (ExtraLocks, "EL") };
			savedSliders = new (Slider, string)[] {
				(Difficulty, "Diff"), (PresetS, "PresetChoosin"), (FOV, "FOV"), (Outlines, "Outlines"),
				(Quality, "Quality"), (VersionControl, "CURVERSION") };
			foreach (var setting in savedToggles) if (setting.control) setting.control.SetIsOnWithoutNotify(PlayerPrefs.GetInt(setting.key) == 1);
			foreach (var setting in savedSliders) if (setting.control) setting.control.SetValueWithoutNotify(PlayerPrefs.GetInt(setting.key));
			UpdateMenuSettings();
			FlushPreferences();
		}
		private static void SetObject(GameObject obj, bool active) { if (obj && obj.activeSelf != active) obj.SetActive(active); }
		private void Store(string key, int value)
		{ if (!PlayerPrefs.HasKey(key) || PlayerPrefs.GetInt(key) != value) { PlayerPrefs.SetInt(key, value); preferencesDirty = true; } }
		private void FlushPreferences() { if (preferencesDirty) { PlayerPrefs.Save(); preferencesDirty = false; } }
		private static int Value(Slider slider, int fallback = 0) { return slider ? Mathf.RoundToInt(slider.value) : fallback; }
		private static bool On(Toggle toggle) { return toggle && toggle.isOn; }
		// Impossible mode is unlocked by buying it.
		private void UpdateDifficultyLimit()
		{ if (Difficulty && PlayerPrefs.GetInt("IM_BOUGHT") == 1 && Difficulty.maxValue == 3) Difficulty.maxValue = 4; }
		private void Update()
		{
			if (savedToggles == null) return;
			UpdateDifficultyLimit();
			UpdateMenuSettings();
			FlushPreferences();
			// Keyboard Escape and developer shortcut disabled for Touch Controls.
			if (TOCC)
			{
				Toggle toggle = TOCC.GetComponent<Toggle>();
				if (toggle) TOCC.IsRainbow = toggle.isOn;
			}
		}
		private void UpdateMenuSettings()
		{
			bool uiToolkitActive = Granny2Enhanced.UI.MenuUIController.Instance != null;
			if (CoinAmount) CoinAmount.text = PlayerPrefs.GetFloat("Coins").ToString();
			// Extreme and Impossible force both enemies, extra locks and darkness.
			int difficulty = uiToolkitActive ? PlayerPrefs.GetInt("Diff", 1) : Value(Difficulty);
			bool forced = difficulty == 3 || difficulty == 4;
			if (forced && uiToolkitActive)
			{
				Store("Granny", 1); Store("Grandpa", 1); Store("EL", 1); Store("Dark", 1);
			}
			foreach (Toggle t in new[] { Granny, Grandpa, ExtraLocks, Dark })
			{
				if (!t) continue;
				t.interactable = !forced;
				if (forced) t.SetIsOnWithoutNotify(true);
			}
			int version = uiToolkitActive ? PlayerPrefs.GetInt("CURVERSION", 2) : Value(VersionControl);
			if (Extras)
			{
				// Extras only exist in the latest version.
				Extras.interactable = version == 2;
				if (version != 2) Extras.SetIsOnWithoutNotify(false);
			}
			// Only push legacy uGUI control values into PlayerPrefs when UI Toolkit MenuUIController is NOT active.
			// Otherwise the hidden legacy toggles would overwrite PlayerPrefs every frame (wiping Granny/Grandpa selections!).
			if (!uiToolkitActive)
			{
				foreach (var setting in savedToggles) if (setting.control) Store(setting.key, setting.control.isOn ? 1 : 0);
				foreach (var setting in savedSliders) if (setting.control) Store(setting.key, Value(setting.control));
			}
			int outline = uiToolkitActive ? PlayerPrefs.GetInt("Outlines", 0) : Value(Outlines);
			string[] colors = { "off", "yellow", "orange", "red", "magenta", "purple", "blue", "cyan", "green", "lime", "black" };
			if (Outine_Text && outline >= 0 && outline < colors.Length) Outine_Text.text = "Outlines (" + colors[outline] + ")";
			if (OutlineImageUI && OutlineExampleCount != null && outline >= 0 && outline < OutlineExampleCount.Length)
				OutlineImageUI.sprite = OutlineExampleCount[outline];
			int preset = uiToolkitActive ? PlayerPrefs.GetInt("PresetChoosin", 0) : Value(PresetS);
			if (Preset_Text) Preset_Text.text = preset == 0 ? "Item Preset Chooser (in order)" : preset == 1 ? "Item Preset Chooser (random)" : "Item Preset Chooser (" + (preset - 1) + ")";
			int fov = uiToolkitActive ? PlayerPrefs.GetInt("FOV", 1) : Value(FOV);
			if (FOV_Text) FOV_Text.text = fov == 1 ? "Field of view (65f - Default)" : "Field of view (" + (60 + fov * 5) + "f)";
			bool seeded = uiToolkitActive ? PlayerPrefs.GetInt("FlashL", 0) == 1 : On(Seed);
			SetObject(SeedButton, seeded); SetObject(SliderPreset, !seeded);
			bool slendrinaOn = uiToolkitActive ? PlayerPrefs.GetInt("SlendrinaEnemy", 0) == 1 : On(Slendrina);
			SetObject(SlendrinaMenu, slendrinaOn);
			bool nightmare = uiToolkitActive ? PlayerPrefs.GetInt("Textures", 0) == 1 : On(NM);
			RenderSettings.skybox = nightmare ? NMSky : NormalSky;
			SetObject(MenuMusicNM, nightmare); SetObject(MenuMusic, !nightmare); SetObject(NMFeatures, nightmare);
			string[] names = { "Easy", "Normal", "Hard", "Extreme", "Impossible" };
			if (Diff_Text && difficulty >= 0 && difficulty < names.Length) Diff_Text.text = "Difficulty - " + names[difficulty];
			GameObject[] boxes = { Box_Diff1, Box_Diff2, Box_Diff3, Box_Diff4, Box_Diff5 };
			for (int i = 0; i < boxes.Length; i++) SetObject(boxes[i], i == difficulty);
			bool grannyOn = uiToolkitActive ? PlayerPrefs.GetInt("Granny", 1) == 1 : On(Granny);
			bool grandpaOn = uiToolkitActive ? PlayerPrefs.GetInt("Grandpa", 1) == 1 : On(Grandpa);
			SetObject(GrannyP, grannyOn); SetObject(GrandpaP, grandpaOn);
			bool darkOn = uiToolkitActive ? PlayerPrefs.GetInt("Dark", 0) == 1 : On(Dark);
			RenderSettings.fog = darkOn;
			int quality = Mathf.Clamp(uiToolkitActive ? PlayerPrefs.GetInt("Quality", 3) : Value(Quality, 3), 0, Mathf.Max(0, QualitySettings.names.Length - 1));
			string[] qualityNames = { "very low", "low", "medium", "high" };
			if (Quality_Text && quality < qualityNames.Length) Quality_Text.text = "Texture quality (" + qualityNames[quality] + ")";
			bool masterEffects = uiToolkitActive ? GameSettingsKeys.GetBool(GameSettingsKeys.EffectImageEffects, true) : (ImageEff ? On(ImageEff) : GameSettingsKeys.GetBool(GameSettingsKeys.EffectImageEffects, true));
			bool aoOn = masterEffects && (uiToolkitActive ? PlayerPrefs.GetInt("EFFECT_AMB", 0) == 1 : On(AmbientOcclusion));
			if (quality != appliedQuality) { QualitySettings.SetQualityLevel(quality); appliedQuality = quality; URPRenderHelpers.SetSSAOEnabled(aoOn); }
#if !UNITY_ANDROID
			QualitySettings.vSyncCount = (uiToolkitActive ? PlayerPrefs.GetInt("V", 0) == 1 : On(Vsync)) ? 1 : 0;
#else
			Application.targetFrameRate = 60;
#endif
			if (PlayerPrefs.GetInt("VerControlUNLOCKED") == 1) SetObject(textNoticeVERControl, true);
			// Weapon previews: Granny's bat or grenade, Grandpa's cane or shotgun.
			bool grannyWp = uiToolkitActive ? PlayerPrefs.GetInt("GrannyWP", 0) == 1 : On(GrannyWP);
			bool grandpaWp = uiToolkitActive ? PlayerPrefs.GetInt("GrandpaWP", 0) == 1 : On(GrandpaWP);
			SetObject(Bat, !grannyWp); SetObject(Grenade, grannyWp);
			SetObject(Came, !grandpaWp); SetObject(Shooty, grandpaWp);
			bool musicOn = uiToolkitActive ? PlayerPrefs.GetInt("Music", 1) == 1 : On(Music);
			SetObject(MusicG, musicOn);
			bool flashOn = uiToolkitActive ? PlayerPrefs.GetInt("FlashLightIsOn", 0) == 1 : On(FlashLight);
			SetObject(FlashLightObject, flashOn);
			URPRenderHelpers.SetSSAOEnabled(aoOn);
			URPRenderHelpers.ApplyRealtimeLights(GameSettingsKeys.GetBool(GameSettingsKeys.EffectRealtimeLights, true));
			foreach (VolumeProfile profile in new[] { Profile, Profile2, Profile3 })
			{
				URPRenderHelpers.ApplyImageEffects(profile, resetChaseIntensity: true, normalCGSaturation, normalCGContrast, grittyCGSaturation, grittyCGContrast);
			}
			string[] versions = { "0.8", "1.0", "1.1" };
			if (Ver_Text && version >= 0 && version < versions.Length) Ver_Text.text = "Game Version (" + versions[version] + ")";
		}
		private void SetVolume(float volume) { AudioListener.volume = volume; PlayerPrefs.SetFloat(PlayerPrefsTest, volume); }
		public void OnClickSound() { if (Sounds) Sounds.PlayOneShot(SwitchToggle); }
		public void OnClickPlay() { SettingsSet = true; }
		public void BackToFirstPart()
		{
			SetObject(FirstP, true);
			SetObject(SecondP, false);
		}
		public void PlayLoad()
		{
			if (loading) return;
			loading = true;
#if !UNITY_ANDROID
			Cursor.visible = false;
#endif
			SettingsSet = false;
			FlushPreferences();
			StartCoroutine(Timerloading());
		}
		private IEnumerator Timerloading()
		{
			yield return new WaitForSeconds(3.5f);
			SceneManager.LoadScene("Scene");
		}
		public void OnApplicationQuit() { PlayerPrefs.Save(); Application.Quit(); }
		public void LoadGame()
		{
			if (!GINPUT || !GINPUT.gameObject.activeSelf || !GINPUT.enabled) Application.Quit();
		}
}
