using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>Draws the line from rod to bobber as single pixels along a hanging curve.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class FishingLine : MaskableGraphic
    {
        private Vector2 from;
        private Vector2 to;
        private float sag;

        /// <summary>Points are game pixels from the top left of the root.</summary>
        public void SetPoints(Vector2 start, Vector2 end, float hang)
        {
            from = start;
            to = end;
            sag = hang;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            Vector2 middle = (from + to) * 0.5f + new Vector2(0f, sag);
            int steps = Mathf.CeilToInt((Vector2.Distance(from, middle) + Vector2.Distance(middle, to)) * 1.5f);
            var last = new Vector2Int(int.MinValue, int.MinValue);

            for (int i = 0; i <= steps; i++)
            {
                float t = steps == 0 ? 0f : i / (float)steps;
                Vector2 point = Vector2.Lerp(Vector2.Lerp(from, middle, t), Vector2.Lerp(middle, to, t), t);
                Vector2Int pixel = Vector2Int.RoundToInt(point);
                if (pixel == last)
                {
                    continue;
                }

                last = pixel;
                AddPixel(helper, pixel);
            }
        }

        private void AddPixel(VertexHelper helper, Vector2Int pixel)
        {
            int first = helper.currentVertCount;
            Color32 tint = color;
            helper.AddVert(new Vector3(pixel.x, -pixel.y - 1), tint, Vector2.zero);
            helper.AddVert(new Vector3(pixel.x, -pixel.y), tint, Vector2.zero);
            helper.AddVert(new Vector3(pixel.x + 1, -pixel.y), tint, Vector2.zero);
            helper.AddVert(new Vector3(pixel.x + 1, -pixel.y - 1), tint, Vector2.zero);
            helper.AddTriangle(first, first + 1, first + 2);
            helper.AddTriangle(first, first + 2, first + 3);
        }
    }
}
