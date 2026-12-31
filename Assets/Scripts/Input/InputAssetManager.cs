using System;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
#endif
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Granny2Enhanced.Input
{
    [DefaultExecutionOrder(-500)]
    public class InputAssetManager : MonoBehaviour
    {
        public enum RebindSlot
        {
            PrimaryInteract = 0,
            SecondaryInteract = 1,
            Drop = 2,
            Crouch = 3,
            Weapon = 4
        }

        public const string DefaultAssetResourcePath = "Input/GameInputActions";
        private const string PlayerMapName = "Player";
        private const string UIMapName = "UI";
        private const string KeyboardMouseGroup = "Keyboard&Mouse";

        private static InputAssetManager _instance;
        public static InputAssetManager Instance
        {
            get
            {
                if (_instance == null)
                    EnsureInstance();
                return _instance;
            }
        }

#if ENABLE_INPUT_SYSTEM
        [Header("Input Action Asset")]
        [SerializeField] private InputActionAsset inputActions;
        public InputActionAsset InputActions => inputActions;

        // Player Actions
        public InputAction MoveAction { get; private set; }
        public InputAction LookAction { get; private set; }
        public InputAction PrimaryInteractAction { get; private set; }
        public InputAction HideAction { get; private set; }
        public InputAction SecondaryInteractAction { get; private set; }
        public InputAction DropAction { get; private set; }
        public InputAction CrouchAction { get; private set; }
        public InputAction WeaponAction { get; private set; }
        public InputAction PauseAction { get; private set; }
        public InputAction SkipWakeupAction { get; private set; }
        public InputAction ToggleTimerAction { get; private set; }
        public InputAction ToggleGameInfoAction { get; private set; }
        public InputAction DismissNoteAction { get; private set; }

        // UI Actions
        public InputAction UINavigateAction { get; private set; }
        public InputAction UISubmitAction { get; private set; }
        public InputAction UICancelAction { get; private set; }
        public InputAction UIPointAction { get; private set; }
        public InputAction UIClickAction { get; private set; }
        public InputAction UIScrollWheelAction { get; private set; }
        public InputAction UIMiddleClickAction { get; private set; }
        public InputAction UIRightClickAction { get; private set; }
        public InputAction UITrackedPositionAction { get; private set; }
        public InputAction UITrackedOrientationAction { get; private set; }

        private InputActionMap _playerMap;
        private InputActionMap _uiMap;
#endif

        public event Action OnBindingsChanged;

#if UNITY_ANDROID || UNITY_IOS
        // Frame-latched touch state matching Granny 3 Evolved (reliable across multi-touch & UI Toolkit).
        private Vector2 _touchMoveInput;
        private Vector2 _pendingTouchLookDelta;
        private Vector2 _frameTouchLookDelta;
        private bool _pendingTouchPrimaryPress;
        private bool _frameTouchPrimaryPress;
        private bool _touchPrimaryHeld;
        private bool _pendingTouchSecondaryPress;
        private bool _frameTouchSecondaryPress;
        private bool _touchSecondaryHeld;
        private bool _pendingTouchDrop;
        private bool _frameTouchDrop;
        private bool _pendingTouchCrouch;
        private bool _frameTouchCrouch;
        private bool _pendingTouchWeapon;
        private bool _frameTouchWeapon;
        private bool _pendingTouchPause;
        private bool _frameTouchPause;
        private bool _pendingTouchDismissNote;
        private bool _frameTouchDismissNote;
        private bool _pendingTouchSkipWakeup;
        private bool _frameTouchSkipWakeup;
#endif

        private bool _initialized;

        public bool TouchControlsActive
        {
            get
            {
#if UNITY_ANDROID || UNITY_IOS
                return true;
#else
                return false;
#endif
            }
        }

#if UNITY_ANDROID || UNITY_IOS
        public Vector2 MoveInput
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Vector2 move = (MoveAction != null ? MoveAction.ReadValue<Vector2>() : Vector2.zero) + _touchMoveInput;
#else
                Vector2 move = _touchMoveInput;
#endif
                return move.sqrMagnitude > 1f ? move.normalized : move;
            }
        }

        public Vector2 LookInput
        {
            get
            {
                Vector2 actionLook = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
                // Ignore raw Touchscreen/Mouse pointer deltas on mobile so touch look comes exclusively
                // from TouchLookArea without being dropped by activeControl or double-added on button taps.
                if (LookAction != null && LookAction.activeControl != null &&
                    LookAction.activeControl.device is not Touchscreen &&
                    LookAction.activeControl.device is not Mouse)
                {
                    actionLook = LookAction.ReadValue<Vector2>();
                }
#endif
                return actionLook + _frameTouchLookDelta;
            }
        }

        public bool PrimaryInteractPressed =>
#if ENABLE_INPUT_SYSTEM
            (PrimaryInteractAction != null && PrimaryInteractAction.WasPressedThisFrame()) || _frameTouchPrimaryPress;
#else
            _frameTouchPrimaryPress;
#endif

        public bool PrimaryInteractHeld =>
#if ENABLE_INPUT_SYSTEM
            (PrimaryInteractAction != null && PrimaryInteractAction.IsPressed()) || _touchPrimaryHeld;
#else
            _touchPrimaryHeld;
#endif

        public bool HidePressed =>
#if ENABLE_INPUT_SYSTEM
            HideAction != null && HideAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool SecondaryInteractPressed =>
#if ENABLE_INPUT_SYSTEM
            (SecondaryInteractAction != null && SecondaryInteractAction.WasPressedThisFrame()) || _frameTouchSecondaryPress;
#else
            _frameTouchSecondaryPress;
#endif

        public bool SecondaryInteractHeld =>
#if ENABLE_INPUT_SYSTEM
            (SecondaryInteractAction != null && SecondaryInteractAction.IsPressed()) || _touchSecondaryHeld;
#else
            _touchSecondaryHeld;
#endif

        public bool DropPressed =>
#if ENABLE_INPUT_SYSTEM
            (DropAction != null && DropAction.WasPressedThisFrame()) || _frameTouchDrop;
#else
            _frameTouchDrop;
#endif

        public bool CrouchPressed =>
#if ENABLE_INPUT_SYSTEM
            (CrouchAction != null && CrouchAction.WasPressedThisFrame()) || _frameTouchCrouch;
#else
            _frameTouchCrouch;
#endif

        public bool WeaponPressed =>
#if ENABLE_INPUT_SYSTEM
            (WeaponAction != null && WeaponAction.WasPressedThisFrame()) || _frameTouchWeapon;
#else
            _frameTouchWeapon;
#endif

        public bool PausePressed =>
#if ENABLE_INPUT_SYSTEM
            (PauseAction != null && PauseAction.WasPressedThisFrame()) || _frameTouchPause;
#else
            _frameTouchPause;
#endif

        public bool SkipWakeupPressed =>
#if ENABLE_INPUT_SYSTEM
            (SkipWakeupAction != null && SkipWakeupAction.WasPressedThisFrame()) || _frameTouchSkipWakeup;
#else
            _frameTouchSkipWakeup;
#endif

        public bool ToggleTimerPressed =>
#if ENABLE_INPUT_SYSTEM
            ToggleTimerAction != null && ToggleTimerAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool ToggleGameInfoPressed =>
#if ENABLE_INPUT_SYSTEM
            ToggleGameInfoAction != null && ToggleGameInfoAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool DismissNotePressed =>
#if ENABLE_INPUT_SYSTEM
            (DismissNoteAction != null && DismissNoteAction.WasPressedThisFrame()) || _frameTouchDismissNote;
#else
            _frameTouchDismissNote;
#endif
#else
        // PC / Standalone: 100% pure New Input System InputActions (completely unaffected by mobile touch).
        public Vector2 MoveInput
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Vector2 move = MoveAction != null ? MoveAction.ReadValue<Vector2>() : Vector2.zero;
                return move.sqrMagnitude > 1f ? move.normalized : move;
#else
                return Vector2.zero;
#endif
            }
        }

        public Vector2 LookInput
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                if (LookAction == null || LookAction.activeControl == null)
                    return Vector2.zero;
                var device = LookAction.activeControl.device;
                if ((device is Mouse || device is Pointer) && IsPointerOverAnyUI())
                    return Vector2.zero;
                return LookAction.ReadValue<Vector2>();
#else
                return Vector2.zero;
#endif
            }
        }

        public bool PrimaryInteractPressed =>
#if ENABLE_INPUT_SYSTEM
            PrimaryInteractAction != null && PrimaryInteractAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool PrimaryInteractHeld =>
#if ENABLE_INPUT_SYSTEM
            PrimaryInteractAction != null && PrimaryInteractAction.IsPressed();
#else
            false;
#endif

        public bool HidePressed =>
#if ENABLE_INPUT_SYSTEM
            HideAction != null && HideAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool SecondaryInteractPressed =>
#if ENABLE_INPUT_SYSTEM
            SecondaryInteractAction != null && SecondaryInteractAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool SecondaryInteractHeld =>
#if ENABLE_INPUT_SYSTEM
            SecondaryInteractAction != null && SecondaryInteractAction.IsPressed();
#else
            false;
#endif

        public bool DropPressed =>
#if ENABLE_INPUT_SYSTEM
            DropAction != null && DropAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool CrouchPressed =>
#if ENABLE_INPUT_SYSTEM
            CrouchAction != null && CrouchAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool WeaponPressed =>
#if ENABLE_INPUT_SYSTEM
            WeaponAction != null && WeaponAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool PausePressed =>
#if ENABLE_INPUT_SYSTEM
            PauseAction != null && PauseAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool SkipWakeupPressed =>
#if ENABLE_INPUT_SYSTEM
            SkipWakeupAction != null && SkipWakeupAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool ToggleTimerPressed =>
#if ENABLE_INPUT_SYSTEM
            ToggleTimerAction != null && ToggleTimerAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool ToggleGameInfoPressed =>
#if ENABLE_INPUT_SYSTEM
            ToggleGameInfoAction != null && ToggleGameInfoAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool DismissNotePressed =>
#if ENABLE_INPUT_SYSTEM
            DismissNoteAction != null && DismissNoteAction.WasPressedThisFrame();
#else
            false;
#endif
#endif

        public bool UICancelPressed =>
#if ENABLE_INPUT_SYSTEM
            UICancelAction != null && UICancelAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool UISubmitPressed =>
#if ENABLE_INPUT_SYSTEM
            UISubmitAction != null && UISubmitAction.WasPressedThisFrame();
#else
            false;
#endif

        public bool MoveForwardHeld => MoveInput.y > 0.25f;
        public bool MoveBackwardHeld => MoveInput.y < -0.25f;

        private static bool IsPointerOverAnyUI()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            _instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
#if !ENABLE_INPUT_SYSTEM
            DebugManager.instance.enableRuntimeUI = false;
#if UNITY_EDITOR
            Debug.LogWarning("[InputAssetManager] Unity Editor has not yet reloaded native Input System defines (ENABLE_INPUT_SYSTEM). Please restart the Unity Editor once for activeInputHandler=1 to take full effect.");
#endif
#endif
            EnsureInstance();
        }

        public static InputAssetManager EnsureInstance()
        {
            if (_instance != null) return _instance;

            _instance = FindFirstObjectByType<InputAssetManager>(FindObjectsInactive.Include);
            if (_instance == null)
            {
                var go = new GameObject("InputAssetManager");
                _instance = go.AddComponent<InputAssetManager>();
            }
            _instance.InitializeIfNeeded();
            return _instance;
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeIfNeeded();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
            if (_initialized)
                EnableAllMaps();
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            ClearTouchState();
        }

#if UNITY_ANDROID || UNITY_IOS
        public void SetTouchMove(Vector2 move)
        {
            _touchMoveInput = move.sqrMagnitude > 1f ? move.normalized : move;
        }

        public void AddTouchLookDelta(Vector2 delta)
        {
            _pendingTouchLookDelta += delta;
        }

        public void SetTouchPrimaryInteract(bool pressed)
        {
            if (pressed && !_touchPrimaryHeld)
                _pendingTouchPrimaryPress = true;
            _touchPrimaryHeld = pressed;
        }

        public void TriggerTouchPrimaryInteract() => _pendingTouchPrimaryPress = true;

        public void SetTouchSecondaryInteract(bool pressed)
        {
            if (pressed && !_touchSecondaryHeld)
                _pendingTouchSecondaryPress = true;
            _touchSecondaryHeld = pressed;
        }

        public void TriggerTouchDrop() => _pendingTouchDrop = true;
        public void TriggerTouchCrouch() => _pendingTouchCrouch = true;
        public void TriggerTouchWeapon() => _pendingTouchWeapon = true;
        public void TriggerTouchPause() => _pendingTouchPause = true;
        public void TriggerTouchDismissNote() => _pendingTouchDismissNote = true;
        public void TriggerTouchSkipWakeup() => _pendingTouchSkipWakeup = true;

        public void ClearTouchState()
        {
            _touchMoveInput = Vector2.zero;
            _pendingTouchLookDelta = Vector2.zero;
            _frameTouchLookDelta = Vector2.zero;
            _pendingTouchPrimaryPress = false;
            _frameTouchPrimaryPress = false;
            _touchPrimaryHeld = false;
            _pendingTouchSecondaryPress = false;
            _frameTouchSecondaryPress = false;
            _touchSecondaryHeld = false;
            _pendingTouchDrop = false;
            _frameTouchDrop = false;
            _pendingTouchCrouch = false;
            _frameTouchCrouch = false;
            _pendingTouchWeapon = false;
            _frameTouchWeapon = false;
            _pendingTouchPause = false;
            _frameTouchPause = false;
            _pendingTouchDismissNote = false;
            _frameTouchDismissNote = false;
            _pendingTouchSkipWakeup = false;
            _frameTouchSkipWakeup = false;
        }
#else
        public void SetTouchMove(Vector2 move) { }
        public void AddTouchLookDelta(Vector2 delta) { }
        public void SetTouchPrimaryInteract(bool pressed) { }
        public void TriggerTouchPrimaryInteract() { }
        public void SetTouchSecondaryInteract(bool pressed) { }
        public void TriggerTouchDrop() { }
        public void TriggerTouchCrouch() { }
        public void TriggerTouchWeapon() { }
        public void TriggerTouchPause() { }
        public void TriggerTouchDismissNote() { }
        public void TriggerTouchSkipWakeup() { }
        public void ClearTouchState() { }
#endif

        private void OnApplicationQuit()
        {
            PlayerPrefs.Save();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                ClearTouchState();
                return;
            }
            EnableAllMaps();
            EnsureInputSystemUIModule();
        }

        private void Update()
        {
#if UNITY_ANDROID || UNITY_IOS
            // Latch pending touch events once per frame (execution order -500 runs before player/ray scripts).
            _frameTouchLookDelta = _pendingTouchLookDelta;
            _pendingTouchLookDelta = Vector2.zero;

            _frameTouchPrimaryPress = _pendingTouchPrimaryPress;
            _pendingTouchPrimaryPress = false;

            _frameTouchSecondaryPress = _pendingTouchSecondaryPress;
            _pendingTouchSecondaryPress = false;

            _frameTouchDrop = _pendingTouchDrop;
            _pendingTouchDrop = false;

            _frameTouchCrouch = _pendingTouchCrouch;
            _pendingTouchCrouch = false;

            _frameTouchWeapon = _pendingTouchWeapon;
            _pendingTouchWeapon = false;

            _frameTouchPause = _pendingTouchPause;
            _pendingTouchPause = false;

            _frameTouchDismissNote = _pendingTouchDismissNote;
            _pendingTouchDismissNote = false;

            _frameTouchSkipWakeup = _pendingTouchSkipWakeup;
            _pendingTouchSkipWakeup = false;
#endif
#if ENABLE_INPUT_SYSTEM
            // Auto-heal if the EventSystem or InputSystemUIInputModule loses its UI actions or becomes disabled.
            var es = EventSystem.current;
            if (es == null)
            {
                EnsureInputSystemUIModule();
                return;
            }

            var uiModule = es.GetComponent<InputSystemUIInputModule>();
            if (uiModule == null || !uiModule.isActiveAndEnabled || uiModule.actionsAsset == null
                || uiModule.leftClick == null || uiModule.leftClick.action == null || !uiModule.leftClick.action.enabled
                || uiModule.point == null || uiModule.point.action == null || !uiModule.point.action.enabled)
            {
                EnsureInputSystemUIModule();
            }
#endif
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ClearTouchState();
            EnableAllMaps();
            EnsureInputSystemUIModule();
            WarnIfNativeDevicesUnavailable();
        }

        private static void WarnIfNativeDevicesUnavailable()
        {
#if UNITY_EDITOR && ENABLE_INPUT_SYSTEM
            if (InputSystem.devices.Count == 0)
            {
                Debug.LogError(
                    "[InputAssetManager] InputSystem has 0 registered devices because the Unity Editor has not been restarted since 'Active Input Handling' was switched to the New Input System (activeInputHandler=1). " +
                    "Please restart the Unity Editor once for keyboard, mouse, touch, and gamepad input to work.");
            }
#endif
        }

        public void InitializeIfNeeded()
        {
            if (_initialized) return;
            _initialized = true;

#if ENABLE_INPUT_SYSTEM
            if (inputActions == null)
            {
                var loaded = Resources.Load<InputActionAsset>(DefaultAssetResourcePath);
                inputActions = loaded != null ? Instantiate(loaded) : BuildFallbackInputActionAsset();
            }
            else
            {
                inputActions = Instantiate(inputActions);
            }

            CacheActionReferences();
            LoadBindingOverrides();
            EnableAllMaps();
            EnsureInputSystemUIModule();
#endif
        }

        public void EnableAllMaps()
        {
#if ENABLE_INPUT_SYSTEM
            _playerMap?.Enable();
            _uiMap?.Enable();
#endif
        }

        public void SetPlayerMapEnabled(bool enabled)
        {
#if ENABLE_INPUT_SYSTEM
            if (_playerMap == null) return;
            if (enabled) _playerMap.Enable();
            else _playerMap.Disable();
#endif
        }

#if ENABLE_INPUT_SYSTEM
        private void CacheActionReferences()
        {
            if (inputActions == null) return;

            _playerMap = inputActions.FindActionMap(PlayerMapName, false);
            _uiMap = inputActions.FindActionMap(UIMapName, false);

            if (_playerMap != null)
            {
                MoveAction = _playerMap.FindAction("Move", false);
                LookAction = _playerMap.FindAction("Look", false);
                PrimaryInteractAction = _playerMap.FindAction("PrimaryInteract", false);
                HideAction = _playerMap.FindAction("Hide", false);
                SecondaryInteractAction = _playerMap.FindAction("SecondaryInteract", false);
                DropAction = _playerMap.FindAction("Drop", false);
                CrouchAction = _playerMap.FindAction("Crouch", false);
                WeaponAction = _playerMap.FindAction("Weapon", false);
                PauseAction = _playerMap.FindAction("Pause", false);
                SkipWakeupAction = _playerMap.FindAction("SkipWakeup", false);
                ToggleTimerAction = _playerMap.FindAction("ToggleTimer", false);
                ToggleGameInfoAction = _playerMap.FindAction("ToggleGameInfo", false);
                DismissNoteAction = _playerMap.FindAction("DismissNote", false);
            }

            if (_uiMap != null)
            {
                UINavigateAction = _uiMap.FindAction("Navigate", false);
                UISubmitAction = _uiMap.FindAction("Submit", false);
                UICancelAction = _uiMap.FindAction("Cancel", false);
                UIPointAction = _uiMap.FindAction("Point", false);
                UIClickAction = _uiMap.FindAction("Click", false);
                UIScrollWheelAction = _uiMap.FindAction("ScrollWheel", false);
                UIMiddleClickAction = _uiMap.FindAction("MiddleClick", false);
                UIRightClickAction = _uiMap.FindAction("RightClick", false);
                UITrackedPositionAction = _uiMap.FindAction("TrackedDevicePosition", false);
                UITrackedOrientationAction = _uiMap.FindAction("TrackedDeviceOrientation", false);
            }
        }

        public InputAction GetActionForSlot(int slotIndex)
        {
            return (RebindSlot)Mathf.Clamp(slotIndex, 0, 4) switch
            {
                RebindSlot.PrimaryInteract => PrimaryInteractAction,
                RebindSlot.SecondaryInteract => SecondaryInteractAction,
                RebindSlot.Drop => DropAction,
                RebindSlot.Crouch => CrouchAction,
                RebindSlot.Weapon => WeaponAction,
                _ => PrimaryInteractAction
            };
        }

        public int GetKeyboardMouseBindingIndex(InputAction action)
        {
            if (action == null || action.bindings.Count == 0) return -1;
            for (int i = 0; i < action.bindings.Count; i++)
            {
                var b = action.bindings[i];
                if (b.isComposite || b.isPartOfComposite) continue;
                if (!string.IsNullOrEmpty(b.groups) &&
                    b.groups.IndexOf(KeyboardMouseGroup, StringComparison.OrdinalIgnoreCase) >= 0)
                    return i;
            }
            return 0;
        }

        public string GetActionDisplayName(InputAction action)
        {
            if (action == null) return string.Empty;
            int idx = GetKeyboardMouseBindingIndex(action);
            if (idx < 0 || idx >= action.bindings.Count) return string.Empty;
            return FormatControlPath(action.bindings[idx].effectivePath);
        }

        public void SetSlotBinding(int slotIndex, string controlPath)
        {
            if (string.IsNullOrEmpty(controlPath)) return;
            var action = GetActionForSlot(slotIndex);
            if (action == null) return;

            int bindingIndex = GetKeyboardMouseBindingIndex(action);
            if (bindingIndex < 0) return;

            bool wasEnabled = action.enabled;
            if (wasEnabled) action.Disable();
            action.ApplyBindingOverride(bindingIndex, controlPath);
            if (wasEnabled) action.Enable();

            SaveBindingOverrides();
            OnBindingsChanged?.Invoke();
        }

        public void ResetAllBindingsToDefault()
        {
            if (inputActions == null) return;
            inputActions.RemoveAllBindingOverrides();
            PlayerPrefs.DeleteKey(GameSettingsKeys.InputBindingOverrides);
            PlayerPrefs.Save();
            OnBindingsChanged?.Invoke();
        }

        public void SaveBindingOverrides()
        {
            if (inputActions == null) return;
            string json = inputActions.SaveBindingOverridesAsJson();
            PlayerPrefs.SetString(GameSettingsKeys.InputBindingOverrides, json);
            PlayerPrefs.Save();
        }

        public void LoadBindingOverrides()
        {
            if (inputActions == null) return;

            string json = PlayerPrefs.GetString(GameSettingsKeys.InputBindingOverrides, string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    inputActions.LoadBindingOverridesFromJson(json);
                    return;
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[InputAssetManager] Failed to load saved input binding overrides: {ex.Message}");
                    inputActions.RemoveAllBindingOverrides();
                    PlayerPrefs.DeleteKey(GameSettingsKeys.InputBindingOverrides);
                }
            }

            bool migrated = false;
            migrated |= TryMigrateLegacyKeyPref(0, GameSettingsKeys.PrimaryKey);
            migrated |= TryMigrateLegacyKeyPref(1, GameSettingsKeys.SecondaryKey);
            migrated |= TryMigrateLegacyKeyPref(2, GameSettingsKeys.DropKey);
            migrated |= TryMigrateLegacyKeyPref(3, GameSettingsKeys.CrouchKey);
            migrated |= TryMigrateLegacyKeyPref(4, GameSettingsKeys.WeaponKey);

            if (migrated)
                SaveBindingOverrides();
        }

        private bool TryMigrateLegacyKeyPref(int slotIndex, string prefKey)
        {
            if (!PlayerPrefs.HasKey(prefKey)) return false;
            KeyCode keyCode = GameSettingsKeys.GetKeyCode(prefKey, KeyCode.None);
            if (!TryConvertKeyCodeToControlPath(keyCode, out string path)) return false;

            var action = GetActionForSlot(slotIndex);
            if (action == null) return false;

            int bindingIndex = GetKeyboardMouseBindingIndex(action);
            if (bindingIndex < 0) return false;

            action.ApplyBindingOverride(bindingIndex, path);
            return true;
        }

        public void EnsureInputSystemUIModule()
        {
            var eventSystems = FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            EventSystem activeEs = null;

            foreach (var es in eventSystems)
            {
                if (es == null) continue;
                if (activeEs == null)
                {
                    activeEs = es;
                    if (!activeEs.gameObject.activeSelf)
                        activeEs.gameObject.SetActive(true);
                    activeEs.enabled = true;
                }
                else if (es.gameObject.activeInHierarchy && es.enabled)
                {
                    // Prevent competing EventSystems from stealing or dropping clicks.
                    es.enabled = false;
                }
            }

            if (activeEs == null)
            {
                var go = new GameObject("EventSystem");
                activeEs = go.AddComponent<EventSystem>();
            }

            var legacyModule = activeEs.GetComponent<StandaloneInputModule>();
            if (legacyModule != null)
            {
                legacyModule.enabled = false;
                DestroyImmediate(legacyModule);
            }

            var uiModule = activeEs.GetComponent<InputSystemUIInputModule>();
            bool added = false;
            if (uiModule == null)
            {
                uiModule = activeEs.gameObject.AddComponent<InputSystemUIInputModule>();
                added = true;
            }

            // Let InputSystemUIInputModule use Unity's built-in DefaultInputActions if unassigned or missing click/point refs
            // (proven reliable for UI Toolkit PanelEventHandler across mouse, touch, and gamepad).
            bool missingActions = uiModule.actionsAsset == null
                || uiModule.point == null || uiModule.point.action == null
                || uiModule.leftClick == null || uiModule.leftClick.action == null;
            if (missingActions)
                uiModule.AssignDefaultActions();

            if (uiModule.actionsAsset != null)
            {
                var uiActionMap = uiModule.actionsAsset.FindActionMap(UIMapName, false);
                if (uiActionMap != null && !uiActionMap.enabled)
                    uiActionMap.Enable();
                else if (!uiModule.actionsAsset.enabled)
                    uiModule.actionsAsset.Enable();
            }

            if (uiModule.point?.action != null && !uiModule.point.action.enabled)
                uiModule.point.action.Enable();
            if (uiModule.leftClick?.action != null && !uiModule.leftClick.action.enabled)
                uiModule.leftClick.action.Enable();

            bool needsRestart = added || missingActions || !uiModule.enabled;
            if (needsRestart)
            {
                uiModule.enabled = false;
                uiModule.enabled = true;
            }
            activeEs.UpdateModules();
        }

        private static InputActionAsset BuildFallbackInputActionAsset()
        {
            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            asset.name = "GameInputActions";

            var player = new InputActionMap(PlayerMapName);
            var move = player.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w", KeyboardMouseGroup)
                .With("Down", "<Keyboard>/s", KeyboardMouseGroup)
                .With("Left", "<Keyboard>/a", KeyboardMouseGroup)
                .With("Right", "<Keyboard>/d", KeyboardMouseGroup);
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow", KeyboardMouseGroup)
                .With("Down", "<Keyboard>/downArrow", KeyboardMouseGroup)
                .With("Left", "<Keyboard>/leftArrow", KeyboardMouseGroup)
                .With("Right", "<Keyboard>/rightArrow", KeyboardMouseGroup);
            move.AddBinding("<Gamepad>/leftStick", groups: "Gamepad");

            var look = player.AddAction("Look", InputActionType.Value, expectedControlLayout: "Vector2");
            look.AddBinding("<Pointer>/delta", processors: "scaleVector2(x=0.1,y=0.1)", groups: "Keyboard&Mouse;Touch");
            look.AddBinding("<Gamepad>/rightStick", processors: "scaleVector2(x=2.5,y=2.5)", groups: "Gamepad");

            player.AddAction("PrimaryInteract", InputActionType.Button, "<Keyboard>/e", groups: KeyboardMouseGroup)
                .AddBinding("<Gamepad>/buttonWest", groups: "Gamepad");
            player.AddAction("Hide", InputActionType.Button, "<Keyboard>/r", groups: KeyboardMouseGroup)
                .AddBinding("<Gamepad>/buttonWest", groups: "Gamepad");
            player.AddAction("SecondaryInteract", InputActionType.Button, "<Keyboard>/f", groups: KeyboardMouseGroup)
                .AddBinding("<Gamepad>/buttonNorth", groups: "Gamepad");
            player.AddAction("Drop", InputActionType.Button, "<Keyboard>/space", groups: KeyboardMouseGroup)
                .AddBinding("<Gamepad>/buttonEast", groups: "Gamepad");
            player.AddAction("Crouch", InputActionType.Button, "<Keyboard>/c", groups: KeyboardMouseGroup)
                .AddBinding("<Gamepad>/rightStickPress", groups: "Gamepad");
            player.AddAction("Weapon", InputActionType.Button, "<Mouse>/leftButton", groups: KeyboardMouseGroup)
                .AddBinding("<Gamepad>/rightTrigger", groups: "Gamepad");
            player.AddAction("Pause", InputActionType.Button, "<Keyboard>/escape", groups: KeyboardMouseGroup)
                .AddBinding("<Gamepad>/start", groups: "Gamepad");
            player.AddAction("SkipWakeup", InputActionType.Button, "<Keyboard>/b", groups: KeyboardMouseGroup)
                .AddBinding("<Gamepad>/buttonSouth", groups: "Gamepad");
            player.AddAction("ToggleTimer", InputActionType.Button, "<Keyboard>/l", groups: KeyboardMouseGroup);
            player.AddAction("ToggleGameInfo", InputActionType.Button, "<Keyboard>/v", groups: KeyboardMouseGroup);
            var dismiss = player.AddAction("DismissNote", InputActionType.Button, "<Keyboard>/escape", groups: KeyboardMouseGroup);
            dismiss.AddBinding("<Keyboard>/space", groups: KeyboardMouseGroup);
            dismiss.AddBinding("<Mouse>/rightButton", groups: KeyboardMouseGroup);
            dismiss.AddBinding("<Gamepad>/buttonEast", groups: "Gamepad");

            var ui = new InputActionMap(UIMapName);
            var navigate = ui.AddAction("Navigate", InputActionType.PassThrough, expectedControlLayout: "Vector2");
            navigate.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w", KeyboardMouseGroup)
                .With("Down", "<Keyboard>/s", KeyboardMouseGroup)
                .With("Left", "<Keyboard>/a", KeyboardMouseGroup)
                .With("Right", "<Keyboard>/d", KeyboardMouseGroup);
            navigate.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow", KeyboardMouseGroup)
                .With("Down", "<Keyboard>/downArrow", KeyboardMouseGroup)
                .With("Left", "<Keyboard>/leftArrow", KeyboardMouseGroup)
                .With("Right", "<Keyboard>/rightArrow", KeyboardMouseGroup);
            navigate.AddBinding("<Gamepad>/dpad", groups: "Gamepad");
            var submit = ui.AddAction("Submit", InputActionType.Button, "<Keyboard>/enter", groups: KeyboardMouseGroup);
            submit.AddBinding("<Keyboard>/numpadEnter", groups: KeyboardMouseGroup);
            submit.AddBinding("<Gamepad>/buttonSouth", groups: "Gamepad");
            var cancel = ui.AddAction("Cancel", InputActionType.Button, "<Keyboard>/escape", groups: KeyboardMouseGroup);
            cancel.AddBinding("<Gamepad>/buttonEast", groups: "Gamepad");
            var point = ui.AddAction("Point", InputActionType.PassThrough, "<Mouse>/position", expectedControlLayout: "Vector2");
            point.AddBinding("<Touchscreen>/touch*/position");
            var click = ui.AddAction("Click", InputActionType.PassThrough, "<Mouse>/leftButton", expectedControlLayout: "Button");
            click.AddBinding("<Touchscreen>/touch*/press");
            ui.AddAction("ScrollWheel", InputActionType.PassThrough, "<Mouse>/scroll", expectedControlLayout: "Vector2");
            ui.AddAction("MiddleClick", InputActionType.PassThrough, "<Mouse>/middleButton", expectedControlLayout: "Button");
            ui.AddAction("RightClick", InputActionType.PassThrough, "<Mouse>/rightButton", expectedControlLayout: "Button");
            ui.AddAction("TrackedDevicePosition", InputActionType.PassThrough, "<XRController>/devicePosition", expectedControlLayout: "Vector3");
            ui.AddAction("TrackedDeviceOrientation", InputActionType.PassThrough, "<XRController>/deviceRotation", expectedControlLayout: "Quaternion");

            asset.AddActionMap(player);
            asset.AddActionMap(ui);
            return asset;
        }
#else
        public void EnsureInputSystemUIModule() { }
        public void SetSlotBinding(int slotIndex, string controlPath) { }
        public void ResetAllBindingsToDefault() { }
        public void SaveBindingOverrides() { }
        public void LoadBindingOverrides() { }
#endif

        public string GetSlotDisplayName(int slotIndex)
        {
#if ENABLE_INPUT_SYSTEM
            return GetActionDisplayName(GetActionForSlot(slotIndex));
#else
            return slotIndex switch
            {
                0 => "E",
                1 => "F",
                2 => "Space",
                3 => "C",
                4 => "LMB",
                _ => "E"
            };
#endif
        }

        public static bool TryGetPressedBindableControl(out string controlPath, out string displayName)
        {
            controlPath = string.Empty;
            displayName = string.Empty;

#if ENABLE_INPUT_SYSTEM
            var mouse = Mouse.current;
            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    controlPath = "<Mouse>/leftButton";
                    displayName = "LMB";
                    return true;
                }
                if (mouse.rightButton.wasPressedThisFrame)
                {
                    controlPath = "<Mouse>/rightButton";
                    displayName = "RMB";
                    return true;
                }
                if (mouse.middleButton.wasPressedThisFrame)
                {
                    controlPath = "<Mouse>/middleButton";
                    displayName = "MMB";
                    return true;
                }
                if (mouse.forwardButton.wasPressedThisFrame)
                {
                    controlPath = "<Mouse>/forwardButton";
                    displayName = "MB4";
                    return true;
                }
                if (mouse.backButton.wasPressedThisFrame)
                {
                    controlPath = "<Mouse>/backButton";
                    displayName = "MB5";
                    return true;
                }
            }

            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                var keys = keyboard.allKeys;
                for (int i = 0; i < keys.Count; i++)
                {
                    KeyControl key = keys[i];
                    if (key == null || !key.wasPressedThisFrame) continue;
                    if (key.keyCode == Key.None ||
                        key.keyCode == Key.Escape ||
                        key.keyCode == Key.Enter ||
                        key.keyCode == Key.NumpadEnter)
                        continue;

                    controlPath = $"<Keyboard>/{key.name}";
                    displayName = FormatControlPath(controlPath);
                    return true;
                }
            }
#endif
            return false;
        }

        public static string FormatControlPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return string.Empty;

            if (path.Equals("<Mouse>/leftButton", StringComparison.OrdinalIgnoreCase)) return "LMB";
            if (path.Equals("<Mouse>/rightButton", StringComparison.OrdinalIgnoreCase)) return "RMB";
            if (path.Equals("<Mouse>/middleButton", StringComparison.OrdinalIgnoreCase)) return "MMB";
            if (path.Equals("<Mouse>/forwardButton", StringComparison.OrdinalIgnoreCase)) return "MB4";
            if (path.Equals("<Mouse>/backButton", StringComparison.OrdinalIgnoreCase)) return "MB5";

            int slash = path.LastIndexOf('/');
            string leaf = slash >= 0 && slash + 1 < path.Length ? path.Substring(slash + 1) : path;
            if (leaf.Length == 1) return leaf.ToUpperInvariant();

            return leaf switch
            {
                "space" => "Space",
                "leftShift" => "LShift",
                "rightShift" => "RShift",
                "leftCtrl" => "LCtrl",
                "rightCtrl" => "RCtrl",
                "leftAlt" => "LAlt",
                "rightAlt" => "RAlt",
                "tab" => "Tab",
                "backspace" => "Backspace",
                "upArrow" => "Up",
                "downArrow" => "Down",
                "leftArrow" => "Left",
                "rightArrow" => "Right",
                _ => char.ToUpperInvariant(leaf[0]) + leaf.Substring(1)
            };
        }

        public static bool TryConvertKeyCodeToControlPath(KeyCode key, out string path)
        {
            path = null;
            if (key == KeyCode.None) return false;

            if (key >= KeyCode.A && key <= KeyCode.Z)
            {
                path = $"<Keyboard>/{(char)('a' + (key - KeyCode.A))}";
                return true;
            }
            if (key >= KeyCode.Alpha0 && key <= KeyCode.Alpha9)
            {
                path = $"<Keyboard>/{(char)('0' + (key - KeyCode.Alpha0))}";
                return true;
            }
            if (key >= KeyCode.Keypad0 && key <= KeyCode.Keypad9)
            {
                path = $"<Keyboard>/numpad{(char)('0' + (key - KeyCode.Keypad0))}";
                return true;
            }
            if (key >= KeyCode.F1 && key <= KeyCode.F12)
            {
                path = $"<Keyboard>/f{(int)(key - KeyCode.F1 + 1)}";
                return true;
            }

            path = key switch
            {
                KeyCode.Mouse0 => "<Mouse>/leftButton",
                KeyCode.Mouse1 => "<Mouse>/rightButton",
                KeyCode.Mouse2 => "<Mouse>/middleButton",
                KeyCode.Mouse3 => "<Mouse>/forwardButton",
                KeyCode.Mouse4 => "<Mouse>/backButton",
                KeyCode.Space => "<Keyboard>/space",
                KeyCode.LeftShift => "<Keyboard>/leftShift",
                KeyCode.RightShift => "<Keyboard>/rightShift",
                KeyCode.LeftControl => "<Keyboard>/leftCtrl",
                KeyCode.RightControl => "<Keyboard>/rightCtrl",
                KeyCode.LeftAlt => "<Keyboard>/leftAlt",
                KeyCode.RightAlt => "<Keyboard>/rightAlt",
                KeyCode.Tab => "<Keyboard>/tab",
                KeyCode.Backspace => "<Keyboard>/backspace",
                KeyCode.Return => "<Keyboard>/enter",
                KeyCode.KeypadEnter => "<Keyboard>/numpadEnter",
                KeyCode.Escape => "<Keyboard>/escape",
                KeyCode.UpArrow => "<Keyboard>/upArrow",
                KeyCode.DownArrow => "<Keyboard>/downArrow",
                KeyCode.LeftArrow => "<Keyboard>/leftArrow",
                KeyCode.RightArrow => "<Keyboard>/rightArrow",
                KeyCode.BackQuote => "<Keyboard>/backquote",
                KeyCode.Minus => "<Keyboard>/minus",
                KeyCode.Equals => "<Keyboard>/equals",
                KeyCode.LeftBracket => "<Keyboard>/leftBracket",
                KeyCode.RightBracket => "<Keyboard>/rightBracket",
                KeyCode.Backslash => "<Keyboard>/backslash",
                KeyCode.Semicolon => "<Keyboard>/semicolon",
                KeyCode.Quote => "<Keyboard>/quote",
                KeyCode.Comma => "<Keyboard>/comma",
                KeyCode.Period => "<Keyboard>/period",
                KeyCode.Slash => "<Keyboard>/slash",
                KeyCode.Insert => "<Keyboard>/insert",
                KeyCode.Delete => "<Keyboard>/delete",
                KeyCode.Home => "<Keyboard>/home",
                KeyCode.End => "<Keyboard>/end",
                KeyCode.PageUp => "<Keyboard>/pageUp",
                KeyCode.PageDown => "<Keyboard>/pageDown",
                KeyCode.CapsLock => "<Keyboard>/capsLock",
                _ => null
            };

            return !string.IsNullOrEmpty(path);
        }
    }
}
