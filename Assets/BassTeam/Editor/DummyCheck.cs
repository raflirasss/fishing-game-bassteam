using System.IO;
using System.Linq;
using UnityEditor;

namespace BassTeam.Editor
{
    /// <summary>Finds placeholder content by looking at the content itself, so nobody has to tick a box.</summary>
    public static class DummyCheck
    {
        public const string PlaceholderFolder = "tools/dummy_submissions";

        private const string Mark = "DUMMY";

        public static bool IsDummy(PersonData person)
        {
            return IsPlaceholder(person.itemName) || IsPlaceholder(person.letter) || !HasOwnPicture(person);
        }

        public static bool HasOwnPicture(PersonData person)
        {
            string picture = AssetDatabase.GetAssetPath(person.itemSprite);
            if (string.IsNullOrEmpty(picture))
            {
                return false;
            }

            string placeholder = Path.Combine(PlaceholderFolder, person.personName + "_item.png");
            return !File.Exists(placeholder)
                || !File.ReadAllBytes(picture).SequenceEqual(File.ReadAllBytes(placeholder));
        }

        private static bool IsPlaceholder(string text)
        {
            return string.IsNullOrWhiteSpace(text) || text.Contains(Mark);
        }
    }
}
