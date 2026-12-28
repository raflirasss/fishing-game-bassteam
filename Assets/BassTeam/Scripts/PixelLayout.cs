using UnityEngine;

namespace BassTeam
{
    /// <summary>
    /// Places elements in game pixels, measured from the top left of the 640x360 root.
    /// Expects anchors and pivot in the top left corner.
    /// </summary>
    public static class PixelLayout
    {
        public static void Place(RectTransform target, float x, float y)
        {
            target.anchoredPosition = new Vector2(Mathf.Round(x), -Mathf.Round(y));
        }

        public static void Resize(RectTransform target, float width, float height)
        {
            target.sizeDelta = new Vector2(Mathf.Round(width), Mathf.Round(height));
        }
    }
}
