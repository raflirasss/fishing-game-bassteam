using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BassTeam.Editor
{
    /// <summary>The "Bass Team" menu in the Unity Editor.</summary>
    public static class BassTeamMenu
    {
        private const string ImportItem = "Bass Team/Import Submissions";
        private const string CheckItem = "Bass Team/Check Setup";
        private const string BuildItem = "Bass Team/Build Windows";

        [MenuItem(ImportItem, false, 1)]
        private static void Import()
        {
            ImportReport report = SubmissionImporter.ImportAll();
            Debug.Log(report);
            ImportReportWindow.Show(report);
        }

        [MenuItem(CheckItem, false, 2)]
        private static void Check()
        {
            int count = LogProblems();
            EditorUtility.DisplayDialog("Check Setup", count == 0
                ? "No problems found."
                : count + " problem(s) found. Click a line in the Console to jump to the object.", "OK");
        }

        [MenuItem(BuildItem, false, 3)]
        private static void Build()
        {
            if (LogProblems() > 0)
            {
                EditorUtility.DisplayDialog("Build stopped",
                    "Something is not set up correctly. Click a line in the Console to jump to the object.", "OK");
                return;
            }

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

        /// <summary>Every line in the Console selects the object it is about.</summary>
        private static int LogProblems()
        {
            List<SetupCheck.Problem> problems = SetupCheck.FindProblems();
            foreach (SetupCheck.Problem problem in problems)
            {
                Debug.LogError(problem.Text, problem.Target);
            }

            return problems.Count;
        }

        private static bool ConfirmDummies(string[] names)
        {
            return EditorUtility.DisplayDialog("There is still DUMMY data",
                "Not complete yet: " + string.Join(", ", names) + ".\n\n"
                + "A build with DUMMY data is only for testing. Do not give it to Bass.",
                "Build for testing", "Cancel");
        }

        [MenuItem(ImportItem, true)]
        [MenuItem(CheckItem, true)]
        [MenuItem(BuildItem, true)]
        private static bool IsEditing()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }
    }
}
