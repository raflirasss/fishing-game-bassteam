using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BassTeam.Editor
{
    /// <summary>Finds things that easily go wrong while editing by hand, before the game does.</summary>
    public static class SetupCheck
    {
        public const string ScenePath = "Assets/BassTeam/Scenes/Main.unity";
        public const string RosterPath = "Assets/BassTeam/Data/Roster.asset";

        public readonly struct Problem
        {
            public readonly string Text;
            public readonly Object Target;

            public Problem(string text, Object target)
            {
                Text = text;
                Target = target;
            }
        }

        /// <summary>Checks the Main scene, and opens it for a moment when another scene is open.</summary>
        public static List<Problem> FindProblems()
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (scene.isLoaded)
            {
                return FindProblems(scene);
            }

            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            List<Problem> problems = FindProblems(scene);
            EditorSceneManager.CloseScene(scene, true);
            return problems;
        }

        public static List<Problem> FindProblems(Scene scene)
        {
            var problems = new List<Problem>();
            GameObject[] roots = scene.GetRootGameObjects();
            foreach (Transform transform in roots.SelectMany(root => root.GetComponentsInChildren<Transform>(true)))
            {
                CheckScripts(transform.gameObject, problems);
                CheckShape(transform, problems);
            }

            BookPanel book = roots.Select(root => root.GetComponentInChildren<BookPanel>(true))
                .FirstOrDefault(panel => panel != null);
            CheckRoster(book, problems);
            return problems;
        }

        private static void CheckScripts(GameObject owner, List<Problem> problems)
        {
            foreach (MonoBehaviour script in owner.GetComponents<MonoBehaviour>())
            {
                if (script == null)
                {
                    problems.Add(new Problem("\"" + owner.name + "\" has a missing script.", owner));
                }
                else if (script.GetType().Assembly == typeof(FishingGame).Assembly)
                {
                    CheckFields(script, problems);
                }
            }
        }

        private static void CheckFields(MonoBehaviour script, List<Problem> problems)
        {
            SerializedProperty field = new SerializedObject(script).GetIterator();
            while (field.NextVisible(true))
            {
                // Names that start with m_ belong to Unity itself.
                bool empty = field.propertyType == SerializedPropertyType.ObjectReference
                    && field.objectReferenceValue == null && !field.propertyPath.StartsWith("m_");
                if (empty)
                {
                    problems.Add(new Problem("\"" + script.name + "\" > " + script.GetType().Name + " > "
                        + field.displayName + " is empty (" + field.propertyPath + ").", script));
                }
            }
        }

        private static void CheckShape(Transform transform, List<Problem> problems)
        {
            // Unity itself scales the Canvas.
            if (!(transform is RectTransform) || transform.GetComponent<Canvas>() != null)
            {
                return;
            }

            if (transform.localScale != Vector3.one || transform.localRotation != Quaternion.identity)
            {
                problems.Add(new Problem("\"" + transform.name + "\" is scaled or rotated, which blurs pixel art. "
                    + "Set Scale to 1 and Rotation to 0, and change Width and Height instead.", transform));
            }
        }

        private static void CheckRoster(BookPanel book, List<Problem> problems)
        {
            var roster = AssetDatabase.LoadAssetAtPath<Roster>(RosterPath);
            if (roster == null || roster.people.Length == 0)
            {
                problems.Add(new Problem("The Roster has no people. Use Bass Team > Import Submissions.", roster));
                return;
            }

            if (roster.people.Any(person => person == null))
            {
                problems.Add(new Problem("The Roster has an empty entry.", roster));
            }

            PersonData[] people = roster.people.Where(person => person != null).ToArray();
            foreach (PersonData person in people)
            {
                if (string.IsNullOrWhiteSpace(person.personName) || person.itemSprite == null)
                {
                    problems.Add(new Problem("\"" + person.name + "\" needs a name and an item picture.", person));
                }

                if (person.voice != null && person.waveform.Length == 0)
                {
                    problems.Add(new Problem("The voice note of \"" + person.name + "\" has no waveform yet. "
                        + "Tick Edited By Hand and use Bass Team > Import Submissions.", person));
                }
            }

            foreach (IGrouping<string, PersonData> group in people.GroupBy(person => person.personName))
            {
                if (group.Count() > 1)
                {
                    problems.Add(new Problem("The name \"" + group.Key + "\" is used twice.", group.Last()));
                }
            }

            int slots = book == null ? 0 : new SerializedObject(book).FindProperty("slots").arraySize;
            if (people.Length > slots)
            {
                problems.Add(new Problem("There are " + people.Length + " people but only " + slots
                    + " slots in the book. Duplicate a slot and add it to Slots.", book));
            }
        }
    }
}
