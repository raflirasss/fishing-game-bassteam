using System.IO;
using UnityEngine;

namespace BassTeam
{
    /// <summary>Holds the loaded save. Runs before everything else, so other scripts can use it in Awake.</summary>
    [DefaultExecutionOrder(-100)]
    public sealed class SaveSystem : MonoBehaviour
    {
        public static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

        public SaveData Data { get; private set; }

        private void Awake()
        {
            Data = SaveFile.Load(FilePath);
        }

        public void Write()
        {
            SaveFile.Save(FilePath, Data);
        }
    }
}
