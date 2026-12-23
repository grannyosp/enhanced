using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public class SetIL2CPP
{
    [MenuItem("Tools/Set All Platforms to IL2CPP")]
    public static void Run()
    {
        NamedBuildTarget[] targets = {
            NamedBuildTarget.Standalone,
            NamedBuildTarget.Android,
            NamedBuildTarget.iOS,
            NamedBuildTarget.WebGL
        };

        foreach (var t in targets)
        {
            try
            {
                PlayerSettings.SetScriptingBackend(t, ScriptingImplementation.IL2CPP);
                Debug.Log($"Set {t.TargetName} to IL2CPP");
            }
            catch { }
        }
    }
}
