using UnityEngine;

namespace BassTeam
{
    /// <summary>Everyone in the game, in book order. Drag the entries in the Inspector to change the order.</summary>
    [CreateAssetMenu(menuName = "Bass Team/Roster")]
    public sealed class Roster : ScriptableObject
    {
        public PersonData[] people = new PersonData[0];
    }
}
