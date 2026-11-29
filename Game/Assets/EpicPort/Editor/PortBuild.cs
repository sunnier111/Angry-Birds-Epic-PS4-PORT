using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace EpicPort.Editor
{
    public static class PortBuild
    {
        public const string EditorVersion = "2021.3.6f1";

        [Serializable]
        private class Receipt
        {
            public string StartedUtc;
            public string Result;
            public string Target;
            public string Output;
            public string UnityVersion;
            public int SceneCount;
            public ulong TotalBytes;
        }

        [MenuItem("Epic Port/Build Windows lab")]
        public static void WindowsLab()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-epic-startup-audit") >= 0) StartupLoadingAudit.Run();
            Build(BuildTarget.StandaloneWindows64, "Builds/WindowsLab/EpicPortLab.exe");
        }

        [MenuItem("Epic Port/Build PS4 development player")]
        public static void Ps4Development()
        {
            string sdk = Environment.GetEnvironmentVariable("SCE_ORBIS_SDK_DIR");
            if (string.IsNullOrEmpty(sdk) || !Directory.Exists(sdk))
                throw new BuildFailedException("Set SCE_ORBIS_SDK_DIR to the installed PS4 SDK selected for this Unity module.");
            TextAsset input = Resources.Load<TextAsset>("EpicPort/ps4-input");
            if (input == null || !JsonUtility.FromJson<EpicPort.Input.PortInput.Profile>(input.text).verifiedOnTarget)
                throw new BuildFailedException("Supply and hardware-verify Resources/EpicPort/ps4-input.json before the PS4 build. Desktop bindings are provisional.");
            Build(BuildTarget.PS4, "Builds/PS4");
        }

        private static void Build(BuildTarget target, string output)
        {
            string startedUtc = DateTime.UtcNow.ToString("o");
            if (Application.unityVersion != EditorVersion)
                throw new BuildFailedException("Use the pinned editor " + EditorVersion + "; found " + Application.unityVersion + ". Review any upgrade as a separate migration.");
            BuildTargetGroup group = BuildPipeline.GetBuildTargetGroup(target);
            if (!BuildPipeline.IsBuildTargetSupported(group, target))
                throw new BuildFailedException("Build support is not installed for " + target);
            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).Distinct().ToArray();
            if (scenes.Length == 0 || !scenes[0].EndsWith("/ContentLoader.unity", StringComparison.Ordinal))
                throw new BuildFailedException("ContentLoader must be the first enabled scene.");
            foreach (string scene in scenes)
                if (!File.Exists(scene)) throw new BuildFailedException("Scene is missing: " + scene);
            string outputDirectory = target == BuildTarget.StandaloneWindows64 ? Path.GetDirectoryName(output) : output;
            if (Directory.Exists(outputDirectory) && Directory.EnumerateFileSystemEntries(outputDirectory).Any())
                throw new BuildFailedException("Preserve or move the previous build first: " + outputDirectory);
            string company = PlayerSettings.companyName;
            string product = PlayerSettings.productName;
            try
            {
                // Keep the lab separate from the user's existing EpicPC save directory.
                if (target == BuildTarget.StandaloneWindows64)
                {
                    PlayerSettings.companyName = "PS4PortLab";
                    PlayerSettings.productName = "EpicPortLab";
                }
                BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = scenes, locationPathName = output, target = target,
                    options = BuildOptions.Development | BuildOptions.AllowDebugging
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new BuildFailedException("Build failed: " + report.summary.result);
                string receiptName = target == BuildTarget.PS4 ? "PS4Standard" : "WindowsLab";
                Directory.CreateDirectory("Builds");
                File.WriteAllText("Builds/build-" + receiptName + ".json", JsonUtility.ToJson(new Receipt
                {
                    StartedUtc = startedUtc, Result = report.summary.result.ToString(),
                    Target = target.ToString(), Output = Path.GetFullPath(output),
                    UnityVersion = Application.unityVersion, SceneCount = scenes.Length,
                    TotalBytes = report.summary.totalSize
                }, true));
                Debug.Log("[EpicPort] Built development player: " + output);
            }
            finally
            {
                PlayerSettings.companyName = company;
                PlayerSettings.productName = product;
            }
        }
    }
}
