using System;
using UnityEngine;

/// <summary>
/// Centralized PlayerPrefs keys and shared runtime settings helpers for Granny 2 Enhanced.
/// Matches the exact keys read by MainMenu, Paused, EnemyController, AI_Granny, and AI_Grandpa.
/// </summary>
public static class GameSettingsKeys
{
    public const string GameTitle = "Granny 2 Enhanced";
    public const string DeveloperName = "OmGi";

    // General & Gameplay Options
    public const string Difficulty = "Diff";                  // 0=Easy, 1=Normal, 2=Hard, 3=Extreme, 4=Impossible
    public const string GameVersion = "CURVERSION";           // 0=0.8, 1=1.0, 2=1.1
    public const string Preset = "PresetChoosin";             // 0..5 preset index
    public const string GrannyEnabled = "Granny";             // 1=On, 0=Off
    public const string GrandpaEnabled = "Grandpa";           // 1=On, 0=Off
    public const string SlendrinaEnabled = "SlendrinaEnemy";  // 1=On, 0=Off
    public const string SlendrinaUnlocked = "SlendrinaUnlock";// 1=Unlocked, 0=Locked
    public const string GrannyWeapon = "GrannyWP";            // 0=Bat, 1=Grenades
    public const string GrandpaWeapon = "GrandpaWP";          // 0=Cane, 1=Shotgun
    public const string NightmareMode = "Textures";           // 1=On, 0=Off (Enhanced Nightmare key)
    public const string ExtrasEnabled = "Extras";             // 1=On, 0=Off
    public const string ExtraLocks = "EL";                    // 1=On, 0=Off
    public const string ExtraTraps = "MoreTraps";             // 1=On, 0=Off
    public const string DarkMode = "Dark";                    // 1=On, 0=Off
    public const string FlashLightEnabled = "FlashLightIsOn"; // 1=On, 0=Off
    public const string SeedSystemEnabled = "FlashL";         // 1=On, 0=Off (Enhanced seed toggle key)
    public const string GameSeed = "GameSeed";                // int seed
    public const string RandomSeed = "RandomSeed";            // 1=Random, 0=Custom
    public const string MusicEnabled = "Music";               // 1=On, 0=Off
    public const string SmoothMovement = "SmoothM";           // 1=Smooth, 0=Snappy
    public const string LimpingEnabled = "Limping";           // 1=On, 0=Off
    public const string Volume = "Volume";                    // 0..1
    public const string Sensitivity = "sensitivity";          // 0.1..8
    public const string GameTimer = "GameTimer";              // 1=Shown, 0=Hidden

    // Visuals & URP Post-Processing Options
    public const string VSync = "V";                          // 1=On, 0=Off
    public const string Quality = "Quality";                  // 0=Low, 1=Medium, 2=High, 3=Ultra
    public const string FOV = "FOV";                          // 0..7 index (60..95) or float FOV
    public const string Outlines = "Outlines";                // 0..10
    public const string OcclusionCulling = "OcclusionCullingOP";
    public const string EffectAmbientOcclusion = "EFFECT_AMB";
    public const string EffectChase = "EFFECT_CC";
    public const string EffectColorGrading = "ColorGrade";
    public const string EffectDepthOfField = "EFFECT_DOF";
    public const string EffectMotionBlur = "EFFECT_MB";
    public const string EffectBloom = "EFFECT_BLOOM";

    // Economy & Shop Unlocks
    public const string Coins = "Coins";                      // Stored as float in Enhanced
    public const string UnlockExtraTraps = "MoreTrapsUNLOCKED";
    public const string UnlockGrandpaWP = "GrandpaWPUNLOCKED";
    public const string UnlockGrannyWP = "GrannyWPUNLOCKED";
    public const string UnlockExtras = "EXTRASBOUGHT";
    public const string UnlockSeedSystem = "SEEDBOUGHT";
    public const string UnlockNightmare = "NMUNLOCKED";
    public const string UnlockImpossible = "IM_BOUGHT";
    public const string UnlockVersionControl = "VerControlUNLOCKED";

    // Keybinds & Input System
    public const string PrimaryKey = "PrimaryInt_KEY";
    public const string SecondaryKey = "SecondaryInt_KEY";
    public const string DropKey = "Dropping_KEY";
    public const string CrouchKey = "Crouch_KEY";
    public const string WeaponKey = "WP_KEY";
    public const string InputBindingOverrides = "InputBindingOverrides";

    public static bool GetBool(string key, bool defaultValue = false)
    {
        return PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) == 1;
    }

    public static void SetBool(string key, bool value)
    {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
    }

    public static float GetFovDegrees()
    {
        // Menu FOV slider stores 0..7 -> 60, 65, 70, 75, 80, 85, 90, 95
        float raw = PlayerPrefs.GetFloat(FOV, -1f);
        if (raw < 0f)
            raw = PlayerPrefs.GetInt(FOV, 1);
        if (raw >= 40f)
            return Mathf.Clamp(raw, 55f, 110f);
        return Mathf.Clamp(60f + Mathf.Round(raw) * 5f, 60f, 95f);
    }

    public static KeyCode GetKeyCode(string key, KeyCode fallback)
    {
        if (!PlayerPrefs.HasKey(key)) return fallback;
        // Enhanced stores keybinds as strings ("E", "Space", "Mouse0"), while some scripts may store int.
        string s = PlayerPrefs.GetString(key, string.Empty);
        if (!string.IsNullOrEmpty(s))
        {
            if (Enum.TryParse(s, true, out KeyCode parsed))
                return parsed;
            if (int.TryParse(s, out int intVal) && Enum.IsDefined(typeof(KeyCode), intVal))
                return (KeyCode)intVal;
        }
        int code = PlayerPrefs.GetInt(key, (int)fallback);
        return Enum.IsDefined(typeof(KeyCode), code) ? (KeyCode)code : fallback;
    }
}
