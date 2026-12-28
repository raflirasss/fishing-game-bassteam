using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BassTeam.Editor
{
    /// <summary>Shows the result of the last import, one box per person.</summary>
    public sealed class ImportReportWindow : EditorWindow
    {
        [Serializable]
        private struct Line
        {
            public string text;
            public MessageType type;
        }

        [SerializeField] private List<Line> lines = new List<Line>();
        [SerializeField] private string summary = string.Empty;
        [SerializeField] private Vector2 scroll;

        public static void Show(ImportReport report)
        {
            var window = GetWindow<ImportReportWindow>("Import Report");
            window.minSize = new Vector2(460, 420);
            window.summary = report.People.Count(person => person.IsComplete) + " of " + report.People.Count
                + " people are complete";
            window.lines = report.Problems.Select(problem => new Line { text = problem, type = MessageType.Error })
                .Concat(report.People.Select(person => new Line { text = person.ToString(), type = TypeOf(person) }))
                .ToList();
            window.Repaint();
        }

        private static MessageType TypeOf(PersonReport person)
        {
            if (!person.HasSent && !person.EditedByHand)
            {
                return MessageType.None;
            }

            return person.IsComplete && person.Warnings.Count == 0 ? MessageType.Info : MessageType.Warning;
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField(summary, EditorStyles.boldLabel);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            foreach (Line line in lines)
            {
                EditorGUILayout.HelpBox(line.text, line.type);
            }

            EditorGUILayout.EndScrollView();
        }
    }
}
