using UnityEngine;

namespace BassTeam
{
    /// <summary>One colleague and the item they lend to the game.</summary>
    [CreateAssetMenu(menuName = "Bass Team/Person")]
    public sealed class PersonData : ScriptableObject
    {
        /// <summary>Width and height of the item picture in pixels.</summary>
        public const int ItemSize = 64;

        [Header("Filled by the menu Bass Team > Import Submissions")]
        [Tooltip("Tick this after changing something here by hand. The import then leaves this person alone.")]
        public bool editedByHand;

        [Header("Content")]
        [Tooltip("Progress is saved with this name, and the files in Submissions start with it.")]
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

        /// <summary>For example "Jay's Kitchen Knife".</summary>
        public string FullItemName => personName + "'s " + itemName;
    }
}
