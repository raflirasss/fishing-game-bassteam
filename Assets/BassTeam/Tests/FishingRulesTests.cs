using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace BassTeam.Tests
{
    public sealed class FishingRulesTests
    {
        private const int Total = 15;
        private const float Tolerance = 0.0001f;

        private GameTuning tuning;

        [SetUp]
        public void SetUp()
        {
            tuning = ScriptableObject.CreateInstance<GameTuning>();
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(tuning);
        }

        /// <summary>One second per sweep, zone from 0.4 to 0.6.</summary>
        private TimingBar MiddleZone()
        {
            return new TimingBar(new BarSettings(1f, 0.2f), 0.5f, tuning);
        }

        [TestCase(0.40f, PressResult.Hit)]
        [TestCase(0.50f, PressResult.Hit)]
        [TestCase(0.60f, PressResult.Hit)]
        [TestCase(0.35f, PressResult.Miss)]
        [TestCase(0.65f, PressResult.Miss)]
        [TestCase(1.50f, PressResult.Hit)]
        [TestCase(1.90f, PressResult.Miss)]
        public void PressIsJudgedByMarkerPosition(float seconds, PressResult expected)
        {
            TimingBar bar = MiddleZone();
            bar.Advance(seconds);
            Assert.AreEqual(expected, bar.Press());
        }

        [Test]
        public void TouchingTheZoneWithTheMarkerEdgeCounts()
        {
            TimingBar bar = MiddleZone();
            bar.Advance(0.4f - tuning.hitGrace * 0.9f);
            Assert.AreEqual(PressResult.Hit, bar.Press());

            bar = MiddleZone();
            bar.Advance(0.4f - tuning.hitGrace * 1.5f);
            Assert.AreEqual(PressResult.Miss, bar.Press());
        }

        [Test]
        public void EarlyInputIsIgnoredAndCostsNothing()
        {
            TimingBar bar = MiddleZone();
            bar.Advance(0.19f);
            Assert.AreEqual(PressResult.Ignored, bar.Press());
            Assert.AreEqual(0, bar.Misses);

            bar.Advance(0.02f);
            Assert.AreEqual(PressResult.Miss, bar.Press());
        }

        [Test]
        public void SecondMissInARowLosesTheItem()
        {
            TimingBar bar = MiddleZone();
            bar.Advance(0.3f);
            Assert.AreEqual(PressResult.Miss, bar.Press());
            Assert.AreEqual(PressResult.Lost, bar.Press());
        }

        [Test]
        public void HitAfterOneMissStillCounts()
        {
            TimingBar bar = MiddleZone();
            bar.Advance(0.3f);
            Assert.AreEqual(PressResult.Miss, bar.Press());
            bar.Advance(0.2f);
            Assert.AreEqual(PressResult.Hit, bar.Press());
        }

        [Test]
        public void MarkerTravelsBackAndForth()
        {
            TimingBar bar = MiddleZone();
            Assert.AreEqual(0f, bar.MarkerPosition, Tolerance);
            bar.Advance(1f);
            Assert.AreEqual(1f, bar.MarkerPosition, Tolerance);
            bar.Advance(0.75f);
            Assert.AreEqual(0.25f, bar.MarkerPosition, Tolerance);
        }

        [Test]
        public void ZoneAlwaysStaysInsideTheBar()
        {
            foreach (float width in new[] { 0.144f, 0.26f, 0.35f })
            {
                for (int i = 0; i <= 20; i++)
                {
                    var bar = new TimingBar(new BarSettings(1f, width), i / 20f, tuning);
                    Assert.GreaterOrEqual(bar.ZoneStart, 0f);
                    Assert.LessOrEqual(bar.ZoneStart + bar.ZoneWidth, 1f + Tolerance);
                }
            }
        }

        [Test]
        public void EveryItemIsCaughtOnceEvenWhenSomeEscape()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                var random = new System.Random(seed);
                var queue = new ItemQueue(Total, Array.Empty<int>(), random);
                var caught = new List<int>();
                while (!queue.IsComplete)
                {
                    int item = queue.Draw();
                    CollectionAssert.DoesNotContain(caught, item);
                    if (random.Next(3) == 0)
                    {
                        queue.Release();
                        continue;
                    }

                    caught.Add(item);
                    queue.Catch();
                    Assert.AreEqual(caught.Count, queue.CaughtCount);
                }

                Assert.AreEqual(Total, caught.Count);
                CollectionAssert.AllItemsAreUnique(caught);
            }
        }

        [Test]
        public void EscapedItemReturnsToThePool()
        {
            var queue = new ItemQueue(1, Array.Empty<int>(), new System.Random(1));
            Assert.AreEqual(0, queue.Draw());
            queue.Release();
            Assert.IsFalse(queue.IsComplete);
            Assert.AreEqual(0, queue.Draw());
        }

        [Test]
        public void ItemsFromAnEarlierSessionAreSkipped()
        {
            var queue = new ItemQueue(3, new[] { 0, 2 }, new System.Random(1));
            Assert.AreEqual(2, queue.CaughtCount);
            Assert.AreEqual(1, queue.Draw());
        }

        [Test]
        public void DifficultyRunsLinearlyFromFirstToLastItem()
        {
            BarSettings first = Difficulty.For(tuning, 0, Total, 0, 0f, 0f);
            BarSettings middle = Difficulty.For(tuning, 7, Total, 0, 0f, 0f);
            BarSettings last = Difficulty.For(tuning, 14, Total, 0, 0f, 0f);

            Assert.AreEqual(1.4f, first.SweepTime, Tolerance);
            Assert.AreEqual(1.175f, middle.SweepTime, Tolerance);
            Assert.AreEqual(0.95f, last.SweepTime, Tolerance);
            Assert.AreEqual(0.26f, first.ZoneWidth, Tolerance);
            Assert.AreEqual(0.21f, middle.ZoneWidth, Tolerance);
            Assert.AreEqual(0.16f, last.ZoneWidth, Tolerance);
        }

        [Test]
        public void VariationStaysWithinTenPercent()
        {
            BarSettings low = Difficulty.For(tuning, 0, Total, 0, -1f, -1f);
            BarSettings high = Difficulty.For(tuning, 0, Total, 0, 1f, 1f);
            Assert.AreEqual(1.26f, low.SweepTime, Tolerance);
            Assert.AreEqual(1.54f, high.SweepTime, Tolerance);
            Assert.AreEqual(0.234f, low.ZoneWidth, Tolerance);
            Assert.AreEqual(0.286f, high.ZoneWidth, Tolerance);
        }

        [Test]
        public void EveryEscapeWidensTheZoneUpToTheLimit()
        {
            Assert.AreEqual(0.20f, Difficulty.For(tuning, 14, Total, 1, 0f, 0f).ZoneWidth, Tolerance);
            Assert.AreEqual(0.28f, Difficulty.For(tuning, 14, Total, 3, 0f, 0f).ZoneWidth, Tolerance);
            Assert.AreEqual(0.35f, Difficulty.For(tuning, 14, Total, 20, 0f, 0f).ZoneWidth, Tolerance);
        }

        [TestCase(1280, 720, 2)]
        [TestCase(1366, 768, 2)]
        [TestCase(1920, 1080, 3)]
        [TestCase(2560, 1440, 4)]
        [TestCase(500, 300, 1)]
        public void CanvasScaleIsAlwaysAWholeNumber(int width, int height, int expected)
        {
            Assert.AreEqual(expected, PixelRoot.ScaleFor(width, height));
        }
    }
}
