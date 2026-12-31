using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEngine.TextCore.Text;
using Granny2Enhanced.Input;

namespace Granny2Enhanced.UI
{
    public class GameHUDController : MonoBehaviour
    {
        public static GameHUDController Instance { get; private set; }

        [Header("UI Toolkit Document")]
        public UIDocument uiDocument;

        private const float TouchLookScale = 0.12f;
        private const float BaseJoystickMaxRadius = 92f;
        private const float FpsUpdateInterval = 0.25f;

        private VisualElement _root;
        private VisualElement _mainUI;
        private VisualElement _bloodScreen, _bloodScreenSlendrina, _bloodScreenBiten, _bloodScreenDay4, _bloodScreenPlayerHit, _bloodScreenEnd;
        private VisualElement _blackStart, _blackEnd, _gameOverText, _theEndText;
        private VisualElement _daysUITexts;
        private VisualElement[] _dayBanners;

        private Label _fpsLabel, _timerLabel, _dropHint, _grannyGoneText, _grandpaGoneText, _itemHighlightText, _needHintText;
        private VisualElement _crosshair, _doorHighlight, _othersHighlight, _climbHighlight;
        private VisualElement _removeBearTrap, _bearTrapFill;
        private VisualElement _digDirtAction, _digProgressFill;
        private VisualElement _fuelTaskAction, _fuelProgressFill;
        private VisualElement _manualOverlay;
        private VisualElement _ammoUI, _ammo1, _ammo2;
        private Label _shootGun, _shootTaser, _throwGrenade;

        private Button _bedActionBtn, _cartHideBtn, _heliHideBtn, _sleepSkipBtn;
        private Button _boatStartBtn, _heliStartBtn, _cartForwardBtn, _cartReverseBtn, _ladderClimbBtn;

        // Pause & Keybind & Modals
        private VisualElement _pauseMenu, _gameInfoOverlay, _keybindMenu, _areYouSureQuit, _areYouSureRestart;
        private Toggle _pauseMusicToggle, _pauseShowFpsToggle;
        private Slider _pauseSensSlider, _pauseVolSlider;
        private Label _statDiff, _statGranny, _statGrandpa, _statSlendrina, _statPreset, _statExtras;
        private Label _vStatDiff, _vStatGranny, _vStatGrandpa, _vStatSlendrina, _vStatPreset, _vStatExtras;
        private Label _kbActionTitle, _kbSaveEnterText;
        private Button _kbRebindBtn;
        private bool _standaloneInfoVisible;
        private bool _endingHidden;
        private bool _bound;

        // Mobile Touch Controls
        private VisualElement _touchControlsRoot;
        private VisualElement _touchLookArea;
        private VisualElement _touchJoystickBase;
        private VisualElement _touchJoystickKnob;
        private Button _touchMenuButton;
        private VisualElement _touchGrabButton;
        private VisualElement _touchCrouchButton;
        private VisualElement _touchCrouchIcon;
        private Button _touchWeaponButton;
        private Label _touchWeaponLabel;
        private Button _touchDropButton;
        private Label _touchDropLabel;

        private int _joystickPointerId = -1;
        private int _lookPointerId = -1;
        private int _grabPointerId = -1;
        private readonly System.Collections.Generic.List<(VisualElement el, int pointerId, Action<bool> onHold)> _activeHoldCaptures = new();
        private Vector2 _lastLookPointerPos;
        private float _touchUiScale = 1f;
        private float _joystickMaxRadius = BaseJoystickMaxRadius;
        private bool? _lastCrouchedIconState;
        private FontAsset _corsivaFontAsset;
        private float _fpsElapsed;
        private int _fpsFrames;

        // Scene Gameplay References (auto-discovered)
        private Paused _pausedRef;
        private KeyBindManage _keyBindRef;
        private PlayerStatus _statusRef;
        private PlayerCrouch _playerCrouchRef;
        private CrouchHolder _crouchHolderRef;
        private PickRay _pickRayRef;
        private DoorRay _doorRayRef;
        private RayRemoveTraps _trapRayRef;
        private Days _daysRef;
        private ScreenEffects _screenEffectsRef;
        private BoatTrigger _boatTriggerRef;
        private HelicopterManager _heliManagerRef;
        private CartManager _cartManagerRef;
        private CartHide _cartHideRef;
        private Heliide _heliHideRef;
        private BedHide[] _bedHides;
        private Ladder_Trigger _ladderRef;
        private Gameovers _gameoversRef;
        private Escapes _escapesRef;
        private int _activeDayIndex;
        private float _activeDayAlpha;
        private bool _hitBloodActive;
        private bool _spiderBiteActive;
        private bool _day4BloodActive;
        private float _bloodScreenAlpha;
        private bool _manualBlackAlpha;
        private float _manualBlackAlphaValue = 1f;
        private float _endingBlackAlpha;
        private float _endingBlackTarget;
        private float _endingBlackSpeed;
        private float _gameOverTextAlpha;
        private float _gameOverTextTarget;
        private float _gameOverTextSpeed;
        private bool _endingBloodVisible;
        private bool _theEndVisible;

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
            if (scene.name != "Scene") return;
            if (Instance != null) return;
            var existing = FindFirstObjectByType<GameHUDController>(FindObjectsInactive.Include);
            if (existing != null) return;
            var go = new GameObject("GameHUDController_UIToolkit");
            go.AddComponent<GameHUDController>();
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
            SuppressLegacyHUDCanvases();
            InputAssetManager.Instance.EnsureInputSystemUIModule();
        }

        private void OnDisable()
        {
            ReleaseAllPointerCaptures();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                ReleaseAllPointerCaptures();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                ReleaseAllPointerCaptures();
        }

        private void OnDestroy()
        {
            ReleaseAllPointerCaptures();
            if (Instance == this) Instance = null;
        }

        private void ReleaseAllPointerCaptures()
        {
            if (_lookPointerId != -1)
            {
                int id = _lookPointerId;
                _lookPointerId = -1;
                if (_touchLookArea != null && _touchLookArea.HasPointerCapture(id))
                    _touchLookArea.ReleasePointer(id);
                _root?.panel?.ReleasePointer(id);
            }

            if (_joystickPointerId != -1)
            {
                int id = _joystickPointerId;
                if (_touchJoystickBase != null && _touchJoystickBase.HasPointerCapture(id))
                    _touchJoystickBase.ReleasePointer(id);
                _root?.panel?.ReleasePointer(id);
                ResetJoystick();
            }

            if (_grabPointerId != -1)
            {
                int id = _grabPointerId;
                _grabPointerId = -1;
                if (_touchGrabButton != null && _touchGrabButton.HasPointerCapture(id))
                    _touchGrabButton.ReleasePointer(id);
                _root?.panel?.ReleasePointer(id);
                InputAssetManager.Instance.SetTouchPrimaryInteract(false);
                InputAssetManager.Instance.SetTouchSecondaryInteract(false);
            }

            for (int i = _activeHoldCaptures.Count - 1; i >= 0; i--)
            {
                var entry = _activeHoldCaptures[i];
                _activeHoldCaptures.RemoveAt(i);
                if (entry.el != null && entry.el.HasPointerCapture(entry.pointerId))
                    entry.el.ReleasePointer(entry.pointerId);
                _root?.panel?.ReleasePointer(entry.pointerId);
                entry.onHold?.Invoke(false);
            }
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
                var vta = Resources.Load<VisualTreeAsset>("UI/Layouts/GameHUD");
                if (vta != null) uiDocument.visualTreeAsset = vta;
            }
        }

        private void SuppressLegacyHUDCanvases()
        {
            // Keep world-space canvases intact (e.g. security camera screens / paper displays).
            var canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var c in canvases)
            {
                if (c == null) continue;
                if (c.renderMode == RenderMode.WorldSpace) continue;
                // Hide legacy screen-space overlay HUD graphics cleanly without disabling parent gameplay scripts.
                var cg = c.GetComponent<CanvasGroup>();
                if (cg == null) cg = c.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
                cg.blocksRaycasts = false;
                cg.interactable = false;
            }
        }

        public void BindUI()
        {
            if (uiDocument == null) return;
            _root = uiDocument.rootVisualElement;
            if (_root == null || _bound) return;
            _bound = true;

            _mainUI = _root.Q<VisualElement>("MainUIElements");
            _bloodScreen = _root.Q<VisualElement>("BloodScreen");
            _bloodScreenSlendrina = _root.Q<VisualElement>("BloodScreenSlendrina");
            _bloodScreenBiten = _root.Q<VisualElement>("BloodScreenBiten");
            _bloodScreenDay4 = _root.Q<VisualElement>("BloodScreenDay4");
            _bloodScreenPlayerHit = _root.Q<VisualElement>("BloodScreenPlayerHit");
            _bloodScreenEnd = _root.Q<VisualElement>("BloodScreenEnd");

            _blackStart = _root.Q<VisualElement>("BlackScreenStart");
            _blackEnd = _root.Q<VisualElement>("BlackScreenEnd");
            _gameOverText = _root.Q<VisualElement>("GameOverText");
            _theEndText = _root.Q<VisualElement>("TheEndText");
            _daysUITexts = _root.Q<VisualElement>("DaysUITexts");
            _dayBanners = new[]
            {
                _root.Q<VisualElement>("DayBanner1"),
                _root.Q<VisualElement>("DayBanner2"),
                _root.Q<VisualElement>("DayBanner3"),
                _root.Q<VisualElement>("DayBanner4"),
                _root.Q<VisualElement>("DayBanner5")
            };

            _fpsLabel = _root.Q<Label>("FpsCounter");
            _timerLabel = _root.Q<Label>("TimerGame");
            _dropHint = _root.Q<Label>("DropObjectAction");
            _grannyGoneText = _root.Q<Label>("GrannyGoneManage");
            _grandpaGoneText = _root.Q<Label>("GrandpaGoneManage");
            _itemHighlightText = _root.Q<Label>("TextItemHighlight");
            _needHintText = _root.Q<Label>("TextNeedToDoWhatever");

            _crosshair = _root.Q<VisualElement>("Crosshair");
            _doorHighlight = _root.Q<VisualElement>("DoorHighlight");
            _othersHighlight = _root.Q<VisualElement>("OthersHighlight");
            _climbHighlight = _root.Q<VisualElement>("ClimbHighlight");

            _removeBearTrap = _root.Q<VisualElement>("RemoveBeartrapAction");
            _bearTrapFill = _root.Q<VisualElement>("BearTrapHealthFill");
            _digDirtAction = _root.Q<VisualElement>("DigDirtAction");
            _digProgressFill = _root.Q<VisualElement>("DigProgressFill");
            _fuelTaskAction = _root.Q<VisualElement>("FuelTaskAction");
            _fuelProgressFill = _root.Q<VisualElement>("FuelProgressFill");
            _manualOverlay = _root.Q<VisualElement>("ManualOverlay");

            _ammoUI = _root.Q<VisualElement>("AmmoUI");
            _ammo1 = _root.Q<VisualElement>("Ammo1");
            _ammo2 = _root.Q<VisualElement>("Ammo2");

            _shootGun = _root.Q<Label>("ShootGun");
            _shootTaser = _root.Q<Label>("ShootTaser");
            _throwGrenade = _root.Q<Label>("ThrowGrenade");

            _bedActionBtn = _root.Q<Button>("BedActionButton");
            _cartHideBtn = _root.Q<Button>("CartHideButton");
            _heliHideBtn = _root.Q<Button>("HeliHideButton");
            _sleepSkipBtn = _root.Q<Button>("SleepSkipButton");
            _boatStartBtn = _root.Q<Button>("BoatStartButton");
            _heliStartBtn = _root.Q<Button>("HeliStartButton");
            _cartForwardBtn = _root.Q<Button>("CartForwardButton");
            _cartReverseBtn = _root.Q<Button>("CartReverseButton");
            _ladderClimbBtn = _root.Q<Button>("LadderClimbButton");

            if (_bedActionBtn != null) _bedActionBtn.clicked += OnBedHideClicked;
            if (_cartHideBtn != null) _cartHideBtn.clicked += () => _cartHideRef?.RequestHideToggle();
            if (_heliHideBtn != null) _heliHideBtn.clicked += () => _heliHideRef?.RequestHideToggle();
            if (_sleepSkipBtn != null) _sleepSkipBtn.clicked += () => _daysRef?.SkipBedWait();
            if (_boatStartBtn != null) _boatStartBtn.clicked += () => _boatTriggerRef?.RequestStart();
            if (_heliStartBtn != null) _heliStartBtn.clicked += () => _heliManagerRef?.RequestStart();
            if (_cartForwardBtn != null) _cartForwardBtn.clicked += () => _cartManagerRef?.RequestForward();
            if (_cartReverseBtn != null) _cartReverseBtn.clicked += () => _cartManagerRef?.RequestReverse();
            if (_ladderClimbBtn != null) _ladderClimbBtn.clicked += () => _ladderRef?.RequestClimb();

            BindHoldElement(_removeBearTrap, held => _trapRayRef?.SetTrapRemovalHeld(held));
            BindHoldElement(_digDirtAction, held => _trapRayRef?.SetShovelDigHeld(held));
            BindHoldElement(_fuelTaskAction, held => _pickRayRef?.SetRefuelHeld(held));

            // Pause menu & modals
            _pauseMenu = _root.Q<VisualElement>("SettingsOpened");
            _gameInfoOverlay = _root.Q<VisualElement>("GameInfoOverlay");
            _keybindMenu = _root.Q<VisualElement>("KeyBindManagement");
            _areYouSureQuit = _root.Q<VisualElement>("AreYouSureUI");
            _areYouSureRestart = _root.Q<VisualElement>("AreYouSureUIRES");

            _pauseMusicToggle = _root.Q<Toggle>("PauseMusicT");
            _pauseShowFpsToggle = _root.Q<Toggle>("PauseShowFpsT");
            _pauseSensSlider = _root.Q<Slider>("PauseSensitivity");
            _pauseVolSlider = _root.Q<Slider>("PauseVolume");

            _statDiff = _root.Q<Label>("Difficulty_Status");
            _statGranny = _root.Q<Label>("Status_Granny");
            _statGrandpa = _root.Q<Label>("Status_Grandpa");
            _statSlendrina = _root.Q<Label>("Status_Slendrina");
            _statPreset = _root.Q<Label>("Status_SeedSystem");
            _statExtras = _root.Q<Label>("Status_Extras");

            _vStatDiff = _root.Q<Label>("V_Difficulty_Status");
            _vStatGranny = _root.Q<Label>("V_Status_Granny");
            _vStatGrandpa = _root.Q<Label>("V_Status_Grandpa");
            _vStatSlendrina = _root.Q<Label>("V_Status_Slendrina");
            _vStatPreset = _root.Q<Label>("V_Status_SeedSystem");
            _vStatExtras = _root.Q<Label>("V_Status_Extras");

            _kbActionTitle = _root.Q<Label>("KBActionTitle");
            _kbSaveEnterText = _root.Q<Label>("KBSaveEnterText");
            _kbRebindBtn = _root.Q<Button>("KBRebindButton");

            if (_pauseMusicToggle != null)
            {
                _pauseMusicToggle.SetValueWithoutNotify(GameSettingsKeys.GetBool(GameSettingsKeys.MusicEnabled, true));
                _pauseMusicToggle.RegisterValueChangedCallback(evt =>
                {
                    GameSettingsKeys.SetBool(GameSettingsKeys.MusicEnabled, evt.newValue);
                    PlayerPrefs.Save();
                    _pausedRef?.ClickSound?.Play();
                });
            }
            if (_pauseShowFpsToggle != null)
            {
                _pauseShowFpsToggle.SetValueWithoutNotify(GameSettingsKeys.GetBool(GameSettingsKeys.ShowFPS, false));
                _pauseShowFpsToggle.RegisterValueChangedCallback(evt =>
                {
                    GameSettingsKeys.SetBool(GameSettingsKeys.ShowFPS, evt.newValue);
                    PlayerPrefs.Save();
                    _pausedRef?.ClickSound?.Play();
                });
            }
            if (_pauseSensSlider != null)
            {
                _pauseSensSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(GameSettingsKeys.Sensitivity, 2f));
                _pauseSensSlider.RegisterValueChangedCallback(evt =>
                {
                    PlayerPrefs.SetFloat(GameSettingsKeys.Sensitivity, evt.newValue);
                    PlayerPrefs.Save();
                    if (_pausedRef != null && _pausedRef.SensSlider != null)
                        _pausedRef.SensSlider.SetValueWithoutNotify(evt.newValue);
                });
            }
            if (_pauseVolSlider != null)
            {
                _pauseVolSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(GameSettingsKeys.Volume, 1f));
                _pauseVolSlider.RegisterValueChangedCallback(evt =>
                {
                    PlayerPrefs.SetFloat(GameSettingsKeys.Volume, evt.newValue);
                    AudioListener.volume = evt.newValue;
                    if (_pausedRef != null && _pausedRef.Volume != null)
                        _pausedRef.Volume.SetValueWithoutNotify(evt.newValue);
                });
            }

            BindBtn("PauseRebindB", () =>
            {
                _pausedRef?.ClickSound?.Play();
                SetVisible(_pauseMenu, false);
                SetVisible(_keybindMenu, true);
                RefreshKeybindPanel();
            });
            BindBtn("PauseResumeB", () =>
            {
                _pausedRef?.ClickSound?.Play();
                _pausedRef?.ResumeGame();
                SyncPauseMenu(false);
            });
            BindBtn("PauseRestartB", () =>
            {
                _pausedRef?.ClickSound?.Play();
                SetVisible(_pauseMenu, false);
                SetVisible(_areYouSureRestart, true);
            });
            BindBtn("PauseQuitB", () =>
            {
                _pausedRef?.ClickSound?.Play();
                SetVisible(_pauseMenu, false);
                SetVisible(_areYouSureQuit, true);
            });
            BindBtn("QuitYesB", () => _pausedRef?.GoToMainMenu());
            BindBtn("QuitNoB", () =>
            {
                _pausedRef?.ClickSound?.Play();
                SetVisible(_areYouSureQuit, false);
                SetVisible(_pauseMenu, true);
            });
            BindBtn("RestartYesB", () => _pausedRef?.RestartP());
            BindBtn("RestartNoB", () =>
            {
                _pausedRef?.ClickSound?.Play();
                SetVisible(_areYouSureRestart, false);
                SetVisible(_pauseMenu, true);
            });
            BindBtn("KBArrowBack", () =>
            {
                _pausedRef?.ClickSound?.Play();
                _keyBindRef?.BackOrNextTab(0);
                RefreshKeybindPanel();
            });
            BindBtn("KBArrowNext", () =>
            {
                _pausedRef?.ClickSound?.Play();
                _keyBindRef?.BackOrNextTab(1);
                RefreshKeybindPanel();
            });
            BindBtn("KBRebindButton", () =>
            {
                if (_keyBindRef == null) return;
                _keyBindRef.StartRebind(Mathf.Clamp(Mathf.RoundToInt(_keyBindRef.CurrentKeyBindTab), 0, 4));
                if (_kbRebindBtn != null) _kbRebindBtn.text = "Press key...";
                SetVisible(_kbSaveEnterText, true);
            });
            BindBtn("KBBackB", () =>
            {
                _pausedRef?.ClickSound?.Play();
                _keyBindRef?.CancelRebind();
                SetVisible(_keybindMenu, false);
                SetVisible(_pauseMenu, true);
            });

            BindMobileTouchControls();

            // Guarantee BlackScreenStart stays strictly behind DaysUITexts/DayBanner1..5.
            _blackStart?.SendToBack();
            _daysUITexts?.BringToFront();
            _blackEnd?.BringToFront();
            _bloodScreenEnd?.BringToFront();
            _gameOverText?.BringToFront();
            _theEndText?.BringToFront();

            SetVisible(_mainUI, true);
            SetVisible(_blackStart, false);
            RefreshGameInfoLabels();
        }

        private void BindMobileTouchControls()
        {
            _touchControlsRoot = _root.Q<VisualElement>("TouchControlsRoot");
            _touchLookArea = _root.Q<VisualElement>("TouchLookArea");
            _touchJoystickBase = _root.Q<VisualElement>("TouchJoystickBase");
            _touchJoystickKnob = _root.Q<VisualElement>("TouchJoystickKnob");
            _touchMenuButton = _root.Q<Button>("TouchMenuButton");
            _touchCrouchButton = _root.Q<VisualElement>("TouchCrouchButton");
            _touchCrouchIcon = _root.Q<VisualElement>("TouchCrouchIcon");
            _touchGrabButton = _root.Q<VisualElement>("TouchGrabButton");
            _touchWeaponButton = _root.Q<Button>("TouchWeaponButton");
            _touchWeaponLabel = _root.Q<Label>("TouchWeaponLabel");
            _touchDropButton = _root.Q<Button>("TouchDropButton");
            _touchDropLabel = _root.Q<Label>("TouchDropLabel");

            bool useTouch = InputAssetManager.Instance.TouchControlsActive;
            if (!useTouch)
            {
                SetVisible(_touchControlsRoot, false);
                SetVisible(_touchLookArea, false);
                return;
            }

            ApplyCorsivaFont();
            _fpsLabel?.AddToClassList("fps-counter--mobile");
            _timerLabel?.AddToClassList("timer-label--mobile");
            ApplyMobileReticleRing(_doorHighlight);
            ApplyMobileReticleRing(_othersHighlight);
            ApplyMobileReticleRing(_climbHighlight);
            RegisterTouchResponsiveLayout();

            if (_touchLookArea != null)
            {
                _touchLookArea.RegisterCallback<PointerDownEvent>(evt =>
                {
                    if (_lookPointerId != -1 && !_touchLookArea.HasPointerCapture(_lookPointerId))
                        _lookPointerId = -1;
                    if (_lookPointerId != -1) return;
                    _lookPointerId = evt.pointerId;
                    _lastLookPointerPos = evt.position;
                    _touchLookArea.CapturePointer(evt.pointerId);
                    evt.StopPropagation();
                });
                _touchLookArea.RegisterCallback<PointerMoveEvent>(evt =>
                {
                    if (evt.pointerId != _lookPointerId) return;
                    Vector2 cur = evt.position;
                    Vector2 delta = cur - _lastLookPointerPos;
                    _lastLookPointerPos = cur;
                    // UI Toolkit Y grows downward; PlayerLook expects +Y for looking up.
                    InputAssetManager.Instance.AddTouchLookDelta(new Vector2(delta.x, -delta.y) * TouchLookScale);
                    evt.StopPropagation();
                });
                _touchLookArea.RegisterCallback<PointerUpEvent>(ReleaseLookPointer);
                _touchLookArea.RegisterCallback<PointerCancelEvent>(ReleaseLookPointer);
                _touchLookArea.RegisterCallback<PointerCaptureOutEvent>(evt =>
                {
                    if (evt.pointerId == _lookPointerId) _lookPointerId = -1;
                });
            }

            if (_touchJoystickBase != null)
            {
                _touchJoystickBase.RegisterCallback<PointerDownEvent>(evt =>
                {
                    if (_joystickPointerId != -1 && !_touchJoystickBase.HasPointerCapture(_joystickPointerId))
                        _joystickPointerId = -1;
                    if (_joystickPointerId != -1) return;
                    _joystickPointerId = evt.pointerId;
                    _touchJoystickBase.CapturePointer(evt.pointerId);
                    UpdateJoystickFromLocalPos(evt.localPosition);
                    evt.StopPropagation();
                });
                _touchJoystickBase.RegisterCallback<PointerMoveEvent>(evt =>
                {
                    if (evt.pointerId != _joystickPointerId) return;
                    UpdateJoystickFromLocalPos(evt.localPosition);
                    evt.StopPropagation();
                });
                _touchJoystickBase.RegisterCallback<PointerUpEvent>(ReleaseJoystickPointer);
                _touchJoystickBase.RegisterCallback<PointerCancelEvent>(ReleaseJoystickPointer);
                _touchJoystickBase.RegisterCallback<PointerCaptureOutEvent>(evt =>
                {
                    if (evt.pointerId == _joystickPointerId) ResetJoystick();
                });
            }

            if (_touchMenuButton != null)
            {
                _touchMenuButton.RegisterCallback<PointerDownEvent>(evt => evt.StopPropagation());
                _touchMenuButton.clicked += () => InputAssetManager.Instance.TriggerTouchPause();
            }

            if (_touchCrouchButton != null)
            {
                _touchCrouchButton.RegisterCallback<PointerDownEvent>(evt =>
                {
                    InputAssetManager.Instance.TriggerTouchCrouch();
                    evt.StopPropagation();
                });
            }

            if (_touchGrabButton != null)
            {
                _touchGrabButton.RegisterCallback<PointerDownEvent>(evt =>
                {
                    if (_grabPointerId != -1 && !_touchGrabButton.HasPointerCapture(_grabPointerId))
                        _grabPointerId = -1;
                    if (_grabPointerId != -1) return;
                    _grabPointerId = evt.pointerId;
                    _touchGrabButton.CapturePointer(evt.pointerId);
                    InputAssetManager.Instance.SetTouchPrimaryInteract(true);
                    InputAssetManager.Instance.SetTouchSecondaryInteract(true);
                    evt.StopPropagation();
                });
                _touchGrabButton.RegisterCallback<PointerMoveEvent>(evt =>
                {
                    if (evt.pointerId == _grabPointerId) evt.StopPropagation();
                });
                _touchGrabButton.RegisterCallback<PointerUpEvent>(ReleaseGrabPointer);
                _touchGrabButton.RegisterCallback<PointerCancelEvent>(ReleaseGrabPointer);
                _touchGrabButton.RegisterCallback<PointerCaptureOutEvent>(evt =>
                {
                    if (evt.pointerId == _grabPointerId)
                    {
                        _grabPointerId = -1;
                        InputAssetManager.Instance.SetTouchPrimaryInteract(false);
                        InputAssetManager.Instance.SetTouchSecondaryInteract(false);
                    }
                });
            }

            if (_touchWeaponButton != null)
            {
                _touchWeaponButton.RegisterCallback<PointerDownEvent>(evt =>
                {
                    InputAssetManager.Instance.TriggerTouchWeapon();
                    evt.StopPropagation();
                }, TrickleDown.TrickleDown);
            }

            if (_touchDropButton != null)
            {
                _touchDropButton.RegisterCallback<PointerDownEvent>(evt =>
                {
                    InputAssetManager.Instance.TriggerTouchDrop();
                    evt.StopPropagation();
                }, TrickleDown.TrickleDown);
            }
        }

        private static void ApplyMobileReticleRing(VisualElement ring)
        {
            if (ring == null) return;
            ring.style.backgroundImage = new StyleBackground(StyleKeyword.None);
            ring.AddToClassList("reticle-ring--mobile");
        }

        private void RegisterTouchResponsiveLayout()
        {
            if (_touchControlsRoot == null) return;
            _touchControlsRoot.RegisterCallback<GeometryChangedEvent>(evt =>
            {
                ApplyResponsiveTouchScale(evt.newRect.width, evt.newRect.height);
            });
            var layoutRect = _touchControlsRoot.layout;
            if (layoutRect.width > 1f && layoutRect.height > 1f)
                ApplyResponsiveTouchScale(layoutRect.width, layoutRect.height);
        }

        private void ApplyResponsiveTouchScale(float width, float height)
        {
            if (width <= 1f || height <= 1f) return;

            float newScale = Mathf.Clamp(Mathf.Min(width / 1920f, height / 1080f), 0.7f, 1.25f);
            _touchUiScale = newScale;
            _joystickMaxRadius = BaseJoystickMaxRadius * newScale;

            if (_touchMenuButton != null)
            {
                float s = 96f * newScale;
                _touchMenuButton.style.width = s;
                _touchMenuButton.style.height = s;
            }
            if (_touchJoystickBase != null)
            {
                float baseSize = 304f * newScale;
                _touchJoystickBase.style.width = baseSize;
                _touchJoystickBase.style.height = baseSize;
            }
            if (_touchJoystickKnob != null)
            {
                float knobSize = 240f * newScale;
                float borderW = Mathf.Max(3f, 7f * newScale);
                _touchJoystickKnob.style.width = knobSize;
                _touchJoystickKnob.style.height = knobSize;
                _touchJoystickKnob.style.borderTopWidth = borderW;
                _touchJoystickKnob.style.borderBottomWidth = borderW;
                _touchJoystickKnob.style.borderLeftWidth = borderW;
                _touchJoystickKnob.style.borderRightWidth = borderW;
            }
            if (_touchCrouchButton != null)
            {
                float w = 140f * newScale;
                float h = 180f * newScale;
                _touchCrouchButton.style.width = w;
                _touchCrouchButton.style.height = h;
                _touchCrouchButton.style.marginLeft = -w * 0.5f;
                _touchCrouchButton.style.marginTop = -h * 0.5f;
            }
            if (_touchGrabButton != null)
            {
                float grabSize = 184f * newScale;
                _touchGrabButton.style.width = grabSize;
                _touchGrabButton.style.height = grabSize;
            }
            if (_touchDropButton != null)
            {
                float dropWidth = 360f * newScale;
                _touchDropButton.style.width = dropWidth;
                _touchDropButton.style.marginLeft = -dropWidth * 0.5f;
            }
            if (_touchDropLabel != null)
                _touchDropLabel.style.fontSize = 88f * newScale;
            if (_touchWeaponLabel != null)
                _touchWeaponLabel.style.fontSize = 88f * newScale;
        }

        private void ApplyCorsivaFont()
        {
            var adlerFont = Resources.Load<Font>("fonts & materials/adler");
            if (adlerFont == null) return;
            _corsivaFontAsset = FontAsset.CreateFontAsset(adlerFont);
            if (_corsivaFontAsset == null) return;
            var def = FontDefinition.FromSDFFont(_corsivaFontAsset);
            if (_touchWeaponLabel != null) _touchWeaponLabel.style.unityFontDefinition = def;
            if (_touchDropLabel != null) _touchDropLabel.style.unityFontDefinition = def;
        }

        private void UpdateJoystickFromLocalPos(Vector2 localPos)
        {
            Vector2 center = _touchJoystickBase != null ? _touchJoystickBase.layout.size * 0.5f : new Vector2(152f, 152f);
            if (center.x <= 1f || center.y <= 1f)
                center = new Vector2(152f * _touchUiScale, 152f * _touchUiScale);

            float maxR = Mathf.Max(20f, _joystickMaxRadius);
            Vector2 offset = localPos - center;
            if (offset.magnitude > maxR)
                offset = offset.normalized * maxR;

            if (_touchJoystickKnob != null)
                _touchJoystickKnob.style.translate = new Translate(offset.x, offset.y, 0f);

            // UI Toolkit Y grows downward; forward movement is +Y.
            Vector2 normalized = offset / maxR;
            InputAssetManager.Instance.SetTouchMove(new Vector2(normalized.x, -normalized.y));
        }

        private void ReleaseJoystickPointer(IPointerEvent evt)
        {
            if (evt.pointerId != _joystickPointerId) return;
            if (_touchJoystickBase != null && _touchJoystickBase.HasPointerCapture(evt.pointerId))
                _touchJoystickBase.ReleasePointer(evt.pointerId);
            ResetJoystick();
        }

        private void ResetJoystick()
        {
            _joystickPointerId = -1;
            if (_touchJoystickKnob != null)
                _touchJoystickKnob.style.translate = new Translate(0f, 0f, 0f);
            InputAssetManager.Instance.SetTouchMove(Vector2.zero);
        }

        private void ReleaseLookPointer(IPointerEvent evt)
        {
            if (evt.pointerId != _lookPointerId) return;
            if (_touchLookArea != null && _touchLookArea.HasPointerCapture(evt.pointerId))
                _touchLookArea.ReleasePointer(evt.pointerId);
            _lookPointerId = -1;
        }

        private void ReleaseGrabPointer(IPointerEvent evt)
        {
            if (evt.pointerId != _grabPointerId) return;
            if (_touchGrabButton != null && _touchGrabButton.HasPointerCapture(evt.pointerId))
                _touchGrabButton.ReleasePointer(evt.pointerId);
            _grabPointerId = -1;
            InputAssetManager.Instance.SetTouchPrimaryInteract(false);
            InputAssetManager.Instance.SetTouchSecondaryInteract(false);
        }

        private void Update()
        {
            if (!_bound) return;
            CacheSceneRefs();
            UpdateFpsCounter();

            if (InputAssetManager.Instance.ToggleGameInfoPressed && !Paused.IsPaused)
            {
                _standaloneInfoVisible = !_standaloneInfoVisible;
                RefreshGameInfoLabels();
            }
            SetVisible(_gameInfoOverlay, _standaloneInfoVisible && !Paused.IsPaused);

            if (InputAssetManager.Instance.SkipWakeupPressed)
                _daysRef?.SkipBedWait();

            if (_keybindMenu != null && !_keybindMenu.ClassListContains("hidden"))
                RefreshKeybindPanel();

            if (_endingHidden)
            {
                SetVisible(_touchControlsRoot, false);
                SetVisible(_mainUI, false);
                SyncBloodScreens();
                SyncBlackAndBanners();
                return;
            }

            SyncBloodScreens();
            SyncBlackAndBanners();
            SyncHUDState();
            SyncTouchHUD();
        }

        private void UpdateFpsCounter()
        {
            _fpsFrames++;
            _fpsElapsed += Time.unscaledDeltaTime;
            if (_fpsElapsed >= FpsUpdateInterval)
            {
                if (_fpsLabel != null)
                    _fpsLabel.text = $"FPS  {Mathf.RoundToInt(_fpsFrames / _fpsElapsed)}";
                _fpsFrames = 0;
                _fpsElapsed = 0f;
            }

            bool showFps = PlayerPrefs.GetInt(GameSettingsKeys.ShowFPS, 0) == 1;
            SetVisible(_fpsLabel, showFps && !_endingHidden);
            _pauseShowFpsToggle?.SetValueWithoutNotify(showFps);
            _timerLabel?.EnableInClassList("timer-label--with-fps", showFps);
        }

        private void CacheSceneRefs()
        {
            if (_pausedRef == null) _pausedRef = FindFirstObjectByType<Paused>(FindObjectsInactive.Include);
            if (_keyBindRef == null) _keyBindRef = FindFirstObjectByType<KeyBindManage>(FindObjectsInactive.Include);
            if (_statusRef == null) _statusRef = FindFirstObjectByType<PlayerStatus>(FindObjectsInactive.Include);
            if (_playerCrouchRef == null) _playerCrouchRef = FindFirstObjectByType<PlayerCrouch>(FindObjectsInactive.Include);
            if (_crouchHolderRef == null) _crouchHolderRef = FindFirstObjectByType<CrouchHolder>(FindObjectsInactive.Include);
            if (_pickRayRef == null) _pickRayRef = FindFirstObjectByType<PickRay>(FindObjectsInactive.Include);
            if (_doorRayRef == null) _doorRayRef = FindFirstObjectByType<DoorRay>(FindObjectsInactive.Include);
            if (_trapRayRef == null) _trapRayRef = FindFirstObjectByType<RayRemoveTraps>(FindObjectsInactive.Include);
            if (_daysRef == null) _daysRef = FindFirstObjectByType<Days>(FindObjectsInactive.Include);
            if (_screenEffectsRef == null) _screenEffectsRef = FindFirstObjectByType<ScreenEffects>(FindObjectsInactive.Include);
            if (_boatTriggerRef == null) _boatTriggerRef = FindFirstObjectByType<BoatTrigger>(FindObjectsInactive.Include);
            if (_heliManagerRef == null) _heliManagerRef = FindFirstObjectByType<HelicopterManager>(FindObjectsInactive.Include);
            if (_cartManagerRef == null) _cartManagerRef = FindFirstObjectByType<CartManager>(FindObjectsInactive.Include);
            if (_cartHideRef == null) _cartHideRef = FindFirstObjectByType<CartHide>(FindObjectsInactive.Include);
            if (_heliHideRef == null) _heliHideRef = FindFirstObjectByType<Heliide>(FindObjectsInactive.Include);
            if (_ladderRef == null) _ladderRef = FindFirstObjectByType<Ladder_Trigger>(FindObjectsInactive.Include);
            if (_gameoversRef == null) _gameoversRef = FindFirstObjectByType<Gameovers>(FindObjectsInactive.Include);
            if (_escapesRef == null) _escapesRef = FindFirstObjectByType<Escapes>(FindObjectsInactive.Include);
            if (_bedHides == null || _bedHides.Length == 0) _bedHides = FindObjectsByType<BedHide>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        }

        private static bool IsImageVisible(UnityEngine.UI.Image img)
        {
            return img != null && img.gameObject.activeSelf && img.enabled && img.color.a > 0.005f;
        }

        public void SetHitBloodVisible(bool visible) => SetPlayerHitVisible(visible);
        public void SetSpiderBiteVisible(bool visible) => SetBitenVisible(visible);

        public void SetPlayerHitVisible(bool visible)
        {
            _hitBloodActive = visible;
            if (_bloodScreenPlayerHit != null)
            {
                _bloodScreenPlayerHit.style.opacity = visible ? 1f : 0f;
                _bloodScreenPlayerHit.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
                SetVisible(_bloodScreenPlayerHit, visible);
                if (visible) _bloodScreenPlayerHit.BringToFront();
            }
        }

        public void SetBitenVisible(bool visible)
        {
            _spiderBiteActive = visible;
            SetVisible(_bloodScreenBiten, visible);
        }

        public void SetDay4BloodVisible(bool visible)
        {
            _day4BloodActive = visible;
            SetVisible(_bloodScreenDay4, visible);
        }

        public void SetBloodScreenAlpha(float alpha)
        {
            _bloodScreenAlpha = Mathf.Clamp01(alpha);
            if (_bloodScreen != null)
            {
                _bloodScreen.style.unityBackgroundImageTintColor = new StyleColor(new Color(1f, 0f, 0f, _bloodScreenAlpha));
                SetVisible(_bloodScreen, _bloodScreenAlpha > 0.005f);
            }
        }

        public void SetBlackStartAlpha(float alpha)
        {
            _manualBlackAlpha = true;
            _manualBlackAlphaValue = Mathf.Clamp01(alpha);
            if (_blackStart != null)
            {
                _blackStart.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, _manualBlackAlphaValue));
                _blackStart.style.opacity = 1f;
                SetVisible(_blackStart, _manualBlackAlphaValue > 0.01f);
                _blackStart.SendToBack();
            }
        }

        public void SetMainHudVisible(bool visible)
        {
            SetVisible(_mainUI, visible && !_endingHidden);
            if (InputAssetManager.Instance.TouchControlsActive)
                SetVisible(_touchControlsRoot, visible && !_endingHidden && !Paused.IsPaused);
        }

        private void SyncBloodScreens()
        {
            if (_bloodScreen != null)
            {
                float alpha = _screenEffectsRef != null ? Mathf.Max(_bloodScreenAlpha, Mathf.Clamp01(_screenEffectsRef.Blood)) : _bloodScreenAlpha;
                _bloodScreen.style.unityBackgroundImageTintColor = new StyleColor(new Color(1f, 0f, 0f, alpha));
                SetVisible(_bloodScreen, alpha > 0.005f);
            }
            if (_bloodScreenBiten != null)
                SetVisible(_bloodScreenBiten, _spiderBiteActive || (_screenEffectsRef != null && IsImageVisible(_screenEffectsRef.BloodBitenScreen)));
            if (_bloodScreenPlayerHit != null)
                SetVisible(_bloodScreenPlayerHit, _hitBloodActive || (_screenEffectsRef != null && IsImageVisible(_screenEffectsRef.BloodScreenHit)));
            if (_bloodScreenDay4 != null)
                SetVisible(_bloodScreenDay4, _day4BloodActive || (_daysRef != null && _daysRef.CurrentDay >= 4f && _daysRef.CurrentDay < 5f) || (_screenEffectsRef != null && IsImageVisible(_screenEffectsRef.BloodScreenDay4)));
        }

        public void ShowDayBanner(int dayIndex, float alpha)
        {
            _activeDayIndex = dayIndex;
            _activeDayAlpha = Mathf.Clamp01(alpha);
            if (_dayBanners == null) return;

            for (int i = 0; i < _dayBanners.Length; i++)
            {
                var banner = _dayBanners[i];
                if (banner == null) continue;
                bool active = (i + 1) == _activeDayIndex && _activeDayIndex >= 1 && _activeDayIndex <= 5 && _activeDayAlpha > 0.005f;
                if (active)
                {
                    banner.RemoveFromClassList("hidden");
                    banner.style.display = DisplayStyle.Flex;
                    banner.style.opacity = _activeDayAlpha;
                    banner.style.unityBackgroundImageTintColor = new StyleColor(Color.white);
                }
                else
                {
                    banner.style.display = DisplayStyle.None;
                    banner.style.opacity = 0f;
                    SetVisible(banner, false);
                }
            }

            if (_activeDayIndex >= 1 && _activeDayIndex <= 5 && _activeDayAlpha > 0.005f)
            {
                // Keep BlackScreenStart strictly behind DaysUITexts (pure UI Toolkit layering).
                _blackStart?.SendToBack();
                _daysUITexts?.BringToFront();
                _blackEnd?.BringToFront();
                _bloodScreenEnd?.BringToFront();
                _gameOverText?.BringToFront();
                _theEndText?.BringToFront();
            }
        }

        private void SyncBlackAndBanners()
        {
            if (_endingBlackSpeed > 0f)
                _endingBlackAlpha = Mathf.MoveTowards(_endingBlackAlpha, _endingBlackTarget, _endingBlackSpeed * Time.unscaledDeltaTime);
            if (_gameOverTextSpeed > 0f)
                _gameOverTextAlpha = Mathf.MoveTowards(_gameOverTextAlpha, _gameOverTextTarget, _gameOverTextSpeed * Time.unscaledDeltaTime);

            if (_daysRef != null)
            {
                if (_daysRef.ActiveDayBanner > 0 && _daysRef.ValueFade > 0.005f)
                    ShowDayBanner(_daysRef.ActiveDayBanner, _daysRef.ValueFade);
                else if (_activeDayIndex > 0 && _daysRef.ValueFade <= 0.005f)
                    ShowDayBanner(0, 0f);

                // Drive BlackScreenStart (strictly BEHIND DayBanner1..5). If DeathSequence is explicitly fading, keep manual alpha.
                if (_blackStart != null)
                {
                    float startAlpha = _manualBlackAlpha ? _manualBlackAlphaValue : Mathf.Clamp01(_daysRef.ActiveBlackAlpha);
                    _blackStart.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, startAlpha));
                    _blackStart.style.opacity = 1f;
                    SetVisible(_blackStart, startAlpha > 0.01f);
                    _blackStart.SendToBack();
                    if (_manualBlackAlpha && _daysRef.ActiveDayBanner > 0)
                        _manualBlackAlpha = false;
                }
            }

            float legacyGameOverAlpha = 0f;
            bool legacyGameOverActive = _gameoversRef != null && _gameoversRef.TextEnd != null && _gameoversRef.TextEnd.activeSelf;
            if (legacyGameOverActive)
            {
                var goImg = _gameoversRef.TextEnd.GetComponent<UnityEngine.UI.Image>();
                legacyGameOverAlpha = goImg != null ? Mathf.Clamp01(goImg.color.a * goImg.canvasRenderer.GetAlpha()) : 1f;
            }
            float gameOverAlpha = Mathf.Max(_gameOverTextAlpha, legacyGameOverAlpha);
            bool showGameOverText = gameOverAlpha > 0.005f;
            SetVisible(_gameOverText, showGameOverText);
            if (_gameOverText != null && showGameOverText)
                _gameOverText.style.opacity = Mathf.Clamp01(gameOverAlpha);

            bool showEndBlood = _endingBloodVisible || (_screenEffectsRef != null && IsImageVisible(_screenEffectsRef.BloodScreenGameover));
            SetVisible(_bloodScreenEnd, showEndBlood);

            bool showTheEnd = _theEndVisible || (_escapesRef != null && _escapesRef.TheEndT != null && _escapesRef.TheEndT.activeSelf);
            SetVisible(_theEndText, showTheEnd);

            if (_blackEnd != null)
            {
                float blackAlpha = _endingBlackAlpha;
                if (_gameoversRef != null && IsImageVisible(_gameoversRef.Black))
                    blackAlpha = Mathf.Max(blackAlpha, _gameoversRef.Black.color.a * _gameoversRef.Black.canvasRenderer.GetAlpha());
                if (_escapesRef != null && IsImageVisible(_escapesRef.Black))
                    blackAlpha = Mathf.Max(blackAlpha, _escapesRef.Black.color.a * _escapesRef.Black.canvasRenderer.GetAlpha());
                SetVisible(_blackEnd, blackAlpha > 0.01f);
                if (blackAlpha > 0.01f)
                    _blackEnd.style.opacity = Mathf.Clamp01(blackAlpha);
            }

            if (_endingHidden)
            {
                _blackEnd?.BringToFront();
                _bloodScreenEnd?.BringToFront();
                _gameOverText?.BringToFront();
                _theEndText?.BringToFront();
            }
        }

        private void SyncHUDState()
        {
            bool inBedWakeAnim = _daysRef != null && _daysRef.PlayerBedAnim != null &&
                _daysRef.PlayerBedAnim.transform.parent != null &&
                _daysRef.PlayerBedAnim.transform.parent.gameObject.activeSelf;

            bool hidingBed = _statusRef != null && (_statusRef.InBed1 || _statusRef.InBed2 || _statusRef.InBed3 || _statusRef.InBed4 || _statusRef.InBed5);
            bool killedOrScared = _statusRef != null && (_statusRef.Killed || _statusRef.IsJumpscared);

            SetVisible(_mainUI, !inBedWakeAnim && !hidingBed && !killedOrScared && !_endingHidden);
            SetVisible(_sleepSkipBtn, inBedWakeAnim && !hidingBed && !Paused.IsPaused && !_endingHidden && Time.timeScale < 5f);

            // Timer
            if (_timerLabel != null && _statusRef != null)
            {
                bool showTimer = PlayerPrefs.GetInt(GameSettingsKeys.GameTimer, 0) == 1;
                SetVisible(_timerLabel, showTimer);
                if (showTimer && _statusRef.TimerText != null)
                    _timerLabel.text = _statusRef.TimerText.text;
            }

            // Crosshair & interaction reticle:
            // Standalone (Win/Linux/Mac): 'E' inside a circle (RingDoor.png) replaces the dot when hovering interactable.
            // Mobile (Android/iOS): simple dot (ScreenDot.png) inside a circular ring border when hovering interactable.
            bool useTouch = InputAssetManager.Instance.TouchControlsActive;
            bool showRing = (_pickRayRef != null && (_pickRayRef.IsHoveringItem || (_pickRayRef.Ring != null && _pickRayRef.Ring.activeSelf)))
                || (_doorRayRef != null && (_doorRayRef.IsHoveringDoor || (_doorRayRef.Ring != null && _doorRayRef.Ring.activeSelf)));
            SetVisible(_doorHighlight, showRing);
            SetVisible(_othersHighlight, false);
            bool showDot = !Paused.IsPaused && !hidingBed && (useTouch || !showRing);
            SetVisible(_crosshair, showDot);

            // Highlights & need hints (pure C# state first, legacy TMP fallback).
            if (_itemHighlightText != null)
            {
                bool showItem = _pickRayRef != null && _pickRayRef.IsItemHighlightVisible;
                if (showItem)
                {
                    SetVisible(_itemHighlightText, true);
                    _itemHighlightText.text = _pickRayRef.ItemHighlightText;
                }
                else SyncTmpToLabel(_pickRayRef?.T_HighlightItem, _itemHighlightText);
            }
            if (_needHintText != null)
            {
                bool showNeed = _pickRayRef != null && _pickRayRef.IsNeedHintVisible;
                if (showNeed)
                {
                    SetVisible(_needHintText, true);
                    _needHintText.text = _pickRayRef.NeedHintText;
                }
                else SyncTmpToLabel(_pickRayRef?.T_NeedShit, _needHintText);
            }

            // Manual overlay
            SetVisible(_manualOverlay, _pickRayRef != null && (_pickRayRef.IsManualVisible || (_pickRayRef.ManualUI != null && _pickRayRef.ManualUI.activeSelf)));

            // Ammo
            if (_pickRayRef != null)
            {
                bool holdingShotgun = _pickRayRef.IsShotgunVisible || (_pickRayRef.ShootB2 != null && _pickRayRef.ShootB2.activeSelf);
                bool canDrop = _pickRayRef.IsDropVisible || (_pickRayRef.Drop1 != null && _pickRayRef.Drop1.activeSelf);
                bool showTaser = _pickRayRef.IsTaserVisible || (_pickRayRef.ShootT != null && _pickRayRef.ShootT.activeSelf);
                bool showGrenade = _pickRayRef.IsGrenadeVisible || (_pickRayRef.ThrowG != null && _pickRayRef.ThrowG.activeSelf);
                SetVisible(_ammoUI, holdingShotgun);
                SetVisible(_ammo1, holdingShotgun && _pickRayRef.AmmoAmount >= 1f);
                SetVisible(_ammo2, holdingShotgun && _pickRayRef.AmmoAmount >= 2f);

                SetVisible(_dropHint, !useTouch && canDrop);
                SetVisible(_shootGun, !useTouch && holdingShotgun);
                SetVisible(_shootTaser, !useTouch && showTaser);
                SetVisible(_throwGrenade, !useTouch && showGrenade);
            }

            // Trap removal & Shovel dig & Fuel tank progress
            if (_trapRayRef != null)
            {
                SetVisible(_removeBearTrap, _trapRayRef.IsTrapRemovalVisible);
                if (_bearTrapFill != null)
                    _bearTrapFill.style.width = Length.Percent(Mathf.Clamp01(_trapRayRef.ValueClock) * 100f);

                SetVisible(_digDirtAction, _trapRayRef.IsShovelDigVisible);
                if (_digProgressFill != null)
                    _digProgressFill.style.width = Length.Percent(Mathf.Clamp01(_trapRayRef.ValueShovel) * 100f);
            }

            TankHandler activeTank = null;
            if (_pickRayRef != null)
            {
                if (_pickRayRef.BoatTank != null && (_pickRayRef.IsFuelBoatVisible || (_pickRayRef.BoatTank.UIForTask != null && _pickRayRef.BoatTank.UIForTask.activeSelf)))
                    activeTank = _pickRayRef.BoatTank;
                else if (_pickRayRef.HeliTank != null && (_pickRayRef.IsFuelHeliVisible || (_pickRayRef.HeliTank.UIForTask != null && _pickRayRef.HeliTank.UIForTask.activeSelf)))
                    activeTank = _pickRayRef.HeliTank;
            }
            SetVisible(_fuelTaskAction, activeTank != null);
            if (activeTank != null && _fuelProgressFill != null)
                _fuelProgressFill.style.width = Length.Percent(Mathf.Clamp01(activeTank.AmountIn) * 100f);

            // Vehicle & Ladder buttons
            SetVisible(_boatStartBtn, _boatTriggerRef != null && (_boatTriggerRef.IsStartVisible || (_boatTriggerRef.StartB != null && _boatTriggerRef.StartB.activeSelf)));
            SetVisible(_heliStartBtn, _heliManagerRef != null && (_heliManagerRef.IsStartVisible || (_heliManagerRef.UIStart != null && _heliManagerRef.UIStart.activeSelf)));
            SetVisible(_cartForwardBtn, _cartManagerRef != null && (_cartManagerRef.IsForwardVisible || (_cartManagerRef.ForwardB != null && _cartManagerRef.ForwardB.activeSelf)));
            SetVisible(_cartReverseBtn, _cartManagerRef != null && (_cartManagerRef.IsReverseVisible || (_cartManagerRef.ReverseB != null && _cartManagerRef.ReverseB.activeSelf)));
            SetVisible(_ladderClimbBtn, _ladderRef != null && (_ladderRef.IsClimbVisible || (_ladderRef.LadderInteractive != null && _ladderRef.LadderInteractive.activeSelf)));

            // Auto-release any hold capture whose task button became hidden while held.
            for (int i = _activeHoldCaptures.Count - 1; i >= 0; i--)
            {
                var entry = _activeHoldCaptures[i];
                if (entry.el == null || entry.el.ClassListContains("hidden") || entry.el.resolvedStyle.display == DisplayStyle.None)
                {
                    _activeHoldCaptures.RemoveAt(i);
                    if (entry.el != null && entry.el.HasPointerCapture(entry.pointerId))
                        entry.el.ReleasePointer(entry.pointerId);
                    _root?.panel?.ReleasePointer(entry.pointerId);
                    entry.onHold?.Invoke(false);
                }
            }

            // Hide spot buttons (Bed / Cart / Helicopter)
            BedHide activeBed = GetActiveBedHide();
            bool bedVisible = activeBed != null && (activeBed.IsPromptVisible || (activeBed.ButtonSprite != null && activeBed.ButtonSprite.gameObject.activeSelf && activeBed.ButtonSprite.enabled));
            SetVisible(_bedActionBtn, bedVisible);
            if (activeBed != null && _bedActionBtn != null)
            {
                Sprite s = activeBed.CurrentPromptSprite != null ? activeBed.CurrentPromptSprite : (activeBed.ButtonSprite != null ? activeBed.ButtonSprite.sprite : null);
                if (s != null) _bedActionBtn.style.backgroundImage = new StyleBackground(s);
            }

            bool cartVisible = _cartHideRef != null && (_cartHideRef.IsPromptVisible || (_cartHideRef.ButtonSprite != null && _cartHideRef.ButtonSprite.gameObject.activeSelf && _cartHideRef.ButtonSprite.enabled));
            SetVisible(_cartHideBtn, cartVisible);
            if (_cartHideRef != null && _cartHideBtn != null)
            {
                Sprite s = _cartHideRef.CurrentPromptSprite != null ? _cartHideRef.CurrentPromptSprite : (_cartHideRef.ButtonSprite != null ? _cartHideRef.ButtonSprite.sprite : null);
                if (s != null) _cartHideBtn.style.backgroundImage = new StyleBackground(s);
            }

            bool heliVisible = _heliHideRef != null && (_heliHideRef.IsPromptVisible || (_heliHideRef.ButtonSprite != null && _heliHideRef.ButtonSprite.gameObject.activeSelf && _heliHideRef.ButtonSprite.enabled));
            SetVisible(_heliHideBtn, heliVisible);
            if (_heliHideRef != null && _heliHideBtn != null)
            {
                Sprite s = _heliHideRef.CurrentPromptSprite != null ? _heliHideRef.CurrentPromptSprite : (_heliHideRef.ButtonSprite != null ? _heliHideRef.ButtonSprite.sprite : null);
                if (s != null) _heliHideBtn.style.backgroundImage = new StyleBackground(s);
            }
        }

        private void SyncTouchHUD()
        {
            if (!InputAssetManager.Instance.TouchControlsActive || _touchControlsRoot == null) return;

            bool inBedWakeAnim = _daysRef != null && _daysRef.PlayerBedAnim != null &&
                _daysRef.PlayerBedAnim.transform.parent != null &&
                _daysRef.PlayerBedAnim.transform.parent.gameObject.activeSelf;
            bool hidingBed = _statusRef != null && (_statusRef.InBed1 || _statusRef.InBed2 || _statusRef.InBed3 || _statusRef.InBed4 || _statusRef.InBed5);
            bool hide = _endingHidden || Paused.IsPaused || inBedWakeAnim || hidingBed ||
                (_statusRef != null && (_statusRef.Killed || _statusRef.IsJumpscared || _statusRef.TimerStopped));

            SetVisible(_touchControlsRoot, !hide);
            SetVisible(_touchLookArea, !hide);
            if (hide)
            {
                ReleaseAllPointerCaptures();
                InputAssetManager.Instance.SetTouchPrimaryInteract(false);
                return;
            }

            // Crouch icon swap using enhanced SVGs (stand.svg / crouch.svg)
            bool isCrouched = (_playerCrouchRef != null && _playerCrouchRef.IsCrouched)
                || (_crouchHolderRef != null && _crouchHolderRef.IsCrouched);
            if (_touchCrouchIcon != null && _lastCrouchedIconState != isCrouched)
            {
                _lastCrouchedIconState = isCrouched;
                _touchCrouchIcon.EnableInClassList("touch-crouch-icon--crouched", isCrouched);
                _touchCrouchIcon.EnableInClassList("touch-crouch-icon--standing", !isCrouched);
            }

            // Grab button: Android & iOS only — completely hidden when nothing interactable is targeted.
            bool canGrab = (_pickRayRef != null && (_pickRayRef.IsHoveringItem || (_pickRayRef.Ring != null && _pickRayRef.Ring.activeSelf)))
                || (_doorRayRef != null && (_doorRayRef.IsHoveringDoor || (_doorRayRef.Ring != null && _doorRayRef.Ring.activeSelf)));
            SetVisible(_touchGrabButton, canGrab);
            _touchGrabButton?.EnableInClassList("touch-grab-btn--active", canGrab);
            if (!canGrab && _grabPointerId != -1)
            {
                int id = _grabPointerId;
                _grabPointerId = -1;
                if (_touchGrabButton != null && _touchGrabButton.HasPointerCapture(id))
                    _touchGrabButton.ReleasePointer(id);
                _root?.panel?.ReleasePointer(id);
                InputAssetManager.Instance.SetTouchPrimaryInteract(false);
                InputAssetManager.Instance.SetTouchSecondaryInteract(false);
            }

            // Drop button
            bool canDrop = _pickRayRef != null && (_pickRayRef.IsDropVisible || (_pickRayRef.Drop1 != null && _pickRayRef.Drop1.activeSelf));
            SetVisible(_touchDropButton, canDrop);

            // Weapon button (Shotgun / Taser / Grenade)
            bool showShotgun = _pickRayRef != null && (_pickRayRef.IsShotgunVisible || (_pickRayRef.ShootB2 != null && _pickRayRef.ShootB2.activeSelf));
            bool showTaser = _pickRayRef != null && (_pickRayRef.IsTaserVisible || (_pickRayRef.ShootT != null && _pickRayRef.ShootT.activeSelf));
            bool showGrenade = _pickRayRef != null && (_pickRayRef.IsGrenadeVisible || (_pickRayRef.ThrowG != null && _pickRayRef.ThrowG.activeSelf));
            bool showWeapon = showShotgun || showTaser || showGrenade;
            SetVisible(_touchWeaponButton, showWeapon);
            if (_touchWeaponLabel != null && showWeapon)
                _touchWeaponLabel.text = showGrenade ? "THROW" : "SHOOT";
        }

        private BedHide GetActiveBedHide()
        {
            if (_bedHides == null) return null;
            for (int i = 0; i < _bedHides.Length; i++)
            {
                var b = _bedHides[i];
                if (b != null && (b.IsPromptVisible || (b.ButtonSprite != null && b.ButtonSprite.gameObject.activeSelf)))
                    return b;
            }
            return null;
        }

        private void OnBedHideClicked()
        {
            var bed = GetActiveBedHide();
            bed?.RequestHideToggle();
        }

        public void SyncPauseMenu(bool isPaused)
        {
            if (!_bound) return;
            if (isPaused)
                ReleaseAllPointerCaptures();
            SetVisible(_pauseMenu, isPaused);
            if (!isPaused)
            {
                SetVisible(_keybindMenu, false);
                SetVisible(_areYouSureQuit, false);
                SetVisible(_areYouSureRestart, false);
            }
            else
            {
                RefreshGameInfoLabels();
            }
        }

        public void HideForEnding()
        {
            _endingHidden = true;
            ReleaseAllPointerCaptures();
            SetVisible(_mainUI, false);
            SetVisible(_touchControlsRoot, false);
            SetVisible(_touchLookArea, false);
            SetVisible(_sleepSkipBtn, false);
            SetVisible(_bedActionBtn, false);
            SetVisible(_cartHideBtn, false);
            SetVisible(_heliHideBtn, false);
            InputAssetManager.Instance.ClearTouchState();
        }

        public void SetEndingBlackAlpha(float alpha)
        {
            _endingBlackAlpha = Mathf.Clamp01(alpha);
            _endingBlackTarget = _endingBlackAlpha;
            _endingBlackSpeed = 0f;
            if (_endingBlackAlpha > 0.01f)
                HideForEnding();
        }

        public void FadeEndingBlackAlpha(float alpha, float duration)
        {
            _endingBlackTarget = Mathf.Clamp01(alpha);
            _endingBlackSpeed = duration > 0.001f ? Mathf.Abs(_endingBlackTarget - _endingBlackAlpha) / duration : 1000f;
            if (_endingBlackSpeed <= 0f)
                _endingBlackAlpha = _endingBlackTarget;
            if (_endingBlackTarget > 0.01f || _endingBlackAlpha > 0.01f)
                HideForEnding();
        }

        public void SetTheEndVisible(bool visible)
        {
            _theEndVisible = visible;
            if (visible)
                HideForEnding();
        }

        public void SetGameOverTextAlpha(float alpha)
        {
            _gameOverTextAlpha = Mathf.Clamp01(alpha);
            _gameOverTextTarget = _gameOverTextAlpha;
            _gameOverTextSpeed = 0f;
            if (_gameOverTextAlpha > 0.005f)
                HideForEnding();
        }

        public void FadeGameOverTextAlpha(float alpha, float duration)
        {
            _gameOverTextTarget = Mathf.Clamp01(alpha);
            _gameOverTextSpeed = duration > 0.001f ? Mathf.Abs(_gameOverTextTarget - _gameOverTextAlpha) / duration : 1000f;
            if (_gameOverTextSpeed <= 0f)
                _gameOverTextAlpha = _gameOverTextTarget;
        }

        public void SetEndingBloodVisible(bool visible)
        {
            _endingBloodVisible = visible;
            if (visible)
                HideForEnding();
        }

        public void ShowGameOver()
        {
            HideForEnding();
            SetEndingBlackAlpha(1f);
            SetEndingBloodVisible(true);
            SetGameOverTextAlpha(1f);
        }

        public void ShowTheEnd()
        {
            HideForEnding();
            SetEndingBlackAlpha(1f);
            SetTheEndVisible(true);
        }

        public void RefreshGameInfoLabels()
        {
            string[] diffs = { "Easy", "Normal", "Hard", "Extreme", "Impossible" };
            int d = Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.Difficulty, 1), 0, 4);
            string diff = "Difficulty : " + diffs[d];
            string granny = PlayerPrefs.GetInt(GameSettingsKeys.GrannyEnabled, 1) == 1
                ? (PlayerPrefs.GetInt(GameSettingsKeys.GrannyWeapon, 0) == 1 ? "Granny : On (Grenades)" : "Granny : On (Bat)")
                : "Granny : Off";
            string grandpa = PlayerPrefs.GetInt(GameSettingsKeys.GrandpaEnabled, 1) == 1
                ? (PlayerPrefs.GetInt(GameSettingsKeys.GrandpaWeapon, 0) == 1 ? "Grandpa : On (Shotgun)" : "Grandpa : On (Cane)")
                : "Grandpa : Off";
            string slendrina = PlayerPrefs.GetInt(GameSettingsKeys.SlendrinaEnabled, 0) != 0 ? "Slendrina : On" : "Slendrina : Off";
            string extras = PlayerPrefs.GetInt(GameSettingsKeys.ExtrasEnabled, 0) != 0 ? "Extras : On" : "Extras : Off";
            string preset = _pausedRef != null && _pausedRef.Data_Preset != null ? _pausedRef.Data_Preset.text : ("Preset : " + (PlayerPrefs.GetInt(GameSettingsKeys.Preset, 0) + 1));

            SetLabel(_statDiff, diff); SetLabel(_vStatDiff, diff);
            SetLabel(_statGranny, granny); SetLabel(_vStatGranny, granny);
            SetLabel(_statGrandpa, grandpa); SetLabel(_vStatGrandpa, grandpa);
            SetLabel(_statSlendrina, slendrina); SetLabel(_vStatSlendrina, slendrina);
            SetLabel(_statPreset, preset); SetLabel(_vStatPreset, preset);
            SetLabel(_statExtras, extras); SetLabel(_vStatExtras, extras);
        }

        private void RefreshKeybindPanel()
        {
            if (_keyBindRef == null) return;
            int tab = Mathf.Clamp(Mathf.RoundToInt(_keyBindRef.CurrentKeyBindTab), 0, 4);
            string[] titles = { "Primary Interaction", "Secondary Interaction", "Drop Item", "Crouch", "Use Weapon" };
            SetLabel(_kbActionTitle, titles[tab]);
            if (!_keyBindRef.WaitingForKey && _kbRebindBtn != null)
                _kbRebindBtn.text = InputAssetManager.Instance.GetSlotDisplayName(tab);
            SetVisible(_kbSaveEnterText, _keyBindRef.PressEnterText != null && _keyBindRef.PressEnterText.activeSelf);
        }

        private static void SyncTmpToLabel(GameObject go, Label lbl)
        {
            if (lbl == null) return;
            bool show = go != null && go.activeSelf;
            SetVisible(lbl, show);
            if (show)
            {
                var tmp = go.GetComponent<TMPro.TMP_Text>();
                if (tmp != null) lbl.text = tmp.text;
            }
        }

        private void BindBtn(string name, Action action)
        {
            var btn = _root?.Q<Button>(name);
            if (btn != null && action != null) btn.clicked += action;
        }

        private void BindHoldElement(VisualElement el, Action<bool> onHold)
        {
            if (el == null || onHold == null) return;
            el.RegisterCallback<PointerDownEvent>(evt =>
            {
                onHold(true);
                el.CapturePointer(evt.pointerId);
                _activeHoldCaptures.Add((el, evt.pointerId, onHold));
                evt.StopPropagation();
            });
            el.RegisterCallback<PointerUpEvent>(evt =>
            {
                RemoveHoldCapture(el, evt.pointerId);
                onHold(false);
                if (el.HasPointerCapture(evt.pointerId)) el.ReleasePointer(evt.pointerId);
                evt.StopPropagation();
            });
            el.RegisterCallback<PointerCancelEvent>(evt =>
            {
                RemoveHoldCapture(el, evt.pointerId);
                onHold(false);
                if (el.HasPointerCapture(evt.pointerId)) el.ReleasePointer(evt.pointerId);
            });
            el.RegisterCallback<PointerCaptureOutEvent>(evt =>
            {
                RemoveHoldCapture(el, evt.pointerId);
                onHold(false);
            });
        }

        private void RemoveHoldCapture(VisualElement el, int pointerId)
        {
            for (int i = _activeHoldCaptures.Count - 1; i >= 0; i--)
            {
                if (_activeHoldCaptures[i].el == el && _activeHoldCaptures[i].pointerId == pointerId)
                    _activeHoldCaptures.RemoveAt(i);
            }
        }

        private static void SetLabel(Label lbl, string text)
        {
            if (lbl != null) lbl.text = text;
        }

        private static void SetVisible(VisualElement el, bool visible)
        {
            if (el == null) return;
            el.EnableInClassList("hidden", !visible);
        }
    }
}
