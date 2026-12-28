using System.Collections.Generic;
using BassTeam.Editor;
using NUnit.Framework;
using UnityEngine;

namespace BassTeam.Tests
{
    public sealed class BookAndLetterTests
    {
        private static Vector2[] Slots => new[]
        {
            new Vector2(84, 64), new Vector2(172, 64), new Vector2(260, 64),
            new Vector2(84, 158), new Vector2(172, 158), new Vector2(260, 158),
            new Vector2(84, 252), new Vector2(172, 252), new Vector2(260, 252),
            new Vector2(378, 64), new Vector2(466, 64), new Vector2(554, 64),
            new Vector2(378, 158), new Vector2(466, 158), new Vector2(554, 158),
        };

        [TestCase(0, 1, 0, 1, TestName = "Right on the left page")]
        [TestCase(2, 1, 0, 9, TestName = "Right crosses to the right page")]
        [TestCase(9, -1, 0, 2, TestName = "Left crosses back")]
        [TestCase(8, 1, 0, 12, TestName = "Bottom row crosses one row up")]
        [TestCase(0, -1, 0, 0, TestName = "Left edge stays")]
        [TestCase(11, 1, 0, 11, TestName = "Right edge stays")]
        [TestCase(1, 0, 1, 4, TestName = "Down")]
        [TestCase(7, 0, 1, 7, TestName = "Bottom edge stays")]
        [TestCase(13, 0, 1, 13, TestName = "Bottom edge of the right page stays")]
        [TestCase(13, 0, -1, 10, TestName = "Up on the right page")]
        public void ArrowKeysFollowTheBookLayout(int from, int right, int down, int expected)
        {
            Assert.AreEqual(expected, BookGrid.Move(Slots, from, right, down));
        }

        [Test]
        public void EverySlotCanBeReachedWithArrowKeys()
        {
            var reached = new HashSet<int> { 0 };
            var open = new Queue<int>(reached);
            while (open.Count > 0)
            {
                int slot = open.Dequeue();
                foreach ((int right, int down) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int next = BookGrid.Move(Slots, slot, right, down);
                    if (reached.Add(next))
                    {
                        open.Enqueue(next);
                    }
                }
            }

            Assert.AreEqual(Slots.Length, reached.Count);
        }

        [TestCase(800, 600, 116, 87)]
        [TestCase(450, 800, 65, 116)]
        [TestCase(600, 600, 116, 116)]
        [TestCase(1200, 400, 116, 39)]
        [TestCase(50, 40, 116, 93)]
        public void PhotoKeepsItsProportions(int width, int height, int expectedWidth, int expectedHeight)
        {
            Assert.AreEqual(new Vector2Int(expectedWidth, expectedHeight), LetterPanel.FitPhoto(width, height, 116));
        }

        [Test]
        public void WaveformShowsLoudAndQuietParts()
        {
            var samples = new float[6400];
            for (int i = 3200; i < samples.Length; i++)
            {
                samples[i] = i % 2 == 0 ? 0.5f : -0.5f;
            }

            float[] bars = WaveformBuilder.Build(samples, Waveform.BarCount);
            Assert.AreEqual(64, bars.Length);
            Assert.AreEqual(0f, bars[0], 0.001f);
            Assert.AreEqual(1f, bars[63], 0.001f);
        }

        [Test]
        public void SilentOrTinyRecordingsDoNotBreakTheWaveform()
        {
            CollectionAssert.AreEqual(new float[64], WaveformBuilder.Build(new float[1000], 64));
            Assert.AreEqual(64, WaveformBuilder.Build(new float[] { 0.1f, 0.2f }, 64).Length);
            Assert.AreEqual(64, WaveformBuilder.Build(new float[0], 64).Length);
        }

        [Test]
        public void CsvHandlesQuotesCommasAndWindowsLineEndings()
        {
            List<string[]> rows = CsvReader.Read("\uFEFFname,item_name\r\nJay,\"Knife, \"\"sharp\"\"\"\r\n\r\nBen, Mug \r\n");
            Assert.AreEqual(3, rows.Count);
            CollectionAssert.AreEqual(new[] { "name", "item_name" }, rows[0]);
            CollectionAssert.AreEqual(new[] { "Jay", "Knife, \"sharp\"" }, rows[1]);
            CollectionAssert.AreEqual(new[] { "Ben", "Mug" }, rows[2]);
        }
    }
}
