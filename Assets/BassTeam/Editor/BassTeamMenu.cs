using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BassTeam.Editor
{
    /// <summary>The "Bass Team" menu in the Unity Editor.</summary>
    public static class BassTeamMenu
    {
        private const string ImportItem = "Bass Team/Import Submissions";
        private const string BuildItem = "Bass Team/Build Windows";

        [MenuItem(ImportItem, false, 1)]
        private static void Import()
        {
            ImportReport report = SubmissionImporter.ImportAll();
            Debug.Log(report);
            ImportReportWindow.Show(report);
        }

        [MenuItem(BuildItem, false, 2)]
        private static void Build()
        {
            string[] dummies = WindowsBuild.FindDummies();
            if (dummies.Length > 0 && !ConfirmDummies(dummies))
            {
                Debug.Log("Build cancelled: there is still DUMMY data.");
                return;
            }

            BuildSummary summary = WindowsBuild.Build();
            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log("Build finished: " + summary.outputPath);
                EditorUtility.RevealInFinder(WindowsBuild.OutputPath);
            }
            else
            {
                EditorUtility.DisplayDialog("Build failed", "Please look at the errors in the Console.", "OK");
            }
        }

        private static bool ConfirmDummies(string[] names)
        {
            return EditorUtility.DisplayDialog("There is still DUMMY data",
                "Not complete yet: " + string.Join(", ", names) + ".\n\n"
                + "A build with DUMMY data is only for testing. Do not give it to Bass.",
                "Build for testing", "Cancel");
        }

        [MenuItem(ImportItem, true)]
        [MenuItem(BuildItem, true)]
        private static bool IsEditing()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }
    }
}
