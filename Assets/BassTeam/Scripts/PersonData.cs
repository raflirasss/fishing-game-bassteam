using UnityEngine;

namespace BassTeam
{
    /// <summary>One colleague and the item they lend to the game.</summary>
    [CreateAssetMenu(menuName = "Bass Team/Person")]
    public sealed class PersonData : ScriptableObject
    {
        /// <summary>Width and height of the item picture in pixels.</summary>
        public const int ItemSize = 64;

        public string personName;
        public string itemName;
        public Sprite itemSprite;
        [TextArea(4, 20)] public string letter;
        [Tooltip("Optional.")]
        public Texture2D photo;
        [Tooltip("Optional.")]
        public AudioClip voice;
        [Tooltip("Bar heights from 0 to 1, calculated during import.")]
        public float[] waveform = new float[0];
        [Tooltip("True while this person still uses placeholder content.")]
        public bool isDummy = true;

        /// <summary>For example "Jay's Kitchen Knife".</summary>
        public string FullItemName => personName + "'s " + itemName;
    }
}
