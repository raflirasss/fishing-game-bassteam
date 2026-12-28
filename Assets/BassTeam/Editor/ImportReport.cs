using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace BassTeam.Editor
{
    /// <summary>What an import found, per person and in general.</summary>
    public sealed class ImportReport
    {
        public readonly List<string> Problems = new List<string>();
        public readonly List<PersonReport> People = new List<PersonReport>();

        public override string ToString()
        {
            int complete = People.Count(person => person.IsComplete);
            return string.Join("\n", new[] { "Import finished: " + complete + " of " + People.Count + " complete" }
                .Concat(Problems.Select(problem => "! " + problem))
                .Concat(People.Select(person => person.ToString())));
        }
    }

    /// <summary>What one colleague sent, and what should be looked at.</summary>
    public sealed class PersonReport
    {
        public const int MaxLetterWords = 120;
        public const float MaxVoiceSeconds = 30f;

        /// <summary>Converting a recording can add a few milliseconds.</summary>
        private const float VoiceTolerance = 0.05f;

        public readonly string Name;
        public readonly List<string> Missing = new List<string>();
        public readonly List<string> Warnings = new List<string>();
        public readonly List<string> Extras = new List<string>();
        public bool HasSent;
        public bool EditedByHand;

        public PersonReport(string name)
        {
            Name = name;
        }

        public bool IsComplete => Missing.Count == 0;

        public void CheckItemSize(Vector2Int size)
        {
            if (size.x != PersonData.ItemSize || size.y != PersonData.ItemSize)
            {
                Warnings.Add("item picture is " + size.x + "x" + size.y + ", should be 64x64");
            }
        }

        public void CheckLetter(string letter)
        {
            int words = SubmissionText.CountWords(letter);
            if (words > MaxLetterWords)
            {
                Warnings.Add("letter has " + words + " words, limit is " + MaxLetterWords);
            }
        }

        public void CheckVoice(float seconds)
        {
            string length = seconds.ToString("0.0", CultureInfo.InvariantCulture) + " s";
            Extras.Add("voice note " + length);
            if (seconds > MaxVoiceSeconds + VoiceTolerance)
            {
                Warnings.Add("voice note is " + length + ", limit is " + MaxVoiceSeconds + " s");
            }
        }

        public override string ToString()
        {
            string text = Name + ": ";
            if (EditedByHand)
            {
                text += "edited by hand, left alone";
                text += IsComplete ? string.Empty : ", missing " + string.Join(", ", Missing);
            }
            else if (!HasSent)
            {
                text += "nothing sent yet, DUMMY stays";
            }
            else
            {
                text += IsComplete ? "complete" : "missing " + string.Join(", ", Missing);
                text += Extras.Count > 0 ? " (with " + string.Join(", ", Extras) + ")" : string.Empty;
            }

            return text + string.Concat(Warnings.Select(warning => "\n    ! " + warning));
        }
    }
}
