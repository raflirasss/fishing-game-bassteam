using UnityEngine;

namespace BassTeam
{
    /// <summary>One colleague and the item they lend to the game.</summary>
    [CreateAssetMenu(menuName = "Bass Team/Person")]
    public sealed class PersonData : ScriptableObject
    {
        public string personName;
        public string itemName;
        public Sprite itemSprite;
        [Tooltip("True while this person still uses placeholder content.")]
        public bool isDummy = true;

        /// <summary>For example "Jay's Kitchen Knife".</summary>
        public string FullItemName => personName + "'s " + itemName;
    }
}
