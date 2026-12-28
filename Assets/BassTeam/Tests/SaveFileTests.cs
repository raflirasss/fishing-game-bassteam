using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace BassTeam.Tests
{
    public sealed class SaveFileTests
    {
        private string folder;
        private string path;

        [SetUp]
        public void CreateFolder()
        {
            folder = Path.Combine(Path.GetTempPath(), "BassTeamTests_" + Path.GetRandomFileName());
            path = Path.Combine(folder, "save.json");
            Directory.CreateDirectory(folder);
        }

        [TearDown]
        public void DeleteFolder()
        {
            Directory.Delete(folder, true);
        }

        [Test]
        public void ProgressAndVolumesSurviveSavingTwice()
        {
            var data = new SaveData { musicVolume = 0.25f, soundVolume = 0f, voiceVolume = 0.5f };
            data.caught.Add("Jay");
            Assert.IsTrue(SaveFile.Save(path, data));
            data.caught.Add("Saff");
            Assert.IsTrue(SaveFile.Save(path, data));

            SaveData loaded = SaveFile.Load(path);
            CollectionAssert.AreEqual(new[] { "Jay", "Saff" }, loaded.caught);
            Assert.AreEqual(0.25f, loaded.musicVolume);
            Assert.AreEqual(0f, loaded.soundVolume);
            Assert.AreEqual(0.5f, loaded.voiceVolume);
            Assert.AreEqual(1, Directory.GetFiles(folder).Length, "No draft file is left behind.");
        }

        [Test]
        public void MissingFileStartsANewGame()
        {
            Assert.IsEmpty(SaveFile.Load(path).caught);
        }

        [TestCase("", TestName = "Empty file")]
        [TestCase("not json at all", TestName = "Plain text")]
        [TestCase("{\"caught\":[\"Jay\",", TestName = "Cut off halfway")]
        [TestCase("\0\0\0\0\0\0\0\0", TestName = "Zero bytes after a power cut")]
        [TestCase("[1,2,3]", TestName = "Other JSON")]
        [TestCase("{\"caught\":null}", TestName = "Empty list")]
        public void DamagedFileStartsANewGame(string content)
        {
            File.WriteAllText(path, content);
            LogAssert.ignoreFailingMessages = true;
            SaveData loaded = SaveFile.Load(path);
            Assert.IsNotNull(loaded.caught);
            Assert.IsEmpty(loaded.caught);
            Assert.IsTrue(SaveFile.Save(path, loaded), "The damaged file can be replaced.");
        }

        [Test]
        public void VolumesOutsideTheRangeAreCorrected()
        {
            File.WriteAllText(path, "{\"caught\":[\"Ben\"],\"musicVolume\":7,\"soundVolume\":-3}");
            SaveData loaded = SaveFile.Load(path);
            Assert.AreEqual(1f, loaded.musicVolume);
            Assert.AreEqual(0f, loaded.soundVolume);
            CollectionAssert.AreEqual(new[] { "Ben" }, loaded.caught);
        }

        [Test]
        public void UnwritablePlaceDoesNotStopTheGame()
        {
            Directory.CreateDirectory(path);
            LogAssert.Expect(LogType.Warning, new Regex("could not be saved"));
            Assert.IsFalse(SaveFile.Save(path, new SaveData()));
        }
    }
}
