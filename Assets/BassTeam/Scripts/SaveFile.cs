using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace BassTeam
{
    /// <summary>Everything that is remembered between two sessions.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public List<string> caught = new List<string>();
        public float musicVolume = 0.7f;
        public float soundVolume = 0.8f;
        public float voiceVolume = 1f;
    }

    /// <summary>Reads and writes the save file. A missing or damaged file simply means a new game.</summary>
    public static class SaveFile
    {
        public static SaveData Load(string path)
        {
            try
            {
                return File.Exists(path) ? Repair(JsonUtility.FromJson<SaveData>(File.ReadAllText(path))) : new SaveData();
            }
            catch (Exception error) when (IsFileProblem(error) || error is ArgumentException)
            {
                Debug.LogWarning("Save file could not be read, starting a new game. " + error.Message);
                return new SaveData();
            }
        }

        /// <returns>False when the file could not be written. The game keeps running either way.</returns>
        public static bool Save(string path, SaveData data)
        {
            try
            {
                // Write next to the old file first, so a crash halfway cannot damage it.
                string draft = path + ".tmp";
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(draft, JsonUtility.ToJson(data, true));
                if (File.Exists(path))
                {
                    File.Replace(draft, path, null);
                }
                else
                {
                    File.Move(draft, path);
                }

                return true;
            }
            catch (Exception error) when (IsFileProblem(error))
            {
                Debug.LogWarning("Progress could not be saved. " + error.Message);
                return false;
            }
        }

        private static bool IsFileProblem(Exception error)
        {
            return error is IOException || error is UnauthorizedAccessException;
        }

        private static SaveData Repair(SaveData data)
        {
            data = data ?? new SaveData();
            data.caught = data.caught ?? new List<string>();
            data.musicVolume = Mathf.Clamp01(data.musicVolume);
            data.soundVolume = Mathf.Clamp01(data.soundVolume);
            data.voiceVolume = Mathf.Clamp01(data.voiceVolume);
            return data;
        }
    }
}
