using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildTool
{
    const string BuildFolder = "Builds";
    const string ReleaseBranch = "main";
    const string DevSuffix = "Dev";
    const string Version = "0.1";

    [MenuItem("Build/Windows")]
    public static void BuildWindows()
    {
        Build(BuildTarget.StandaloneWindows64, ".exe");
    }

    [MenuItem("Build/macOS")]
    public static void BuildMac()
    {
        Build(BuildTarget.StandaloneOSX, ".app");
    }

    [MenuItem("Build/All")]
    public static void BuildAll()
    {
        BuildWindows();
        BuildMac();
    }

    static void Build(BuildTarget target, string extension)
    {
        BuildTargetGroup group = BuildPipeline.GetBuildTargetGroup(target);

        if (!BuildPipeline.IsBuildTargetSupported(group, target))
        {
            Debug.LogError(string.Format("{0} build support is not installed", target));
            return;
        }

        if (!Application.isBatchMode && !UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        PlayerSettings.bundleVersion = Version;
        ApplyResolutionSettings();

        string buildName = GetBuildName();
        string outputPath = Path.Combine(BuildFolder, target.ToString(), buildName, string.Format("{0}{1}", buildName, extension));

        BuildPlayerOptions options = new BuildPlayerOptions();
        options.scenes = GetScenes();
        options.locationPathName = outputPath;
        options.target = target;
        options.targetGroup = group;

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result != BuildResult.Succeeded)
        {
            Debug.LogError(string.Format("Build {0}: {1} ({2} errors)", summary.result, buildName, summary.totalErrors));
            return;
        }

        string debugFolder = Path.Combine(Path.GetDirectoryName(outputPath), string.Format("{0}_BurstDebugInformation_DoNotShip", PlayerSettings.productName));

        if (Directory.Exists(debugFolder))
        {
            Directory.Delete(debugFolder, true);
        }

        Debug.Log(string.Format("Build succeeded: {0} ({1:F1} MB)", outputPath, summary.totalSize / (1024f * 1024f)));

        if (!Application.isBatchMode)
        {
            EditorUtility.RevealInFinder(outputPath);
        }
    }

    static void ApplyResolutionSettings()
    {
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultIsNativeResolution = true;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.allowFullscreenSwitch = true;
    }

    static string GetBuildName()
    {
        string buildName = string.Format("{0}_{1}_{2}", PlayerSettings.productName, Version, DateTime.Now.ToString("yyyyMMdd"));

        if (GetBranch() != ReleaseBranch)
        {
            buildName = string.Format("{0}_{1}", buildName, DevSuffix);
        }

        return buildName;
    }

    static string GetBranch()
    {
        string headPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, ".git", "HEAD");

        if (!File.Exists(headPath))
        {
            return string.Empty;
        }

        string head = File.ReadAllText(headPath).Trim();
        string prefix = "ref: refs/heads/";

        if (!head.StartsWith(prefix))
        {
            return string.Empty;
        }

        return head.Substring(prefix.Length);
    }

    static string[] GetScenes()
    {
        List<string> scenes = new List<string>();

        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled)
            {
                scenes.Add(scene.path);
            }
        }

        return scenes.ToArray();
    }
}
