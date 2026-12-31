using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Granny2Enhanced.UI
{
    public class MenuUIController : MonoBehaviour
    {
        public static MenuUIController Instance { get; private set; }

        [Header("UI Toolkit Document")]
        public UIDocument uiDocument;

        private VisualElement _root;
        private VisualElement _logoContainer;
        private VisualElement _firstPart;
        private VisualElement _secondPart;
        private VisualElement _partVisuals;
        private VisualElement _loadItUpPart;
        private VisualElement _thirdPart;
        private VisualElement _shopPanel;
        private VisualElement _shopItemSkins;
        private VisualElement _inventorySkins;
        private VisualElement _proMenu;
        private VisualElement _gameJoltModal;
        private VisualElement _blackFade;

        // Options widgets
        private Toggle _optSlendrina, _optGranny, _optGrandpa, _optMusic, _optSmooth;
        private Toggle _optDark, _optExtraLocks, _optFlashLight, _optExTraps, _optGrandpaWP;
        private Toggle _optNM, _optGrannyWP, _optSeed, _optExtras, _optRandomSeed;
        private Slider _diffSlider, _volumeSlider, _versionSlider, _presetSlider;
        private Label _diffText, _verText, _presetText, _diffBoxTitle, _diffBoxDesc;
        private Label _nothingUnlockedText, _optionsTooltip, _saveEnterSeed;
        private VisualElement _versionContainer, _presetContainer, _seedStuff;
        private VisualElement _wrapGrannyWP, _wrapGrandpaWP, _wrapExTraps, _wrapSeed, _wrapExtras;
        private TextField _seedInput;

        // Visuals widgets
        private Slider _outlineSlider, _fovSlider, _qualitySlider;
        private Label _outlineText, _fovText, _qualityText, _visualsTooltip;
        private VisualElement _outlinePreview;
        private Toggle _optFog, _optShowFps, _optVisualsNM, _optVsync, _optLimping, _optRealtimeLights, _optImageEffects;
        private Toggle _optColorGrading, _optMotionBlur, _optDOF, _optChaseEffect, _optAO, _optBloom, _optOcclu;

        // Shop / Achievements / Gacha
        private Label _loadingText, _coinCountText, _capsuleCoinCountText, _shopCounterText, _notEnoughCoinsText, _capsuleNotEnoughCoinsText;
        private VisualElement _shopList1, _shopList2, _shopList3;
        private Button _shopArrowBack, _shopArrowNext;
        private VisualElement _coverGrannyWP, _coverExtras, _coverSeed, _coverNM, _coverIMP, _coverVer;
        private VisualElement _coverGrandpaWP, _coverExTraps, _coverSlendrina;
        private VisualElement _achievementsContainer;
        private Label _proCounterText, _gjNameLabel;
        private Button _proArrowBack, _proArrowNext;

        private bool _uiBound;
        private int _shopPage = 1;
        private int _achPage = 1;

        private MainMenu _mainMenuRef;
        private CounterShop _counterShopRef;
        private CounterPro _counterProRef;
        private ColorToyCapsule _capsuleRef;
        private Menu_Seed _seedRef;
        private GameJoltMenu _gameJoltRef;

        private struct AchievementEntry
        {
            public string PrefKey;
            public string Title;
            public string Description;
            public string IconName;
        }

        // Page 1 matches Assets/reference.png exactly (11 cards + bottom-left spacer for BACK button).
        // Page 2 holds the remaining 11 achievements using the same 3-column layout.
        private static readonly AchievementEntry[] AllAchievements =
        {
            // Page 1 (exact reference.png layout & order)
            new AchievementEntry { PrefKey = "HARD_ESC", Title = "Quite good at it", Description = "escape on hard for the first time", IconName = "Ach_2" },
            new AchievementEntry { PrefKey = "HARD_Both", Title = "Hardly both of them", Description = "escape on hard with both grandparents", IconName = "Ach_3" },
            new AchievementEntry { PrefKey = "AllRoutes", Title = "Impressive", Description = "escape with all escape routes unlocked", IconName = "Ach_4" },
            new AchievementEntry { PrefKey = "EX_ESC", Title = "Conquer", Description = "escape on extreme for the first time", IconName = "Ach_5" },
            new AchievementEntry { PrefKey = "EX_HELI", Title = "Prideful Flight", Description = "escape on extreme with the helicopter", IconName = "Ach_6" },
            new AchievementEntry { PrefKey = "EX_BOAT", Title = "Splash", Description = "escape on extreme with the boat", IconName = "Ach_7" },
            new AchievementEntry { PrefKey = "EX_NoDying", Title = "Leave them shocked", Description = "escape on extreme without dying", IconName = "Ach_8" },
            new AchievementEntry { PrefKey = "IM_ESC", Title = "Not impossible", Description = "escape on impossible for the first time", IconName = "Ach_9" },
            new AchievementEntry { PrefKey = "IM_NoDying", Title = "Devastating blow", Description = "escape on impossible without dying", IconName = "Ach_10" },
            new AchievementEntry { PrefKey = "IM_Seeds", Title = "Random selection", Description = "escape on impossible with the seed system on", IconName = "Ach_11" },
            new AchievementEntry { PrefKey = "IM_AllRoutes", Title = "Retirement", Description = "escape on impossible with all escape routes unlocked", IconName = "Ach_12" },
            // Page 2 (additional 11 achievements)
            new AchievementEntry { PrefKey = "EX_DOOR", Title = "Front Door", Description = "escape on extreme through the door", IconName = "Ach_EXDoor" },
            new AchievementEntry { PrefKey = "EX_CART", Title = "Mineshaft", Description = "escape on extreme with the cart", IconName = "Ach_EXCart" },
            new AchievementEntry { PrefKey = "EX_Grenades", Title = "Boom!", Description = "escape on extreme with Granny's grenades", IconName = "Ach_EXGrenades" },
            new AchievementEntry { PrefKey = "EX_Baby", Title = "Babysitter", Description = "feed the baby 20 times on extreme", IconName = "Ach_EXBaby" },
            new AchievementEntry { PrefKey = "EX_NoKilling", Title = "Pacifist", Description = "escape on extreme without killing anyone", IconName = "Ach_NoKills" },
            new AchievementEntry { PrefKey = "EX_NoMaiden", Title = "Iron Will", Description = "escape on extreme without the Iron Maiden", IconName = "Ach_NoMaiden" },
            new AchievementEntry { PrefKey = "EX_AllRoutesExtras", Title = "Overachiever", Description = "all escape routes on extreme (extras)", IconName = "Ach_AllExtras" },
            new AchievementEntry { PrefKey = "IM_DOOR", Title = "Locked Out", Description = "escape on impossible through the door", IconName = "Ach_IMDoor" },
            new AchievementEntry { PrefKey = "IM_BOAT", Title = "Dark Waters", Description = "escape on impossible with the boat", IconName = "Ach_IMBoat" },
            new AchievementEntry { PrefKey = "IM_HELI", Title = "Storm Chaser", Description = "escape on impossible with the helicopter", IconName = "Ach_IMHeli" },
            new AchievementEntry { PrefKey = "IM_CART", Title = "Deep Shaft", Description = "escape on impossible with the cart", IconName = "Ach_IMCart" },
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInstall()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryInstallForScene(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryInstallForScene(scene);
        }

        private static void TryInstallForScene(Scene scene)
        {
            if (scene.name != "Menu") return;
            if (Instance != null) return;
            var existing = FindFirstObjectByType<MenuUIController>(FindObjectsInactive.Include);
            if (existing != null) return;
            var go = new GameObject("MenuUIController_UIToolkit");
            go.AddComponent<MenuUIController>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            EnsureDocument();
        }

        private void OnEnable()
        {
            EnsureDocument();
            BindUI();
            SuppressLegacyMenuCanvases();
            Granny2Enhanced.Input.InputAssetManager.Instance.EnsureInputSystemUIModule();
        }

        private void OnDisable()
        {
            ReleaseLingeringPointerCaptures();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                ReleaseLingeringPointerCaptures();
        }

        private void OnDestroy()
        {
            ReleaseLingeringPointerCaptures();
            if (Instance == this) Instance = null;
        }

        private void ReleaseLingeringPointerCaptures()
        {
            var panel = _root?.panel;
            if (panel == null) return;
            if (panel.GetCapturingElement(PointerId.mousePointerId) != null)
                panel.ReleasePointer(PointerId.mousePointerId);
            for (int i = 0; i < PointerId.touchPointerCount; i++)
            {
                int id = PointerId.touchPointerIdBase + i;
                if (panel.GetCapturingElement(id) != null)
                    panel.ReleasePointer(id);
            }
        }

        private void SchedulePointerCaptureCleanup()
        {
            if (_root?.schedule != null)
                _root.schedule.Execute(ReleaseLingeringPointerCaptures);
            else
                ReleaseLingeringPointerCaptures();
        }

        private void EnsureDocument()
        {
            if (uiDocument == null) uiDocument = GetComponent<UIDocument>();
            if (uiDocument == null) uiDocument = gameObject.AddComponent<UIDocument>();
            uiDocument.sortingOrder = 100;
            if (uiDocument.panelSettings == null)
            {
                var ps = Resources.Load<PanelSettings>("UI/OSPPanelSettings");
                if (ps != null) uiDocument.panelSettings = ps;
            }
            if (uiDocument.visualTreeAsset == null)
            {
                var vta = Resources.Load<VisualTreeAsset>("UI/Layouts/MainMenu");
                if (vta != null) uiDocument.visualTreeAsset = vta;
            }
        }

        private void SuppressLegacyMenuCanvases()
        {
            var canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var c in canvases)
            {
                if (c == null || c.renderMode == RenderMode.WorldSpace) continue;
                var cg = c.GetComponent<CanvasGroup>();
                if (cg == null) cg = c.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
                cg.blocksRaycasts = false;
                cg.interactable = false;
            }
        }

        private void CacheSceneRefs()
        {
            if (_mainMenuRef == null) _mainMenuRef = FindFirstObjectByType<MainMenu>(FindObjectsInactive.Include);
            if (_counterShopRef == null) _counterShopRef = FindFirstObjectByType<CounterShop>(FindObjectsInactive.Include);
            if (_counterProRef == null) _counterProRef = FindFirstObjectByType<CounterPro>(FindObjectsInactive.Include);
            if (_capsuleRef == null) _capsuleRef = FindFirstObjectByType<ColorToyCapsule>(FindObjectsInactive.Include);
            if (_seedRef == null) _seedRef = FindFirstObjectByType<Menu_Seed>(FindObjectsInactive.Include);
            if (_gameJoltRef == null) _gameJoltRef = FindFirstObjectByType<GameJoltMenu>(FindObjectsInactive.Include);
        }

        public void BindUI()
        {
            if (uiDocument == null) return;
            _root = uiDocument.rootVisualElement;
            if (_root == null || _uiBound) return;
            _uiBound = true;

            CacheSceneRefs();

            _logoContainer = _root.Q<VisualElement>("GrannyLogoChapterTwo");
            _firstPart = _root.Q<VisualElement>("FirstPart");
            _secondPart = _root.Q<VisualElement>("SecondPart");
            _partVisuals = _root.Q<VisualElement>("PartVisuals");
            _loadItUpPart = _root.Q<VisualElement>("LoadItUpPart");
            _thirdPart = _root.Q<VisualElement>("ThirdPart");
            _shopPanel = _root.Q<VisualElement>("Shop");
            _shopItemSkins = _root.Q<VisualElement>("ShopItemSkins");
            _inventorySkins = _root.Q<VisualElement>("InventorySkins");
            _proMenu = _root.Q<VisualElement>("ProMenu");
            _gameJoltModal = _root.Q<VisualElement>("GameJoltModal");
            _blackFade = _root.Q<VisualElement>("BlackFade");

            // Hide evolved-only "3" tree behind logo
            SetVisible(_root.Q<VisualElement>("GrannyTree"), false);

            // FirstPart buttons
            RegisterClick("PlayB", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_secondPart, false); RefreshOptionsUI(); });
            RegisterClick("QuitB", () => { _mainMenuRef?.OnClickSound(); _mainMenuRef?.OnApplicationQuit(); });
            RegisterClick("ShopB", OpenShop);
            var proBtn = _root.Q<Button>("Pro");
            if (proBtn != null)
            {
                proBtn.SetEnabled(true);
                proBtn.pickingMode = PickingMode.Position;
                proBtn.BringToFront();
            }
            RegisterClick("Pro", OpenAchievements);
            RegisterClick("GameJolt", OpenGameJoltModal);

            // Options bindings
            _optSlendrina = _root.Q<Toggle>("Option_Slendrina");
            _optGranny = _root.Q<Toggle>("Option_Granny");
            _optGrandpa = _root.Q<Toggle>("Option_Grandpa");
            _optMusic = _root.Q<Toggle>("Option_Music");
            _optSmooth = _root.Q<Toggle>("Option_SmoothM");
            _optDark = _root.Q<Toggle>("Option_Dark");
            _optExtraLocks = _root.Q<Toggle>("Option_ExtraLocks");
            _optFlashLight = _root.Q<Toggle>("Option_FlashLight");
            _optExTraps = _root.Q<Toggle>("Option_ExTraps");
            _optGrandpaWP = _root.Q<Toggle>("Option_GrandpaWP");
            _optNM = _root.Q<Toggle>("Option_NM");
            _optGrannyWP = _root.Q<Toggle>("Option_GrannyWP");
            _optSeed = _root.Q<Toggle>("Option_VarietyItems");
            _optExtras = _root.Q<Toggle>("Option_Extras");
            _optRandomSeed = _root.Q<Toggle>("Option_RandomSeed");

            _wrapGrannyWP = _root.Q<VisualElement>("Wrap_GrannyWP");
            _wrapGrandpaWP = _root.Q<VisualElement>("Wrap_GrandpaWP");
            _wrapExTraps = _root.Q<VisualElement>("Wrap_ExTraps");
            _wrapSeed = _root.Q<VisualElement>("Wrap_Seed");
            _wrapExtras = _root.Q<VisualElement>("Wrap_Extras");

            _diffSlider = _root.Q<Slider>("DiffSlider");
            _volumeSlider = _root.Q<Slider>("VolumeSlider");
            _versionSlider = _root.Q<Slider>("VersionSlider");
            _presetSlider = _root.Q<Slider>("PresetSlider");
            _diffText = _root.Q<Label>("Diff_Text");
            _verText = _root.Q<Label>("Ver_Text");
            _presetText = _root.Q<Label>("Preset_Text");
            _diffBoxTitle = _root.Q<Label>("DiffBoxTitle");
            _diffBoxDesc = _root.Q<Label>("DiffBoxDesc");
            _nothingUnlockedText = _root.Q<Label>("NothingUnlockedText");
            _optionsTooltip = _root.Q<Label>("OptionsTooltip");
            _saveEnterSeed = _root.Q<Label>("SaveEnterSeed");
            _versionContainer = _root.Q<VisualElement>("VersionSliderContainer");
            _presetContainer = _root.Q<VisualElement>("PresetSliderContainer");
            _seedStuff = _root.Q<VisualElement>("SeedSystemStuff");
            _seedInput = _root.Q<TextField>("TypeSeed");

            BindIntToggle(_optSlendrina, GameSettingsKeys.SlendrinaEnabled, false);
            BindIntToggle(_optGranny, GameSettingsKeys.GrannyEnabled, true);
            BindIntToggle(_optGrandpa, GameSettingsKeys.GrandpaEnabled, true);
            BindIntToggle(_optMusic, GameSettingsKeys.MusicEnabled, true);
            BindIntToggle(_optSmooth, GameSettingsKeys.SmoothMovement, true);
            BindIntToggle(_optDark, GameSettingsKeys.DarkMode, false);
            BindIntToggle(_optExtraLocks, GameSettingsKeys.ExtraLocks, false);
            BindIntToggle(_optFlashLight, GameSettingsKeys.FlashLightEnabled, false);
            BindIntToggle(_optExTraps, GameSettingsKeys.ExtraTraps, false);
            BindIntToggle(_optGrandpaWP, GameSettingsKeys.GrandpaWeapon, false);
            BindIntToggle(_optNM, GameSettingsKeys.NightmareMode, false);
            if (_optNM != null)
                _optNM.RegisterValueChangedCallback(evt => _optVisualsNM?.SetValueWithoutNotify(evt.newValue));
            BindIntToggle(_optGrannyWP, GameSettingsKeys.GrannyWeapon, false);
            BindIntToggle(_optSeed, GameSettingsKeys.SeedSystemEnabled, false);
            BindIntToggle(_optExtras, GameSettingsKeys.ExtrasEnabled, false);
            BindIntToggle(_optRandomSeed, GameSettingsKeys.RandomSeed, true);

            if (_diffSlider != null)
            {
                _diffSlider.RegisterValueChangedCallback(evt =>
                {
                    int d = Mathf.RoundToInt(evt.newValue);
                    PlayerPrefs.SetInt(GameSettingsKeys.Difficulty, d);
                    PlayerPrefs.Save();
                    if (_mainMenuRef != null && _mainMenuRef.Difficulty != null) _mainMenuRef.Difficulty.SetValueWithoutNotify(d);
                    UpdateDifficultyText(d);
                });
            }
            if (_volumeSlider != null)
            {
                _volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(GameSettingsKeys.Volume, 1f));
                _volumeSlider.RegisterValueChangedCallback(evt =>
                {
                    PlayerPrefs.SetFloat(GameSettingsKeys.Volume, evt.newValue);
                    AudioListener.volume = evt.newValue;
                    if (_mainMenuRef != null && _mainMenuRef.Volume != null) _mainMenuRef.Volume.SetValueWithoutNotify(evt.newValue);
                });
            }
            if (_versionSlider != null)
            {
                _versionSlider.RegisterValueChangedCallback(evt =>
                {
                    int v = Mathf.RoundToInt(evt.newValue);
                    PlayerPrefs.SetInt(GameSettingsKeys.GameVersion, v);
                    PlayerPrefs.Save();
                    string[] labels = { "Game Version (0.8)", "Game Version (1.0)", "Game Version (1.1)" };
                    if (_verText != null) _verText.text = labels[Mathf.Clamp(v, 0, 2)];
                });
            }
            if (_presetSlider != null)
            {
                _presetSlider.highValue = 5;
                _presetSlider.RegisterValueChangedCallback(evt =>
                {
                    int p = Mathf.RoundToInt(evt.newValue);
                    PlayerPrefs.SetInt(GameSettingsKeys.Preset, p);
                    PlayerPrefs.Save();
                    if (_presetText != null) _presetText.text = $"Item Preset Chooser ({p + 1})";
                });
            }

            RegisterClick("Visuals", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_partVisuals, false); RefreshVisualsUI(); });
            RegisterClick("OptionsBackB", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_firstPart, true); });
            RegisterClick("ContinueB", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_loadItUpPart, false); });
            RegisterClick("VisualsBackB", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_secondPart, false); });
            RegisterClick("TipsBackB", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_secondPart, false); });
            RegisterClick("TipsContinueB", () =>
            {
                _mainMenuRef?.OnClickSound();
                ShowOnlyPanel(_thirdPart, false);
                if (_mainMenuRef != null) _mainMenuRef.PlayLoad();
                else SceneManager.LoadScene("Scene");
            });

            // Visuals widgets
            _outlineSlider = _root.Q<Slider>("OutlinesS");
            _fovSlider = _root.Q<Slider>("FOVSlider");
            _qualitySlider = _root.Q<Slider>("QualitySlider");
            _outlineText = _root.Q<Label>("Outline_Text");
            _fovText = _root.Q<Label>("FOV_Text");
            _qualityText = _root.Q<Label>("Quality_Text");
            _visualsTooltip = _root.Q<Label>("VisualsTooltip");
            _outlinePreview = _root.Q<VisualElement>("OutlinePreview");

            _optFog = _root.Q<Toggle>("Option_Fog");
            _optShowFps = _root.Q<Toggle>("Option_ShowFPS");
            _optVisualsNM = _root.Q<Toggle>("Option_VisualsNM");
            _optVsync = _root.Q<Toggle>("Option_Vsync");
            _optLimping = _root.Q<Toggle>("Option_Limping");
            _optRealtimeLights = _root.Q<Toggle>("Option_RealtimeLights");
            _optImageEffects = _root.Q<Toggle>("Option_ImageEffects");
            _optColorGrading = _root.Q<Toggle>("Option_ColorGrading");
            _optMotionBlur = _root.Q<Toggle>("Option_MotionBlur");
            _optDOF = _root.Q<Toggle>("Option_DOF");
            _optChaseEffect = _root.Q<Toggle>("Option_ChaseEffect");
            _optAO = _root.Q<Toggle>("Option_AmbientOcc");
            _optBloom = _root.Q<Toggle>("Option_Bloom");
            _optOcclu = _root.Q<Toggle>("Option_Occlu");

            BindIntToggle(_optShowFps, GameSettingsKeys.ShowFPS);
            BindIntToggle(_optVisualsNM, GameSettingsKeys.NightmareMode, false);
            if (_optVisualsNM != null)
                _optVisualsNM.RegisterValueChangedCallback(evt => _optNM?.SetValueWithoutNotify(evt.newValue));
            BindIntToggle(_optVsync, GameSettingsKeys.VSync);
            BindIntToggle(_optLimping, GameSettingsKeys.LimpingEnabled);
            BindIntToggle(_optRealtimeLights, GameSettingsKeys.EffectRealtimeLights, true);
            BindIntToggle(_optImageEffects, GameSettingsKeys.EffectImageEffects, true);
            BindIntToggle(_optColorGrading, GameSettingsKeys.EffectColorGrading);
            BindIntToggle(_optMotionBlur, GameSettingsKeys.EffectMotionBlur);
            BindIntToggle(_optDOF, GameSettingsKeys.EffectDepthOfField);
            BindIntToggle(_optChaseEffect, GameSettingsKeys.EffectChase);
            BindIntToggle(_optAO, GameSettingsKeys.EffectAmbientOcclusion);
            BindIntToggle(_optBloom, GameSettingsKeys.EffectBloom);
            BindIntToggle(_optOcclu, GameSettingsKeys.OcclusionCulling);
            if (_optImageEffects != null)
                _optImageEffects.RegisterValueChangedCallback(_ => RefreshImageEffectToggleStates());
            RefreshImageEffectToggleStates();

            if (_fovSlider != null)
            {
                _fovSlider.RegisterValueChangedCallback(evt =>
                {
                    int v = Mathf.RoundToInt(evt.newValue);
                    PlayerPrefs.SetInt(GameSettingsKeys.FOV, v);
                    PlayerPrefs.Save();
                    if (_fovText != null) _fovText.text = $"FOV : {60 + v * 5}";
                });
            }
            if (_qualitySlider != null)
            {
                _qualitySlider.RegisterValueChangedCallback(evt =>
                {
                    int q = Mathf.RoundToInt(evt.newValue);
                    PlayerPrefs.SetInt(GameSettingsKeys.Quality, q);
                    PlayerPrefs.Save();
                    string[] qNames = { "Low", "Medium", "High", "Ultra" };
                    if (_qualityText != null) _qualityText.text = $"Quality : {qNames[Mathf.Clamp(q, 0, 3)]}";
                });
            }
            if (_outlineSlider != null)
            {
                _outlineSlider.RegisterValueChangedCallback(evt =>
                {
                    int o = Mathf.RoundToInt(evt.newValue);
                    PlayerPrefs.SetInt(GameSettingsKeys.Outlines, o);
                    PlayerPrefs.Save();
                    if (_outlineText != null) _outlineText.text = $"Outlines ({o})";
                });
            }

            // Shop (3 pages for Granny 2 Enhanced)
            _loadingText = _root.Q<Label>("LoadingT");
            _coinCountText = _root.Q<Label>("CountCoins");
            _capsuleCoinCountText = _root.Q<Label>("CapsuleCountCoins");
            _shopCounterText = _root.Q<Label>("ListCounterShop");
            _notEnoughCoinsText = _root.Q<Label>("NotEnoughCoinsWarning");
            _capsuleNotEnoughCoinsText = _root.Q<Label>("CapsuleNotEnoughWarning");
            _shopList1 = _root.Q<VisualElement>("ShopList1");
            _shopList2 = _root.Q<VisualElement>("ShopList2");
            _shopList3 = _root.Q<VisualElement>("ShopList3");
            _shopArrowBack = _root.Q<Button>("ShopArrowBack");
            _shopArrowNext = _root.Q<Button>("ShopArrowNext");

            _coverGrannyWP = _root.Q<VisualElement>("CoverGrannyWP");
            _coverExtras = _root.Q<VisualElement>("CoverExtras");
            _coverSeed = _root.Q<VisualElement>("CoverSeed");
            _coverNM = _root.Q<VisualElement>("CoverNM");
            _coverIMP = _root.Q<VisualElement>("CoverIMP");
            _coverVer = _root.Q<VisualElement>("CoverVer");
            _coverGrandpaWP = _root.Q<VisualElement>("CoverGrandpaWP");
            _coverExTraps = _root.Q<VisualElement>("CoverExTraps");
            _coverSlendrina = _root.Q<VisualElement>("CoverSlendrina");

            RegisterClick("ShopBackB", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_firstPart, true); });
            RegisterClick("ShopArrowBack", () => { _mainMenuRef?.OnClickSound(); SetShopPage(Mathf.Max(1, _shopPage - 1)); });
            RegisterClick("ShopArrowNext", () => { _mainMenuRef?.OnClickSound(); SetShopPage(Mathf.Min(3, _shopPage + 1)); });
            RegisterClick("ButtonToyCapsule", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_shopItemSkins, false); RefreshCoins(); });
            RegisterClick("CapsuleBackB", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_shopPanel, false); });
            RegisterClick("InventoryB", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_inventorySkins, false); });
            RegisterClick("InvBackB", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_shopItemSkins, false); });
            RegisterClick("InsertCoinB", () => { _capsuleRef?.AttemptInsertCoin(); RefreshCoins(); });

            RegisterClick("BuyGRWP", () => TryBuy(GameSettingsKeys.UnlockGrannyWP, 6f));
            RegisterClick("BuyEX", () => TryBuy(GameSettingsKeys.UnlockExtras, 10f));
            RegisterClick("BuySEED", () => TryBuy(GameSettingsKeys.UnlockSeedSystem, 12f));
            RegisterClick("BuyNM", () => TryBuy(GameSettingsKeys.UnlockNightmare, 3f));
            RegisterClick("BuyIMP", () => TryBuy(GameSettingsKeys.UnlockImpossible, 7f));
            RegisterClick("BuyVER", () => TryBuy(GameSettingsKeys.UnlockVersionControl, 8f));
            RegisterClick("BuyGPWP", () => TryBuy(GameSettingsKeys.UnlockGrandpaWP, 6f));
            RegisterClick("BuyTRAPS", () => TryBuy(GameSettingsKeys.UnlockExtraTraps, 5f));
            RegisterClick("BuySLEND", () => TryBuy(GameSettingsKeys.SlendrinaUnlocked, 4f));

            // Achievements (2 pages)
            _achievementsContainer = _root.Q<VisualElement>("AchievementsContainer");
            _proCounterText = _root.Q<Label>("ListCounterPro");
            _proArrowBack = _root.Q<Button>("ProArrowBack");
            _proArrowNext = _root.Q<Button>("ProArrowNext");
            _gjNameLabel = _root.Q<Label>("GameJoltName");
            RegisterClick("ProBackB", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_firstPart, true); });
            RegisterClick("ProArrowBack", () => { _mainMenuRef?.OnClickSound(); SetAchievementPage(1); });
            RegisterClick("ProArrowNext", () => { _mainMenuRef?.OnClickSound(); SetAchievementPage(2); });

            // GameJolt modal
            RegisterClick("GJCancelBtn", () => { _mainMenuRef?.OnClickSound(); ShowOnlyPanel(_firstPart, true); });
            RegisterClick("GJSignInBtn", () => { _gameJoltRef?.SignInStart(); });

            // Initial view
            ShowOnlyPanel(_firstPart, true);
            SetVisible(_blackFade, false);
            RefreshOptionsUI();
            RefreshShopUI();
        }

        private void BindIntToggle(Toggle toggle, string prefKey, bool defaultValue = false)
        {
            if (toggle == null) return;
            toggle.SetValueWithoutNotify(PlayerPrefs.GetInt(prefKey, defaultValue ? 1 : 0) == 1);
            toggle.RegisterValueChangedCallback(evt =>
            {
                PlayerPrefs.SetInt(prefKey, evt.newValue ? 1 : 0);
                PlayerPrefs.Save();
                if (IsRenderEffectKey(prefKey))
                    URPRenderHelpers.ApplyAllSavedRenderSettings(resetChaseIntensity: true);
                _mainMenuRef?.OnClickSound();
            });
        }

        private static bool IsRenderEffectKey(string prefKey)
        {
            return prefKey == GameSettingsKeys.EffectImageEffects ||
                   prefKey == GameSettingsKeys.EffectColorGrading ||
                   prefKey == GameSettingsKeys.EffectMotionBlur ||
                   prefKey == GameSettingsKeys.EffectDepthOfField ||
                   prefKey == GameSettingsKeys.EffectChase ||
                   prefKey == GameSettingsKeys.EffectAmbientOcclusion ||
                   prefKey == GameSettingsKeys.EffectBloom ||
                   prefKey == GameSettingsKeys.EffectRealtimeLights;
        }

        private void OpenShop()
        {
            _mainMenuRef?.OnClickSound();
            ShowOnlyPanel(_shopPanel, false);
            SetShopPage(1);
            RefreshShopUI();
        }

        private void OpenAchievements()
        {
            if (_proMenu == null && _root != null) _proMenu = _root.Q<VisualElement>("ProMenu");
            if (_achievementsContainer == null && _root != null) _achievementsContainer = _root.Q<VisualElement>("AchievementsContainer");
            if (_proCounterText == null && _root != null) _proCounterText = _root.Q<Label>("ListCounterPro");
            if (_proArrowBack == null && _root != null) _proArrowBack = _root.Q<Button>("ProArrowBack");
            if (_proArrowNext == null && _root != null) _proArrowNext = _root.Q<Button>("ProArrowNext");
            if (_proMenu == null)
            {
                Debug.LogWarning("[MenuUIController] ProMenu element not found in MainMenu.uxml.");
                return;
            }
            _mainMenuRef?.OnClickSound();
            ShowOnlyPanel(_proMenu, false);
            _proMenu.style.display = DisplayStyle.Flex;
            _proMenu.RemoveFromClassList("hidden");
            _proMenu.BringToFront();
            SetAchievementPage(1);
        }

        private void OpenGameJoltModal()
        {
            _mainMenuRef?.OnClickSound();
            ShowOnlyPanel(_gameJoltModal, true);
        }

        private void ShowOnlyPanel(VisualElement target, bool keepLogo)
        {
            // Defer pointer capture release so we never abort Button.Clickable mid-Click event.
            SchedulePointerCaptureCleanup();
            SetVisible(_logoContainer, keepLogo);
            SetVisible(_firstPart, target == _firstPart);
            SetVisible(_secondPart, target == _secondPart);
            SetVisible(_partVisuals, target == _partVisuals);
            SetVisible(_loadItUpPart, target == _loadItUpPart);
            SetVisible(_thirdPart, target == _thirdPart);
            SetVisible(_shopPanel, target == _shopPanel);
            SetVisible(_shopItemSkins, target == _shopItemSkins);
            SetVisible(_inventorySkins, target == _inventorySkins);
            SetVisible(_proMenu, target == _proMenu);
            SetVisible(_gameJoltModal, target == _gameJoltModal);
            target?.BringToFront();
        }

        private void SetShopPage(int page)
        {
            _shopPage = Mathf.Clamp(page, 1, 3);
            SetVisible(_shopList1, _shopPage == 1);
            SetVisible(_shopList2, _shopPage == 2);
            SetVisible(_shopList3, _shopPage == 3);
            SetVisible(_shopArrowBack, _shopPage > 1);
            SetVisible(_shopArrowNext, _shopPage < 3);
            if (_shopCounterText != null) _shopCounterText.text = $"{_shopPage} / 3";
        }

        private void TryBuy(string unlockPref, float price)
        {
            if (PlayerPrefs.GetInt(unlockPref, 0) == 1) return;
            float coins = PlayerPrefs.GetFloat(GameSettingsKeys.Coins, 0f);
            if (coins < price)
            {
                SetVisible(_notEnoughCoinsText, true);
                return;
            }
            SetVisible(_notEnoughCoinsText, false);
            PlayerPrefs.SetFloat(GameSettingsKeys.Coins, coins - price);
            PlayerPrefs.SetInt(unlockPref, 1);
            PlayerPrefs.Save();
            _mainMenuRef?.OnClickSound();
            RefreshShopUI();
            RefreshOptionsUI();
        }

        private void RefreshCoins()
        {
            string coinsStr = Mathf.FloorToInt(PlayerPrefs.GetFloat(GameSettingsKeys.Coins, 0f)).ToString();
            if (_coinCountText != null) _coinCountText.text = coinsStr;
            if (_capsuleCoinCountText != null) _capsuleCoinCountText.text = coinsStr;
        }

        private void RefreshShopUI()
        {
            RefreshCoins();
            SetVisible(_notEnoughCoinsText, false);
            SetVisible(_coverGrannyWP, PlayerPrefs.GetInt(GameSettingsKeys.UnlockGrannyWP, 0) == 1);
            SetVisible(_coverExtras, PlayerPrefs.GetInt(GameSettingsKeys.UnlockExtras, 0) == 1);
            SetVisible(_coverSeed, PlayerPrefs.GetInt(GameSettingsKeys.UnlockSeedSystem, 0) == 1);
            SetVisible(_coverNM, PlayerPrefs.GetInt(GameSettingsKeys.UnlockNightmare, 0) == 1);
            SetVisible(_coverIMP, PlayerPrefs.GetInt(GameSettingsKeys.UnlockImpossible, 0) == 1);
            SetVisible(_coverVer, PlayerPrefs.GetInt(GameSettingsKeys.UnlockVersionControl, 0) == 1);
            SetVisible(_coverGrandpaWP, PlayerPrefs.GetInt(GameSettingsKeys.UnlockGrandpaWP, 0) == 1);
            SetVisible(_coverExTraps, PlayerPrefs.GetInt(GameSettingsKeys.UnlockExtraTraps, 0) == 1);
            SetVisible(_coverSlendrina, PlayerPrefs.GetInt(GameSettingsKeys.SlendrinaUnlocked, 0) == 1);
        }

        private void RefreshOptionsUI()
        {
            if (_diffSlider != null)
            {
                _diffSlider.highValue = PlayerPrefs.GetInt(GameSettingsKeys.UnlockImpossible, 0) == 1 ? 4 : 3;
                int d = PlayerPrefs.GetInt(GameSettingsKeys.Difficulty, 1);
                _diffSlider.SetValueWithoutNotify(d);
                UpdateDifficultyText(d);
            }
            if (_optSlendrina != null)
            {
                SetVisible(_optSlendrina, PlayerPrefs.GetInt(GameSettingsKeys.SlendrinaUnlocked, 0) == 1);
                _optSlendrina.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.SlendrinaEnabled, 0) == 1);
            }
            if (_optGranny != null) _optGranny.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.GrannyEnabled, 1) == 1);
            if (_optGrandpa != null) _optGrandpa.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.GrandpaEnabled, 1) == 1);
            if (_optMusic != null) _optMusic.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.MusicEnabled, 1) == 1);
            if (_optSmooth != null) _optSmooth.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.SmoothMovement, 1) == 1);
            if (_optDark != null) _optDark.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.DarkMode, 0) == 1);
            if (_optExtraLocks != null) _optExtraLocks.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.ExtraLocks, 0) == 1);
            if (_optFlashLight != null) _optFlashLight.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.FlashLightEnabled, 0) == 1);

            bool hasNM = PlayerPrefs.GetInt(GameSettingsKeys.UnlockNightmare, 0) == 1;
            bool hasGrannyWP = PlayerPrefs.GetInt(GameSettingsKeys.UnlockGrannyWP, 0) == 1;
            bool hasGrandpaWP = PlayerPrefs.GetInt(GameSettingsKeys.UnlockGrandpaWP, 0) == 1;
            bool hasExtras = PlayerPrefs.GetInt(GameSettingsKeys.UnlockExtras, 0) == 1;
            bool hasExTraps = PlayerPrefs.GetInt(GameSettingsKeys.UnlockExtraTraps, 0) == 1;
            bool hasSeed = PlayerPrefs.GetInt(GameSettingsKeys.UnlockSeedSystem, 0) == 1;
            bool hasVer = PlayerPrefs.GetInt(GameSettingsKeys.UnlockVersionControl, 0) == 1;

            bool nmOn = PlayerPrefs.GetInt(GameSettingsKeys.NightmareMode, 0) == 1;
            if (_optNM != null) _optNM.SetValueWithoutNotify(nmOn);
            if (_optVisualsNM != null) _optVisualsNM.SetValueWithoutNotify(nmOn);
            SetVisible(_optNM, hasNM);
            SetVisible(_wrapGrannyWP, hasGrannyWP);
            SetVisible(_wrapGrandpaWP, hasGrandpaWP);
            SetVisible(_wrapExtras, hasExtras);
            SetVisible(_wrapExTraps, hasExTraps);
            SetVisible(_wrapSeed, hasSeed);
            SetVisible(_versionContainer, hasVer);
            SetVisible(_nothingUnlockedText, !hasNM && !hasGrannyWP && !hasGrandpaWP && !hasExtras && !hasExTraps && !hasSeed && !hasVer);
        }

        private void RefreshVisualsUI()
        {
            if (_optShowFps != null)
                _optShowFps.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.ShowFPS, 0) == 1);
            if (_optVisualsNM != null)
                _optVisualsNM.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.NightmareMode, 0) == 1);
            if (_optVsync != null) _optVsync.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.VSync, 0) == 1);
            if (_optLimping != null) _optLimping.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.LimpingEnabled, 0) == 1);
            if (_optRealtimeLights != null) _optRealtimeLights.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.EffectRealtimeLights, 1) == 1);
            if (_optImageEffects != null) _optImageEffects.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.EffectImageEffects, 1) == 1);
            if (_optColorGrading != null) _optColorGrading.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.EffectColorGrading, 0) == 1);
            if (_optMotionBlur != null) _optMotionBlur.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.EffectMotionBlur, 0) == 1);
            if (_optDOF != null) _optDOF.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.EffectDepthOfField, 0) == 1);
            if (_optChaseEffect != null) _optChaseEffect.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.EffectChase, 0) == 1);
            if (_optAO != null) _optAO.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.EffectAmbientOcclusion, 0) == 1);
            if (_optBloom != null) _optBloom.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.EffectBloom, 0) == 1);
            if (_optOcclu != null) _optOcclu.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.OcclusionCulling, 0) == 1);
            RefreshImageEffectToggleStates();
            if (_fovSlider != null)
            {
                int v = PlayerPrefs.GetInt(GameSettingsKeys.FOV, 1);
                _fovSlider.SetValueWithoutNotify(v);
                if (_fovText != null) _fovText.text = $"FOV : {60 + v * 5}";
            }
            if (_qualitySlider != null)
            {
                int q = PlayerPrefs.GetInt(GameSettingsKeys.Quality, 3);
                _qualitySlider.SetValueWithoutNotify(q);
                string[] qNames = { "Low", "Medium", "High", "Ultra" };
                if (_qualityText != null) _qualityText.text = $"Quality : {qNames[Mathf.Clamp(q, 0, 3)]}";
            }
            if (_outlineSlider != null)
            {
                int o = PlayerPrefs.GetInt(GameSettingsKeys.Outlines, 0);
                _outlineSlider.SetValueWithoutNotify(o);
                if (_outlineText != null) _outlineText.text = $"Outlines ({o})";
            }
        }

        private void RefreshImageEffectToggleStates()
        {
            bool master = PlayerPrefs.GetInt(GameSettingsKeys.EffectImageEffects, 1) == 1;
            _optColorGrading?.SetEnabled(master);
            _optMotionBlur?.SetEnabled(master);
            _optDOF?.SetEnabled(master);
            _optChaseEffect?.SetEnabled(master);
            _optAO?.SetEnabled(master);
            _optBloom?.SetEnabled(master);
        }

        private void UpdateDifficultyText(int d)
        {
            string[] names = { "Easy", "Normal", "Hard", "Extreme", "Impossible" };
            string[] descs =
            {
                "* Granny and Grandpa move slower\n* No extra locks",
                "* Enemies move at normal speed\n* Extra creaking floors",
                "* Enemies move faster\n* Extra locks enabled",
                "* Enemies move very fast\n* Dark house & extra locks",
                "* Ultimate challenge!\n* Maximum enemy speed & danger"
            };
            int idx = Mathf.Clamp(d, 0, 4);
            if (_diffText != null) _diffText.text = $"Difficulty - {names[idx]}";
            if (_diffBoxTitle != null) _diffBoxTitle.text = $"Difficulty: {names[idx]}";
            if (_diffBoxDesc != null) _diffBoxDesc.text = descs[idx];
        }

        private void SetAchievementPage(int page)
        {
            _achPage = Mathf.Clamp(page, 1, 2);
            SetVisible(_proArrowBack, _achPage > 1);
            SetVisible(_proArrowNext, _achPage < 2);
            if (_proCounterText != null) _proCounterText.text = $"{_achPage} / 2";
            if (_achievementsContainer == null) return;
            _achievementsContainer.pickingMode = PickingMode.Ignore;
            _achievementsContainer.Clear();

            int start = (_achPage - 1) * 11;
            int end = Mathf.Min(start + 11, AllAchievements.Length);
            for (int i = start; i < end; i++)
            {
                // Keep Row 4 Col 1 open for the BACK button, matching Assets/reference.png.
                if (i - start == 9)
                {
                    var spacer = new VisualElement();
                    spacer.pickingMode = PickingMode.Ignore;
                    spacer.AddToClassList("ach-card-spacer");
                    _achievementsContainer.Add(spacer);
                }

                var entry = AllAchievements[i];
                bool unlocked = PlayerPrefs.GetInt(entry.PrefKey, 0) == 1;

                var card = new VisualElement();
                card.pickingMode = PickingMode.Ignore;
                card.AddToClassList("ach-card");

                var icon = new VisualElement();
                icon.pickingMode = PickingMode.Ignore;
                icon.AddToClassList("ach-icon");
                if (unlocked) icon.AddToClassList("ach-icon-unlocked");
                icon.style.unityBackgroundImageTintColor = unlocked
                    ? new StyleColor(new Color(0f, 1f, 0f, 1f))
                    : new StyleColor(new Color(1f, 0f, 0f, 1f));
                if (!string.IsNullOrEmpty(entry.IconName))
                {
                    var tex = Resources.Load<Texture2D>($"UI/Achievements/{entry.IconName}");
                    if (tex != null)
                        icon.style.backgroundImage = new StyleBackground(tex);
                }

                var textCol = new VisualElement();
                textCol.pickingMode = PickingMode.Ignore;
                textCol.AddToClassList("ach-text-col");

                var titleLbl = new Label(entry.Title);
                titleLbl.pickingMode = PickingMode.Ignore;
                titleLbl.AddToClassList("osp-label");
                titleLbl.AddToClassList("ach-title");

                var descLbl = new Label(entry.Description);
                descLbl.pickingMode = PickingMode.Ignore;
                descLbl.AddToClassList("osp-label");
                descLbl.AddToClassList("ach-desc");

                textCol.Add(titleLbl);
                textCol.Add(descLbl);
                card.Add(icon);
                card.Add(textCol);
                _achievementsContainer.Add(card);
            }
            _proArrowBack?.BringToFront();
            _proArrowNext?.BringToFront();
            _root?.Q<Button>("ProBackB")?.BringToFront();
        }

        private void RegisterClick(string name, Action callback)
        {
            var btn = _root?.Q<Button>(name);
            if (btn != null && callback != null) btn.clicked += callback;
        }

        private static void SetVisible(VisualElement el, bool visible)
        {
            if (el == null) return;
            el.EnableInClassList("hidden", !visible);
            el.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
