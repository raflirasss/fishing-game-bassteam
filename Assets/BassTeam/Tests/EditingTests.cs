using System.Linq;
using BassTeam.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace BassTeam.Tests
{
    /// <summary>Things that must keep working when people change the scene by hand.</summary>
    public sealed class EditingTests
    {
        private GameObject root;

        [SetUp]
        public void CreateRoot()
        {
            root = new GameObject("Root", typeof(RectTransform));
            Size((RectTransform)root.transform, 640, 360);
        }

        [TearDown]
        public void DestroyRoot()
        {
            Object.DestroyImmediate(root);
        }

        [TestCase(0f, 1f, 0f, 1f)]
        [TestCase(0.5f, 0.5f, 0.5f, 0.5f)]
        [TestCase(1f, 0f, 0f, 0f)]
        [TestCase(0.5f, 1f, 1f, 0.5f)]
        public void PlacingWorksWithEveryAnchorAndPivot(float anchorX, float anchorY, float pivotX, float pivotY)
        {
            RectTransform box = Child(root.transform);
            box.anchorMin = box.anchorMax = new Vector2(anchorX, anchorY);
            box.pivot = new Vector2(pivotX, pivotY);
            PixelLayout.Resize(box, 41, 20);
            PixelLayout.Place(box, 100, 50);
            Assert.AreEqual(new Vector2(100, 50), PixelLayout.TopLeft(box));

            PixelLayout.Resize(box, 60, 30);
            Assert.AreEqual(new Vector2(100, 50), PixelLayout.TopLeft(box));
            Assert.AreEqual(new Vector2(130, 65), PixelLayout.Center(box));
        }

        [Test]
        public void CenterIsFoundThroughParents()
        {
            RectTransform group = Child(root.transform);
            PixelLayout.Resize(group, 200, 100);
            PixelLayout.Place(group, 30, 40);
            RectTransform box = Child(group);
            PixelLayout.Resize(box, 10, 20);
            PixelLayout.Place(box, 5, 6);
            Assert.AreEqual(new Vector2(40, 56), PixelLayout.CenterIn(root.transform, box));
        }

        [Test]
        public void ThingsMovedWithTheMouseSnapToPixels()
        {
            RectTransform box = Child(root.transform);
            Size(box, 40.3f, 20f);
            box.anchoredPosition = new Vector2(10.37f, -7.81f);
            RectTransform inner = Child(box);
            Size(inner, 10f, 10f);
            inner.anchoredPosition = new Vector2(1.4f, 0.2f);

            PixelLayout.SnapChildren((RectTransform)root.transform);
            foreach (RectTransform rect in new[] { box, inner })
            {
                Vector2 corner = PixelLayout.TopLeft(rect);
                Assert.AreEqual(Mathf.Round(corner.x), corner.x, 0.0001f);
                Assert.AreEqual(Mathf.Round(corner.y), corner.y, 0.0001f);
                Assert.AreEqual(Mathf.Round(rect.rect.width), rect.rect.width, 0.0001f);
            }
        }

        [Test]
        public void MainSceneAndRosterAreSetUpCorrectly()
        {
            Assert.IsEmpty(SetupCheck.FindProblems().Select(problem => problem.Text));
        }

        [TestCase("Kitchen Knife", "Dear Bass, bye.", false)]
        [TestCase("DUMMY Knife", "Dear Bass, bye.", true)]
        [TestCase("Kitchen Knife", "This is a DUMMY letter.", true)]
        [TestCase("Kitchen Knife", " ", true)]
        [TestCase("", "Dear Bass, bye.", true)]
        public void PlaceholderContentIsRecognised(string itemName, string letter, bool dummy)
        {
            var person = ScriptableObject.CreateInstance<PersonData>();
            person.personName = "Somebody New";
            person.itemName = itemName;
            person.letter = letter;
            person.itemSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/BassTeam/Art/Fishing/bobber.png");
            Assert.AreEqual(dummy, DummyCheck.IsDummy(person));
            Object.DestroyImmediate(person);
        }

        private static RectTransform Child(Transform parent)
        {
            var child = (RectTransform)new GameObject("Child", typeof(RectTransform)).transform;
            child.SetParent(parent, false);
            return child;
        }

        private static void Size(RectTransform rect, float width, float height)
        {
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        }
    }
}
