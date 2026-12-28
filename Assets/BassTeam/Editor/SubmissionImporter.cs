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
    /// Whatever has not been sent stays a DUMMY placeholder, and people marked as edited by hand stay untouched.
    /// Safe to run again at any time.
    /// </summary>
    public sealed class SubmissionImporter
    {
        private const string SubmissionFolder = "Submissions";
        private const string ItemFolder = "Assets/BassTeam/Art/Items";
        private const string PhotoFolder = "Assets/BassTeam/Art/Photos";
        private const string VoiceFolder = "Assets/BassTeam/Audio/Voice";
        private const string PeopleFolder = "Assets/BassTeam/Data/People";
        private const string FontPath = "Assets/BassTeam/Fonts/Jersey10-px16.asset";
        private const string PeopleFile = "people.csv";
        private const string NewItemName = "DUMMY Item";
        private const string NewLetter = "DUMMY letter";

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
            Dictionary<string, string> placeholderNames = ReadItemNames(DummyCheck.PlaceholderFolder);
            PersonData[] people = LoadPeople(placeholderNames.Keys)
                .Where(person => !string.IsNullOrWhiteSpace(person.personName)).ToArray();
            Dictionary<string, string> itemNames = ReadItemNames(source);
            if (!File.Exists(Path.Combine(source, PeopleFile)))
            {
                report.Problems.Add(PeopleFile + " was not found in " + source + ", so there are no item names.");
            }

            var known = new HashSet<string>(people.Select(p => p.personName), StringComparer.OrdinalIgnoreCase);
            foreach (string unknown in itemNames.Keys.Where(name => !known.Contains(name)))
            {
                report.Problems.Add(PeopleFile + " has an unknown name: " + unknown);
            }

            if (!converter.IsAvailable)
            {
                report.Problems.Add("ffmpeg was not found. Voice notes keep their own volume, and .m4a and .opus "
                    + "files are skipped. Install it with \"winget install Gyan.FFmpeg\" and import again.");
            }

            List<Submission> submissions = people.Select(person => new Submission
            {
                Person = person,
                Name = person.personName,
                PlaceholderItemName = placeholderNames.TryGetValue(person.personName, out string placeholder)
                    ? placeholder : NewItemName,
                ItemName = itemNames.TryGetValue(person.personName, out string itemName) ? itemName : string.Empty,
                Report = new PersonReport(person.personName) { EditedByHand = person.editedByHand },
            }).ToList();

            foreach (string folder in new[] { ItemFolder, PhotoFolder, VoiceFolder })
            {
                Directory.CreateDirectory(folder);
            }

            foreach (Submission submission in submissions)
            {
                CopyFiles(submission);
            }

            AssetDatabase.Refresh();
            foreach (Submission submission in submissions)
            {
                FillPerson(submission);
                report.People.Add(submission.Report);
            }

            AssetDatabase.SaveAssets();
            ReportUnusedFiles();
            return report;
        }

        /// <summary>
        /// The Roster decides who is in the game and in which order. Only people who were deleted by accident,
        /// which leaves an empty entry behind, are created again.
        /// </summary>
        private static PersonData[] LoadPeople(IEnumerable<string> defaultNames)
        {
            var roster = AssetDatabase.LoadAssetAtPath<Roster>(SetupCheck.RosterPath);
            PersonData[] people = roster.people.Length > 0
                ? roster.people.ToArray()
                : new PersonData[defaultNames.Count()];
            var missing = new Queue<string>(defaultNames.Where(
                name => people.All(person => person == null || person.personName != name)));
            for (int i = 0; i < people.Length; i++)
            {
                if (people[i] == null && missing.Count > 0)
                {
                    people[i] = LoadOrCreatePerson(missing.Dequeue());
                }
            }

            people = people.Where(person => person != null).ToArray();
            if (!roster.people.SequenceEqual(people))
            {
                roster.people = people;
                EditorUtility.SetDirty(roster);
            }

            return people;
        }

        private static PersonData LoadOrCreatePerson(string name)
        {
            string path = PeopleFolder + "/" + name + ".asset";
            var person = AssetDatabase.LoadAssetAtPath<PersonData>(path);
            if (person == null)
            {
                Directory.CreateDirectory(PeopleFolder);
                person = ScriptableObject.CreateInstance<PersonData>();
                person.personName = name;
                AssetDatabase.CreateAsset(person, path);
            }

            return person;
        }

        private void CopyFiles(Submission submission)
        {
            string item = Find(source, submission.Name + "_item", ".png");
            string letter = Find(source, submission.Name + "_letter", ".txt");
            string photo = Find(source, submission.Name + "_photo", PhotoTypes);
            string voice = Find(source, submission.Name + "_voice", VoiceTypes);
            submission.Report.HasSent = submission.ItemName.Length > 0 || item != null || letter != null
                || photo != null || voice != null;

            if (submission.Report.EditedByHand)
            {
                return;
            }

            // Photo and voice note are optional, so a real letter never gets a DUMMY photo next to it.
            if (!submission.Report.HasSent)
            {
                photo = Find(DummyCheck.PlaceholderFolder, submission.Name + "_photo", PhotoTypes);
                voice = Find(DummyCheck.PlaceholderFolder, submission.Name + "_voice", VoiceTypes);
            }

            CopyItem(submission, item);
            submission.Letter = ReadLetter(submission, letter);
            CopyPhoto(submission, photo);
            CopyVoice(submission, voice);
        }

        private static void CopyItem(Submission submission, string file)
        {
            string target = ItemFolder + "/" + submission.Name + "_item.png";
            if (file != null)
            {
                byte[] picture = File.ReadAllBytes(file);
                Vector2Int size = PictureSize(picture);
                if (size != Vector2Int.zero)
                {
                    submission.Report.CheckItemSize(size);
                    WriteIfChanged(target, picture);
                    return;
                }

                submission.Report.Warnings.Add(Path.GetFileName(file) + " is not a readable PNG");
            }

            // Final art may also be placed in the project by hand, so never put a placeholder over it.
            string placeholder = Path.Combine(DummyCheck.PlaceholderFolder, submission.Name + "_item.png");
            if (!File.Exists(target) && File.Exists(placeholder))
            {
                File.Copy(placeholder, target);
            }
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

        private static void FillPerson(Submission submission)
        {
            PersonData person = submission.Person;
            PersonReport personReport = submission.Report;
            if (personReport.EditedByHand)
            {
                AddIfMissing(personReport, !DummyCheck.IsDummy(person), "real content, there is still DUMMY data");
                SetWaveform(person);
                EditorUtility.SetDirty(person);
                return;
            }

            string itemName = KeepDrawable(submission.ItemName, "item name", personReport);
            bool hasName = itemName.Length > 0;
            bool hasLetter = submission.Letter.Length > 0;
            person.itemName = hasName ? itemName : submission.PlaceholderItemName;
            person.itemSprite = AssetDatabase.LoadAssetAtPath<Sprite>(
                ItemFolder + "/" + submission.Name + "_item.png");
            person.letter = hasLetter
                ? submission.Letter
                : ReadPlaceholderLetter(submission.Name);
            person.photo = Load<Texture2D>(submission.PhotoPath);
            person.voice = Load<AudioClip>(submission.VoicePath);
            SetWaveform(person);

            AddIfMissing(personReport, hasName, "item name");
            AddIfMissing(personReport, DummyCheck.HasOwnPicture(person), "item picture");
            AddIfMissing(personReport, hasLetter, "letter");
            if (person.voice != null)
            {
                personReport.CheckVoice(person.voice.length);
            }

            if (!personReport.HasSent)
            {
                personReport.Warnings.Clear();
            }

            EditorUtility.SetDirty(person);
        }

        private static void SetWaveform(PersonData person)
        {
            person.waveform = person.voice != null ? WaveformBuilder.Build(person.voice) : new float[0];
        }

        private static string ReadPlaceholderLetter(string name)
        {
            string path = Path.Combine(DummyCheck.PlaceholderFolder, name + "_letter.txt");
            return File.Exists(path) ? SubmissionText.Read(path) : NewLetter;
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
            public PersonData Person;
            public string Name;
            public string ItemName;
            public string PlaceholderItemName;
            public string Letter;
            public string PhotoPath;
            public string VoicePath;
            public PersonReport Report;
        }
    }
}
