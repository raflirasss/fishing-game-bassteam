// Fills the PersonData assets from Submissions/ until the import menu arrives in stage 4.
// unity command script run --file tools/unity/ImportDummyData.cs
using System.Linq;
using BassTeam;
using BassTeam.Editor;
using UnityEditor;

public static class ImportDummyData
{
    public static string Main()
    {
        int count = SubmissionImporter.ImportAll();
        var roster = AssetDatabase.LoadAssetAtPath<Roster>("Assets/BassTeam/Data/Roster.asset");
        return count + " people\n" + string.Join("\n", roster.people.Select(p =>
            p.FullItemName + " | letter " + p.letter.Length + " | photo " + (p.photo ? p.photo.width + "x" + p.photo.height : "-")
            + " | voice " + (p.voice ? p.voice.length.ToString("0.0") + "s" : "-") + " | bars " + p.waveform.Length
            + " max " + (p.waveform.Length > 0 ? p.waveform.Max() : 0f) + " | dummy " + p.isDummy));
    }
}
