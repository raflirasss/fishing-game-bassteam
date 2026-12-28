using TMPro;
using UnityEngine;

namespace BassTeam
{
    /// <summary>Moves every letter to a whole pixel, so centered text stays sharp.</summary>
    [ExecuteAlways]
    [RequireComponent(typeof(TMP_Text))]
    public sealed class PixelText : MonoBehaviour
    {
        private TMP_Text text;

        private void OnEnable()
        {
            text = GetComponent<TMP_Text>();
            text.OnPreRenderText += Snap;
            text.SetAllDirty();
        }

        private void OnDisable()
        {
            text.OnPreRenderText -= Snap;
        }

        private static void Snap(TMP_TextInfo info)
        {
            for (int i = 0; i < info.characterCount; i++)
            {
                TMP_CharacterInfo character = info.characterInfo[i];
                if (!character.isVisible)
                {
                    continue;
                }

                Vector3[] vertices = info.meshInfo[character.materialReferenceIndex].vertices;
                int first = character.vertexIndex;
                Vector3 corner = vertices[first];
                var shift = new Vector3(Mathf.Round(corner.x) - corner.x, Mathf.Round(corner.y) - corner.y);
                for (int v = 0; v < 4; v++)
                {
                    vertices[first + v] += shift;
                }
            }
        }
    }
}
