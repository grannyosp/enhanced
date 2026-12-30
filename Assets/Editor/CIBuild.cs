using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class CIBuild
{
	private const string OutputRoot = "build";

	public static void BuildWindows64()
	{
		BuildStandalone(BuildTarget.StandaloneWindows64);
	}

	public static void BuildLinux64()
	{
		BuildStandalone(BuildTarget.StandaloneLinux64);
	}

	public static void BuildAndroid()
	{
		var outputDirectory = GetOutputDirectory(BuildTarget.Android);
		Directory.CreateDirectory(outputDirectory);

		PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
		PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
		EditorUserBuildSettings.buildAppBundle = false;

		BuildPlayer(
			BuildTarget.Android,
			Path.Combine(outputDirectory, "enhanced.apk"));
	}

	private static void BuildStandalone(BuildTarget target)
	{
		var outputDirectory = GetOutputDirectory(target);
		Directory.CreateDirectory(outputDirectory);

		PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.IL2CPP);

		var executableName = target == BuildTarget.StandaloneWindows64
			? "enhanced.exe"
			: "enhanced";
		BuildPlayer(target, Path.Combine(outputDirectory, executableName));
	}

	private static void BuildPlayer(BuildTarget target, string outputPath)
	{
		var scenes = EditorBuildSettings.scenes
			.Where(scene => scene.enabled)
			.Select(scene => scene.path)
			.ToArray();
		if (scenes.Length == 0)
		{
			throw new InvalidOperationException("No enabled scenes are configured in Build Settings.");
		}

		var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
		{
			scenes = scenes,
			locationPathName = outputPath,
			target = target,
			options = BuildOptions.None
		});

		Debug.Log($"[CIBuild] {target} result={report.summary.result} errors={report.summary.totalErrors} output={outputPath}");
		if (report.summary.result != BuildResult.Succeeded)
		{
			EditorApplication.Exit(1);
		}
	}

	private static string GetOutputDirectory(BuildTarget target)
	{
		return Path.GetFullPath(Path.Combine(Application.dataPath, "..", OutputRoot, target.ToString()));
	}
}
