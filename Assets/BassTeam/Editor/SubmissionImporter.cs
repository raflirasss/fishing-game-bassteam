using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace BassTeam.Editor
{
    /// <summary>
    /// Copies files from Submissions/ into the project and fills one PersonData per colleague.
    /// Whatever has not been sent stays a DUMMY placeholder. Safe to run again at any time.
    /// </summary>
    public sealed class SubmissionImporter
    {
        private const string SubmissionFolder = "Submissions";
        private const string PlaceholderFolder = "tools/dummy_submissions";
        private const string ItemFolder = "Assets/BassTeam/Art/Items";
        private const string PhotoFolder = "Assets/BassTeam/Art/Photos";
        private const string VoiceFolder = "Assets/BassTeam/Audio/Voice";
        private const string PeopleFolder = "Assets/BassTeam/Data/People";
        private const string RosterPath = "Assets/BassTeam/Data/Roster.asset";
        private const string FontPath = "Assets/BassTeam/Fonts/Jersey10-px16.asset";
        private const string PeopleFile = "people.csv";
        private const string DummyMark = "DUMMY";

        private static string[] PhotoTypes => new[] { ".jpg", ".jpeg", ".png" };

        private static string[] VoiceTypes => new[] { ".ogg", ".wav", ".mp3", ".m4a", ".opus" };

        /// <summary>Formats that Unity can read without ffmpeg.</summary>
        private static string[] PlainVoiceTypes => new[] { ".ogg", ".wav", ".mp3" };

        private readonly string source;
        private readonly ImportReport report = new ImportReport();
        private readonly VoiceConverter converter = new VoiceConverter();
        private readonly HashSet<string> usedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private SubmissionImporter(string source)
        {
            this.source = source;
        }

        public static ImportReport ImportAll(string folder = SubmissionFolder)
        {
            return new SubmissionImporter(folder).Run();
        }

        private ImportReport Run()
        {
            Dictionary<string, string> placeholderNames = ReadItemNames(PlaceholderFolder);
            Dictionary<string, string> itemNames = ReadItemNames(source);
            if (!File.Exists(Path.Combine(source, PeopleFile)))
            {
                report.Problems.Add(PeopleFile + " was not found in " + source + ", so there are no item names.");
            }

            foreach (string unknown in itemNames.Keys.Where(name => !placeholderNames.ContainsKey(name)))
            {
                report.Problems.Add(PeopleFile + " has an unknown name: " + unknown);
            }

            if (!converter.IsAvailable)
            {
                report.Problems.Add("ffmpeg was not found. Voice notes keep their own volume, and .m4a and .opus "
                    + "files are skipped. Install it with \"winget install Gyan.FFmpeg\" and import again.");
            }

            List<Submission> submissions = placeholderNames.Select(entry => new Submission
            {
                Name = entry.Key,
                PlaceholderItemName = entry.Value,
                ItemName = itemNames.TryGetValue(entry.Key, out string itemName) ? itemName : string.Empty,
                Report = new PersonReport(entry.Key),
            }).ToList();

            foreach (string folder in new[] { ItemFolder, PhotoFolder, VoiceFolder, PeopleFolder })
            {
                Directory.CreateDirectory(folder);
            }

            foreach (Submission submission in submissions)
            {
                CopyFiles(submission);
            }

            AssetDatabase.Refresh();
            var people = new List<PersonData>();
            foreach (Submission submission in submissions)
            {
                people.Add(FillPerson(submission));
                report.People.Add(submission.Report);
            }

            UpdateRoster(people.ToArray());
            AssetDatabase.SaveAssets();
            ReportUnusedFiles();
            return report;
        }

        private void CopyFiles(Submission submission)
        {
            string item = Find(source, submission.Name + "_item", ".png");
            string letter = Find(source, submission.Name + "_letter", ".txt");
            string photo = Find(source, submission.Name + "_photo", PhotoTypes);
            string voice = Find(source, submission.Name + "_voice", VoiceTypes);
            submission.Report.HasSent = submission.ItemName.Length > 0 || item != null || letter != null
                || photo != null || voice != null;

            // Photo and voice note are optional, so a real letter never gets a DUMMY photo next to it.
            if (!submission.Report.HasSent)
            {
                photo = Find(PlaceholderFolder, submission.Name + "_photo", PhotoTypes);
                voice = Find(PlaceholderFolder, submission.Name + "_voice", VoiceTypes);
            }

            submission.HasOwnItem = CopyItem(submission, item);
            submission.Letter = ReadLetter(submission, letter);
            CopyPhoto(submission, photo);
            CopyVoice(submission, voice);
        }

        /// <returns>True when the project holds a real picture instead of the placeholder.</returns>
        private static bool CopyItem(Submission submission, string file)
        {
            string target = ItemFolder + "/" + submission.Name + "_item.png";
            byte[] placeholder = File.ReadAllBytes(
                Path.Combine(PlaceholderFolder, submission.Name + "_item.png"));
            if (file != null)
            {
                byte[] picture = File.ReadAllBytes(file);
                Vector2Int size = PictureSize(picture);
                if (size != Vector2Int.zero)
                {
                    submission.Report.CheckItemSize(size);
                    WriteIfChanged(target, picture);
                    return !picture.SequenceEqual(placeholder);
                }

                submission.Report.Warnings.Add(Path.GetFileName(file) + " is not a readable PNG");
            }

            // Final art may also be placed in the project by hand, so never put a placeholder over it.
            if (!File.Exists(target))
            {
                File.WriteAllBytes(target, placeholder);
            }

            return !File.ReadAllBytes(target).SequenceEqual(placeholder);
        }

        /// <returns>The submitted letter, or an empty text.</returns>
        private static string ReadLetter(Submission submission, string file)
        {
            if (file == null)
            {
                return string.Empty;
            }

            string letter = KeepDrawable(SubmissionText.Read(file), "letter", submission.Report);
            submission.Report.CheckLetter(letter);
            return letter;
        }

        private static void CopyPhoto(Submission submission, string file)
        {
            byte[] photo = file != null ? PhotoRotation.MakeUpright(File.ReadAllBytes(file)) : null;
            if (file != null && photo == null)
            {
                submission.Report.Warnings.Add(Path.GetFileName(file) + " is not a readable JPG or PNG");
            }

            string target = null;
            if (photo != null)
            {
                string type = Path.GetExtension(file).ToLowerInvariant() == ".png" ? ".png" : ".jpg";
                target = PhotoFolder + "/" + submission.Name + "_photo" + type;
                WriteIfChanged(target, photo);
                submission.Report.Extras.Add("photo");
            }

            submission.PhotoPath = target;
            DeleteOthers(PhotoFolder, submission.Name + "_photo", target);
        }

        private void CopyVoice(Submission submission, string file)
        {
            string target = null;
            if (file != null && converter.IsAvailable)
            {
                target = VoiceFolder + "/" + submission.Name + "_voice.ogg";
                if (!ConvertVoice(file, target))
                {
                    submission.Report.Warnings.Add(Path.GetFileName(file) + " is not a readable recording");
                    target = null;
                }
            }
            else if (file != null && PlainVoiceTypes.Contains(Path.GetExtension(file).ToLowerInvariant()))
            {
                target = VoiceFolder + "/" + submission.Name + "_voice" + Path.GetExtension(file).ToLowerInvariant();
                WriteIfChanged(target, File.ReadAllBytes(file));
            }
            else if (file != null)
            {
                submission.Report.Warnings.Add(Path.GetFileName(file) + " needs ffmpeg and was skipped");
            }

            submission.VoicePath = target;
            DeleteOthers(VoiceFolder, submission.Name + "_voice", target);
        }

        private bool ConvertVoice(string file, string target)
        {
            string converted = Path.Combine("Temp", "voice.ogg");
            File.Delete(converted);
            if (!converter.Convert(file, converted))
            {
                return false;
            }

            WriteIfChanged(target, File.ReadAllBytes(converted));
            return true;
        }

        private static PersonData FillPerson(Submission submission)
        {
            string path = PeopleFolder + "/" + submission.Name + ".asset";
            var person = AssetDatabase.LoadAssetAtPath<PersonData>(path);
            if (person == null)
            {
                person = ScriptableObject.CreateInstance<PersonData>();
                AssetDatabase.CreateAsset(person, path);
            }

            PersonReport personReport = submission.Report;
            string itemName = KeepDrawable(submission.ItemName, "item name", personReport);
            bool hasName = itemName.Length > 0;
            bool hasLetter = submission.Letter.Length > 0;
            AddIfMissing(personReport, hasName, "item name");
            AddIfMissing(personReport, submission.HasOwnItem, "item picture");
            AddIfMissing(personReport, hasLetter, "letter");

            person.personName = submission.Name;
            person.itemName = hasName ? itemName : submission.PlaceholderItemName;
            person.itemSprite = AssetDatabase.LoadAssetAtPath<Sprite>(
                ItemFolder + "/" + submission.Name + "_item.png");
            person.letter = hasLetter
                ? submission.Letter
                : SubmissionText.Read(Path.Combine(PlaceholderFolder, submission.Name + "_letter.txt"));
            person.photo = Load<Texture2D>(submission.PhotoPath);
            person.voice = Load<AudioClip>(submission.VoicePath);
            person.waveform = person.voice != null ? WaveformBuilder.Build(person.voice) : new float[0];
            person.isDummy = !personReport.IsComplete || person.letter.Contains(DummyMark)
                || person.itemName.Contains(DummyMark);
            if (person.voice != null)
            {
                personReport.CheckVoice(person.voice.length);
            }

            if (!personReport.HasSent)
            {
                personReport.Warnings.Clear();
            }

            EditorUtility.SetDirty(person);
            return person;
        }

        private static void AddIfMissing(PersonReport personReport, bool present, string part)
        {
            if (!present)
            {
                personReport.Missing.Add(part);
            }
        }

        private static string KeepDrawable(string text, string part, PersonReport personReport)
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            string kept = SubmissionText.KeepDrawable(
                text, font.characterLookupTable.ContainsKey, out string removed);
            if (removed.Length > 0)
            {
                personReport.Warnings.Add(part + " has characters the font cannot show, left out: " + removed);
            }

            return kept;
        }

        private static void UpdateRoster(PersonData[] people)
        {
            var roster = AssetDatabase.LoadAssetAtPath<Roster>(RosterPath);
            if (!roster.people.SequenceEqual(people))
            {
                roster.people = people;
                EditorUtility.SetDirty(roster);
            }
        }

        /// <summary>Typing mistakes in file names and unknown formats would otherwise go unnoticed.</summary>
        private void ReportUnusedFiles()
        {
            if (!Directory.Exists(source))
            {
                return;
            }

            IEnumerable<string> unused = Directory.GetFileSystemEntries(source).Select(Path.GetFileName)
                .Where(file => file != PeopleFile && file != "README.txt" && file != "desktop.ini"
                    && !file.StartsWith(".") && !file.StartsWith("~$") && !usedFiles.Contains(file));
            foreach (string file in unused)
            {
                report.Problems.Add("Not used, please check the name and type: " + file);
            }
        }

        private static Dictionary<string, string> ReadItemNames(string folder)
        {
            var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string path = Path.Combine(folder, PeopleFile);
            if (File.Exists(path))
            {
                // Skip the header row: name,item_name.
                foreach (string[] row in CsvReader.Read(SubmissionText.Read(path)).Skip(1))
                {
                    names[row[0]] = row.Length > 1 ? row[1] : string.Empty;
                }
            }

            names.Remove(string.Empty);
            return names;
        }

        private string Find(string folder, string fileName, params string[] types)
        {
            foreach (string type in types)
            {
                string path = Path.Combine(folder, fileName + type);
                if (File.Exists(path))
                {
                    if (folder == source)
                    {
                        usedFiles.Add(fileName + type);
                    }

                    return path;
                }
            }

            return null;
        }

        private static Vector2Int PictureSize(byte[] file)
        {
            var picture = new Texture2D(2, 2);
            Vector2Int size = picture.LoadImage(file)
                ? new Vector2Int(picture.width, picture.height)
                : Vector2Int.zero;
            UnityEngine.Object.DestroyImmediate(picture);
            return size;
        }

        private static void WriteIfChanged(string path, byte[] content)
        {
            if (!File.Exists(path) || !File.ReadAllBytes(path).SequenceEqual(content))
            {
                File.WriteAllBytes(path, content);
            }
        }

        /// <summary>Removes earlier versions, also when the submission was withdrawn.</summary>
        private static void DeleteOthers(string folder, string fileName, string keep)
        {
            foreach (string file in Directory.GetFiles(folder, fileName + ".*"))
            {
                string path = file.Replace('\\', '/');
                if (!path.EndsWith(".meta") && path != keep)
                {
                    AssetDatabase.DeleteAsset(path);
                }
            }
        }

        private static T Load<T>(string path) where T : UnityEngine.Object
        {
            return path != null ? AssetDatabase.LoadAssetAtPath<T>(path) : null;
        }

        private sealed class Submission
        {
            public string Name;
            public string ItemName;
            public string PlaceholderItemName;
            public string Letter;
            public string PhotoPath;
            public string VoicePath;
            public bool HasOwnItem;
            public PersonReport Report;
        }
    }
}
