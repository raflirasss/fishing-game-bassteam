using UnityEngine;

namespace BassTeam
{
    /// <summary>Everyone in the game, in book order.</summary>
    [CreateAssetMenu(menuName = "Bass Team/Roster")]
    public sealed class Roster : ScriptableObject
    {
        public PersonData[] people = new PersonData[0];
    }
}
