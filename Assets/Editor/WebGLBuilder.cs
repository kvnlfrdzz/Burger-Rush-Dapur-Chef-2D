using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

public class WebGLBuilder
{
    [MenuItem("CookingGame/Build WebGL")]
    public static void BuildWebGL()
    {
        Debug.Log("=== Starting WebGL Build for CookingGame ===");

        // Target WebGL resolution
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.runInBackground = true;

        // Compression: Disabled avoids HTTP Content-Encoding header issues on itch.io & local servers
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;

        string outputFolder = @"C:\Coding\CookingGame_WebGL";
        if (Directory.Exists(outputFolder))
        {
            Directory.Delete(outputFolder, true);
        }
        Directory.CreateDirectory(outputFolder);

        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = new string[] { "Assets/Scenes/SampleScene.unity" };
        buildPlayerOptions.locationPathName = outputFolder;
        buildPlayerOptions.target = BuildTarget.WebGL;
        buildPlayerOptions.options = BuildOptions.None;

        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"=== WebGL Build Succeeded! Total size: {summary.totalSize} bytes, Output: {outputFolder} ===");
        }
        else if (summary.result == BuildResult.Failed)
        {
            Debug.LogError($"=== WebGL Build Failed! Errors: {summary.totalErrors} ===");
            EditorApplication.Exit(1);
        }
    }
}
