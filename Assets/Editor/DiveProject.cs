using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace EchoDive
{
    [InitializeOnLoad]
    internal static class DiveProject
    {
        static DiveProject() => EditorApplication.delayCall += Configure;

        private static void Configure()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            PlayerSettings.productName = "Echo Dive";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.shabydev.echodive");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        }
    }
}
