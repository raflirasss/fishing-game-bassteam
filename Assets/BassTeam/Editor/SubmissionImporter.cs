using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BassTeam.Editor
{
    /// <summary>
    /// Copies files from Submissions/ into the project and fills one PersonData per colleague.
    /// Safe to run again at any time.
    /// </summary>
    public static class SubmissionImporter
    {
        private const string Source = "Submissions";
        private const string ItemFolder = "Assets/BassTeam/Art/Items";
        private const string PhotoFolder = "Assets/BassTeam/Art/Photos";
        private const string VoiceFolder = "Assets/BassTeam/Audio/Voice";
        private const string RosterPath = "Assets/BassTeam/Data/Roster.asset";
        private const string DummyMark = "DUMMY";

        private static readonly string[] PhotoTypes = { ".jpg", ".jpeg", ".png" };
        private static readonly string[] VoiceTypes = { ".ogg", ".wav", ".mp3" };

        /// <returns>The number of people that were updated.</returns>
        public static int ImportAll()
        {
            var roster = AssetDatabase.LoadAssetAtPath<Roster>(RosterPath);
            Dictionary<string, string> itemNames = ReadItemNames(Path.Combine(Source, "people.csv"));
            PersonData[] people = roster.people.Where(p => itemNames.ContainsKey(p.personName)).ToArray();

            foreach (PersonData person in people)
            {
                string name = person.personName;
                CopyIfPresent(name + "_item", new[] { ".png" }, ItemFolder);
                Replace(name + "_photo", PhotoTypes, PhotoFolder);
                Replace(name + "_voice", VoiceTypes, VoiceFolder);
            }

            AssetDatabase.Refresh();
            foreach (PersonData person in people)
            {
                Fill(person, itemNames[person.personName]);
            }

            AssetDatabase.SaveAssets();
            return people.Length;
        }

        private static void Fill(PersonData person, string itemName)
        {
            string name = person.personName;
            string letterPath = Path.Combine(Source, name + "_letter.txt");
            person.itemName = itemName;
            person.itemSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ItemFolder + "/" + name + "_item.png");
            person.letter = File.Exists(letterPath) ? CleanText(File.ReadAllText(letterPath)) : string.Empty;
            person.photo = Load<Texture2D>(PhotoFolder, name + "_photo", PhotoTypes);
            person.voice = Load<AudioClip>(VoiceFolder, name + "_voice", VoiceTypes);
            person.waveform = person.voice != null ? WaveformBuilder.Build(person.voice) : new float[0];
            person.isDummy = person.letter.Length == 0 || person.letter.Contains(DummyMark)
                || itemName.Contains(DummyMark);
            EditorUtility.SetDirty(person);
        }

        private static Dictionary<string, string> ReadItemNames(string path)
        {
            // Skip the header row: name,item_name.
            return CsvReader.Read(File.ReadAllText(path)).Skip(1).Where(row => row.Length >= 2)
                .GroupBy(row => row[0], StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.Last()[1], StringComparer.OrdinalIgnoreCase);
        }

        private static string CleanText(string text)
        {
            return text.Replace("\uFEFF", string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Trim();
        }

        /// <summary>Copies the new file and removes older versions, also when the submission was withdrawn.</summary>
        private static void Replace(string fileName, string[] types, string folder)
        {
            string current = CopyIfPresent(fileName, types, folder);
            foreach (string type in types)
            {
                string old = folder + "/" + fileName + type;
                if (old != current && File.Exists(old))
                {
                    AssetDatabase.DeleteAsset(old);
                }
            }
        }

        /// <returns>The project path of the copied file, or null when nothing was submitted.</returns>
        private static string CopyIfPresent(string fileName, string[] types, string folder)
        {
            foreach (string type in types)
            {
                string from = Path.Combine(Source, fileName + type);
                if (!File.Exists(from))
                {
                    continue;
                }

                string to = folder + "/" + fileName + type;
                Directory.CreateDirectory(folder);
                if (!File.Exists(to) || !File.ReadAllBytes(from).SequenceEqual(File.ReadAllBytes(to)))
                {
                    File.Copy(from, to, true);
                }

                return to;
            }

            return null;
        }

        private static T Load<T>(string folder, string fileName, string[] types) where T : UnityEngine.Object
        {
            return types.Select(type => AssetDatabase.LoadAssetAtPath<T>(folder + "/" + fileName + type))
                .FirstOrDefault(asset => asset != null);
        }
    }
}
