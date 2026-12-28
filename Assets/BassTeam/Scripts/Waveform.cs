using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>Draws 64 bars. Bars that have been played use the second color.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class Waveform : MaskableGraphic
    {
        public const int BarCount = 64;

        private const int BarWidth = 3;
        private const int BarStep = 5;
        private const int SmallestBar = 2;

        [SerializeField] private Color playedColor = Color.green;

        private float[] bars = new float[0];
        private int playedBars;

        public void SetBars(float[] heights)
        {
            bars = heights;
            playedBars = 0;
            SetVerticesDirty();
        }

        /// <param name="progress">From 0 to 1.</param>
        public void SetProgress(float progress)
        {
            int played = Mathf.Clamp(Mathf.CeilToInt(progress * BarCount), 0, BarCount);
            if (played != playedBars)
            {
                playedBars = played;
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            float middle = Mathf.Round(rectTransform.rect.height * 0.5f);
            for (int i = 0; i < bars.Length; i++)
            {
                // Half heights stay whole, so every bar is mirrored on the pixel grid.
                float half = Mathf.Max(SmallestBar * 0.5f, Mathf.Round(bars[i] * middle));
                Color32 tint = i < playedBars ? playedColor : color;
                float left = i * BarStep;
                int first = helper.currentVertCount;
                helper.AddVert(new Vector3(left, -middle - half), tint, Vector2.zero);
                helper.AddVert(new Vector3(left, -middle + half), tint, Vector2.zero);
                helper.AddVert(new Vector3(left + BarWidth, -middle + half), tint, Vector2.zero);
                helper.AddVert(new Vector3(left + BarWidth, -middle - half), tint, Vector2.zero);
                helper.AddTriangle(first, first + 1, first + 2);
                helper.AddTriangle(first, first + 2, first + 3);
            }
        }
    }
}
