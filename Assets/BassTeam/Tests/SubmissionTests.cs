using System.Collections.Generic;
using System.Text;
using BassTeam.Editor;
using NUnit.Framework;
using UnityEngine;

namespace BassTeam.Tests
{
    public sealed class SubmissionTests
    {
        [Test]
        public void CsvWithSemicolonsFromExcelIsRead()
        {
            List<string[]> rows = CsvReader.Read("name;item_name\r\nJay;Kitchen Knife, big\r\n");
            Assert.AreEqual(new[] { "Jay", "Kitchen Knife, big" }, rows[1]);
        }

        [Test]
        public void CsvWithCommasKeepsSemicolonsInValues()
        {
            List<string[]> rows = CsvReader.Read("name,item_name\nJay,Knife; Fork\n");
            Assert.AreEqual(new[] { "Jay", "Knife; Fork" }, rows[1]);
        }

        [Test]
        public void LettersFromDifferentProgramsAreReadCorrectly()
        {
            const string text = "Café “Bass” – it’s";
            Assert.AreEqual(text, SubmissionText.Decode(new UTF8Encoding(false).GetBytes(text)));
            Assert.AreEqual(text, SubmissionText.Decode(Join(new UTF8Encoding(true), text)));
            Assert.AreEqual(text, SubmissionText.Decode(Join(Encoding.Unicode, text)));
            Assert.AreEqual(text, SubmissionText.Decode(Encoding.GetEncoding(1252).GetBytes(text)));
        }

        [Test]
        public void CleaningJoinsAccentsAndLineBreaks()
        {
            Assert.AreEqual("Café\n\nBass", SubmissionText.Clean("\uFEFFCafe\u0301\r\n\r\nBass\u200B \r\n"));
        }

        [Test]
        public void EmojiAreLeftOutAndReported()
        {
            string kept = SubmissionText.KeepDrawable("Bye 😀 Bass 😀🐟😀!\nJay", code => code < 256, out string removed);
            Assert.AreEqual("Bye Bass!\nJay", kept);
            Assert.AreEqual("😀🐟", removed);
        }

        [Test]
        public void WordsAreCounted()
        {
            Assert.AreEqual(4, SubmissionText.CountWords("Dear  Bass,\n\nthank you"));
            Assert.AreEqual(0, SubmissionText.CountWords(string.Empty));
        }

        [TestCase(120, 0)]
        [TestCase(121, 1)]
        public void LongLettersAreReported(int words, int warnings)
        {
            var report = new PersonReport("Jay");
            report.CheckLetter(string.Join(" ", new string[words]).Replace(" ", "a ") + "a");
            Assert.AreEqual(warnings, report.Warnings.Count);
        }

        [TestCase(64, 64, 0)]
        [TestCase(128, 128, 1)]
        [TestCase(64, 63, 1)]
        public void WrongItemSizesAreReported(int width, int height, int warnings)
        {
            var report = new PersonReport("Jay");
            report.CheckItemSize(new Vector2Int(width, height));
            Assert.AreEqual(warnings, report.Warnings.Count);
        }

        [TestCase(30f, 0)]
        [TestCase(30.5f, 1)]
        public void LongVoiceNotesAreReported(float seconds, int warnings)
        {
            var report = new PersonReport("Jay");
            report.CheckVoice(seconds);
            Assert.AreEqual(warnings, report.Warnings.Count);
        }

        [Test]
        public void SidewaysPhoneJpgIsTurned()
        {
            // Orientation 6: the left side of the stored picture belongs at the top.
            Texture2D photo = Load(PhotoRotation.MakeUpright(PhoneJpg(6)));
            Assert.AreEqual(new Vector2Int(32, 64), new Vector2Int(photo.width, photo.height));
            Assert.Greater(photo.GetPixel(16, 56).r, 0.8f, "red at the top");
            Assert.Greater(photo.GetPixel(16, 8).b, 0.8f, "blue at the bottom");
            Object.DestroyImmediate(photo);
        }

        [Test]
        public void UprightPhotoStaysUntouched()
        {
            byte[] file = PhoneJpg(1);
            Assert.AreSame(file, PhotoRotation.MakeUpright(file));
        }

        [Test]
        public void UnreadablePhotoIsRefused()
        {
            Assert.IsNull(PhotoRotation.MakeUpright(Encoding.ASCII.GetBytes("this is not a photo")));
        }

        /// <summary>64x32, left half red and right half blue, with an EXIF orientation like phones write it.</summary>
        private static byte[] PhoneJpg(byte orientation)
        {
            var picture = new Texture2D(64, 32, TextureFormat.RGB24, false);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    picture.SetPixel(x, y, x < 32 ? Color.red : Color.blue);
                }
            }

            byte[] jpg = picture.EncodeToJPG(95);
            Object.DestroyImmediate(picture);
            byte[] exif =
            {
                0xFF, 0xE1, 0, 34, (byte)'E', (byte)'x', (byte)'i', (byte)'f', 0, 0,
                (byte)'M', (byte)'M', 0, 42, 0, 0, 0, 8, 0, 1,
                0x01, 0x12, 0, 3, 0, 0, 0, 1, 0, orientation, 0, 0, 0, 0, 0, 0,
            };
            var file = new List<byte> { jpg[0], jpg[1] };
            file.AddRange(exif);
            file.AddRange(new System.ArraySegment<byte>(jpg, 2, jpg.Length - 2));
            return file.ToArray();
        }

        private static Texture2D Load(byte[] file)
        {
            var picture = new Texture2D(2, 2);
            Assert.IsTrue(picture.LoadImage(file));
            return picture;
        }

        private static byte[] Join(Encoding encoding, string text)
        {
            var bytes = new List<byte>(encoding.GetPreamble());
            bytes.AddRange(encoding.GetBytes(text));
            return bytes.ToArray();
        }
    }
}
