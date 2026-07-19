using System.IO;
using UnityEditor;

public static class ReleaseBuild
{
    private static readonly string[] Scenes = { "Assets/Scenes/SampleScene.unity" };

    [MenuItem("Build/Release/Windows x64")]
    public static void BuildWindowsX64()
    {
        var outputDir = "Builds/Windows/LianLianKan";
        Directory.CreateDirectory(outputDir);
        BuildPipeline.BuildPlayer(
            Scenes,
            Path.Combine(outputDir, "LianLianKan.exe"),
            BuildTarget.StandaloneWindows64,
            BuildOptions.None);
    }

    [MenuItem("Build/Release/Android APK")]
    public static void BuildAndroidApk()
    {
        Directory.CreateDirectory("Builds/Android");
        EditorUserBuildSettings.buildAppBundle = false;
        BuildPipeline.BuildPlayer(
            Scenes,
            "Builds/Android/LianLianKan.apk",
            BuildTarget.Android,
            BuildOptions.None);
    }
}
