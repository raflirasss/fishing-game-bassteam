using System.IO;
using System.Text;

namespace BassTeam.Editor
{
    /// <summary>Reads text the way people really send it: Notepad, Word, Excel, Mac or phone.</summary>
    public static class SubmissionText
    {
        private const int WindowsWestern = 1252;

        public static string Read(string path)
        {
            // Also works while the file is still open in Excel or Word.
            using (var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var bytes = new MemoryStream())
            {
                file.CopyTo(bytes);
                return Clean(Decode(bytes.ToArray()));
            }
        }

        public static string Decode(byte[] bytes)
        {
            using (var reader = new StreamReader(new MemoryStream(bytes), new UTF8Encoding(false, true), true))
            {
                try
                {
                    return reader.ReadToEnd();
                }
                catch (DecoderFallbackException)
                {
                    // Older Windows programs do not save as UTF-8.
                    return Encoding.GetEncoding(WindowsWestern).GetString(bytes);
                }
            }
        }

        /// <summary>One kind of line break, joined accents, and no invisible characters.</summary>
        public static string Clean(string text)
        {
            var clean = new StringBuilder();
            foreach (char c in text.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\t', ' '))
            {
                bool invisible = c == '\uFEFF' || c == '\u200B' || c == '\u200D' || c == '\u00AD' || c == '\uFE0F'
                    || (char.IsControl(c) && c != '\n');
                if (!invisible)
                {
                    clean.Append(c);
                }
            }

            return clean.ToString().Normalize(NormalizationForm.FormC).Trim();
        }

        /// <summary>Leaves out characters such as emoji that the font cannot draw.</summary>
        /// <param name="removed">The characters that were left out, or an empty text.</param>
        public static string KeepDrawable(string text, System.Predicate<uint> canDraw, out string removed)
        {
            var kept = new StringBuilder();
            var left = new StringBuilder();
            bool afterGap = false;
            for (int i = 0; i < text.Length; i++)
            {
                bool pair = i + 1 < text.Length && char.IsSurrogatePair(text[i], text[i + 1]);
                string character = text.Substring(i, pair ? 2 : 1);
                uint code = pair ? (uint)char.ConvertToUtf32(text, i) : text[i];
                bool keep = character == "\n" || canDraw(code);
                if (!keep && !left.ToString().Contains(character))
                {
                    left.Append(character);
                }

                if (keep)
                {
                    // "Dear Bass <fish>," becomes "Dear Bass,", without the space in between.
                    bool strandedSpace = afterGap && kept.Length > 0 && kept[kept.Length - 1] == ' '
                        && !char.IsLetterOrDigit(character[0]);
                    kept.Length -= strandedSpace ? 1 : 0;
                    kept.Append(character);
                }

                afterGap = !keep;
                i += pair ? 1 : 0;
            }

            removed = left.ToString();
            return kept.ToString().Trim();
        }

        public static int CountWords(string text)
        {
            return text.Split(new[] { ' ', '\n', '\u00A0' }, System.StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
}
