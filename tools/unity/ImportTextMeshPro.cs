// Run once in a fresh project:
// unity command script run --file tools/unity/ImportTextMeshPro.cs
using System.IO;
using UnityEditor;

public static class ImportTextMeshPro
{
    public static string Main()
    {
        const string package = "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";
        AssetDatabase.ImportPackage(Path.GetFullPath(package), false);
        return "Importing " + package;
    }
}
