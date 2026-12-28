using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BassTeam.Editor
{
    /// <summary>Builds the Windows game into Build/Windows, where the installer script picks it up.</summary>
    public static class WindowsBuild
    {
        public const string OutputPath = "Build/Windows/BassTeam.exe";

        private const string ScenePath = "Assets/BassTeam/Scenes/Main.unity";
        private const string RosterPath = "Assets/BassTeam/Data/Roster.asset";
        private const string IconPath = "Assets/BassTeam/Art/Icon/icon_{0}.png";

        /// <summary>Everyone who still has placeholder content.</summary>
        public static string[] FindDummies()
        {
            return AssetDatabase.LoadAssetAtPath<Roster>(RosterPath).people
                .Where(person => person.isDummy).Select(person => person.personName).ToArray();
        }

        public static BuildSummary Build()
        {
            ApplySettings();
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = OutputPath,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None,
            };
            return BuildPipeline.BuildPlayer(options).summary;
        }

        private static void ApplySettings()
        {
            PlayerSettings.companyName = "Bass Team";
            PlayerSettings.productName = "Bass Team";
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;

            // A second window would play the music twice and overwrite the progress of the first one.
            PlayerSettings.forceSingleInstance = true;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.SetIcons(NamedBuildTarget.Standalone, LoadIcons(), IconKind.Any);
            AssetDatabase.SaveAssets();
        }

        private static Texture2D[] LoadIcons()
        {
            return PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Any)
                .Select(size => string.Format(IconPath, size))
                .Select(path => AssetDatabase.LoadAssetAtPath<Texture2D>(path)
                    ?? throw new InvalidOperationException(path + " is missing. Run python tools/make_icon.py."))
                .ToArray();
        }
    }
}
