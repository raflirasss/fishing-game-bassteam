using UnityEngine;

namespace BassTeam
{
    /// <summary>
    /// Places elements on whole game pixels, measured from the top left of their parent.
    /// Works with any anchor and pivot, so those can be changed freely in the Inspector.
    /// </summary>
    public static class PixelLayout
    {
        private const float Tolerance = 0.001f;

        public static void Place(RectTransform target, float x, float y)
        {
            Vector2 move = new Vector2(Mathf.Round(x), Mathf.Round(y)) - TopLeft(target);
            target.localPosition += new Vector3(move.x, -move.y);
        }

        /// <summary>Changes the size and keeps the top left corner where it is.</summary>
        public static void Resize(RectTransform target, float width, float height)
        {
            Vector2 corner = TopLeft(target);
            target.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Round(width));
            target.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Round(height));
            Place(target, corner.x, corner.y);
        }

        public static Vector2 TopLeft(RectTransform target)
        {
            Rect parent = ((RectTransform)target.parent).rect;
            Rect rect = target.rect;
            Vector3 position = target.localPosition;
            return new Vector2(position.x + rect.xMin - parent.xMin, parent.yMax - position.y - rect.yMax);
        }

        public static Vector2 Center(RectTransform target)
        {
            return TopLeft(target) + target.rect.size * 0.5f;
        }

        /// <summary>Center measured from the top left of a parent higher up.</summary>
        public static Vector2 CenterIn(Transform ancestor, RectTransform target)
        {
            Vector2 center = Center(target);
            for (Transform parent = target.parent; parent != ancestor; parent = parent.parent)
            {
                center += TopLeft((RectTransform)parent);
            }

            return center;
        }

        /// <summary>Moving things with the mouse leaves fractions behind. This rounds them away.</summary>
        public static void SnapChildren(RectTransform root)
        {
            foreach (RectTransform child in root.GetComponentsInChildren<RectTransform>(true))
            {
                if (child == root)
                {
                    continue;
                }

                if (!IsWhole(child.rect.size))
                {
                    Resize(child, child.rect.width, child.rect.height);
                }

                Vector2 corner = TopLeft(child);
                if (!IsWhole(corner))
                {
                    Place(child, corner.x, corner.y);
                }
            }
        }

        private static bool IsWhole(Vector2 value)
        {
            return Mathf.Abs(value.x - Mathf.Round(value.x)) < Tolerance
                && Mathf.Abs(value.y - Mathf.Round(value.y)) < Tolerance;
        }
    }
}
